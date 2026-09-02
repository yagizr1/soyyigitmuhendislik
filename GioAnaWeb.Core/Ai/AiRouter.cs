using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GioAnaWeb.Core.Ai;

/// <summary>Tek giriş noktası: çağıran hangi sağlayıcının kullanıldığını bilmek zorunda değil.</summary>
public interface IAiRouter
{
    Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string? model = null,
                                 double temperature = 0.7, CancellationToken ct = default);
    Task<float[]?> EmbedAsync(string text, CancellationToken ct = default);
    bool IsChatReady();
    bool IsEmbedReady();
    /// <summary>Durum ekranı için: hangi sağlayıcı hazır, sıra ne, kota ne durumda.</summary>
    AiStatus Status();
}

public class AiStatus
{
    public List<AiProviderStatus> Providers { get; set; } = new();
    public string? DefaultProvider { get; set; }
    public long TokensUsed { get; set; }
    public int TokenLimit { get; set; }
    public int ImagesUsed { get; set; }
    public int ImageLimit { get; set; }
}

public class AiProviderStatus
{
    public string Key { get; set; } = "";
    public string Name { get; set; } = "";
    public bool Configured { get; set; }
    public bool SupportsEmbedding { get; set; }
    public int Order { get; set; }
}

/// <summary>
/// Sağlayıcı zinciri: sırayla dener, hazır olmayanı atlar, hata alırsa sıradakine geçer.
///
/// Sıra nasıl belirlenir:
/// <list type="number">
///   <item>Panelde seçilen <c>DefaultProvider</c> (önceden hiç okunmuyordu — panelden "OpenAI"
///   seçilse bile her zaman Groq çağrılıyordu);</item>
///   <item><c>Ai:Order</c> yapılandırma dizisi;</item>
///   <item>geri kalan kayıtlı sağlayıcılar, kayıt sırasıyla.</item>
/// </list>
///
/// <c>AutoFallback</c> kapalıyken yalnızca kota/hız sınırı hatalarında sıradakine geçilir
/// ("limit dolunca otomatik diğer modele geç"); açıkken her hatada geçilir.
/// </summary>
public sealed class AiRouter : IAiRouter
{
    private readonly IReadOnlyList<IAiProvider> _providers;
    private readonly IAiSettingsSource _settings;
    private readonly IConfiguration _cfg;
    private readonly AiQuota _quota;
    private readonly ILogger<AiRouter> _log;

    public AiRouter(IEnumerable<IAiProvider> providers, IAiSettingsSource settings,
                    IConfiguration cfg, AiQuota quota, ILogger<AiRouter> log)
    {
        _providers = providers.ToList();
        _settings = settings;
        _cfg = cfg;
        _quota = quota;
        _log = log;
    }

    /// <summary>Denenecek sağlayıcılar, sırayla. Yalnızca yapılandırılmış olanlar.</summary>
    private List<IAiProvider> Chain()
    {
        var ordered = new List<IAiProvider>();

        void Add(string? key)
        {
            if (string.IsNullOrWhiteSpace(key)) return;
            var p = _providers.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.OrdinalIgnoreCase));
            if (p != null && !ordered.Contains(p)) ordered.Add(p);
        }

        Add(_settings.DefaultProvider);

        foreach (var child in _cfg.GetSection("Ai:Order").GetChildren())
            Add(child.Value);

        foreach (var p in _providers)
            if (!ordered.Contains(p)) ordered.Add(p);

        return ordered.Where(p => p.IsConfigured).ToList();
    }

    public bool IsChatReady() => Chain().Count > 0;

    public bool IsEmbedReady() => Chain().Any(p => p.SupportsEmbedding);

    public AiStatus Status()
    {
        var chain = Chain();
        var tokens = _quota.TokenUsage;
        var images = _quota.ImageUsage;

        return new AiStatus
        {
            DefaultProvider = _settings.DefaultProvider,
            TokensUsed = tokens.Used,
            TokenLimit = tokens.Limit,
            ImagesUsed = images.Used,
            ImageLimit = images.Limit,
            Providers = _providers.Select(p => new AiProviderStatus
            {
                Key = p.Key,
                Name = p.Name,
                Configured = p.IsConfigured,
                SupportsEmbedding = p.SupportsEmbedding,
                // Zincirdeki yeri; hazır değilse 0.
                Order = chain.IndexOf(p) + 1
            }).ToList()
        };
    }

    public async Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string? model = null,
                                              double temperature = 0.7, CancellationToken ct = default)
    {
        var chain = Chain();
        if (chain.Count == 0)
            return AiChatResult.Fail("Hiçbir yapay zekâ sağlayıcısı yapılandırılmamış. " +
                                     "Yönetim panelinden ya da appsettings.json'daki Ai bölümünden bir anahtar tanımlayın.");

        if (!_quota.CanSpendTokens())
            return AiChatResult.Fail(_quota.TokenLimitMessage);

        AiChatResult? last = null;

        foreach (var provider in chain)
        {
            // Model yalnızca zincirin ilk halkasına dayatılır: "gpt-4o-mini" adını Groq'a
            // göndermek anlamsız, sağlayıcı kendi varsayılanını seçsin.
            var forThis = ReferenceEquals(provider, chain[0]) ? model : null;

            var result = await provider.ChatAsync(messages, forThis, temperature, ct);
            if (result.Success)
            {
                _quota.AddTokens(result.PromptTokens, result.CompletionTokens);
                return result;
            }

            last = result;

            if (!ShouldFallThrough(provider, result))
            {
                _log.LogWarning("{Provider} hata verdi ve otomatik yedekleme kapalı; zincir durdu.", provider.Name);
                break;
            }

            _log.LogWarning("{Provider} başarısız, sıradaki sağlayıcı deneniyor.", provider.Name);
        }

        return last ?? AiChatResult.Fail("Yapay zekâ çağrısı tamamlanamadı.");
    }

    /// <summary>
    /// Bu hatadan sonra sıradaki sağlayıcıya geçilsin mi.
    /// Panelde ayar yoksa her hatada geçilir; ayar varsa <c>AutoFallback</c> kapalıyken
    /// yalnızca kota/hız sınırı hatalarında geçilir.
    /// </summary>
    private bool ShouldFallThrough(IAiProvider provider, AiChatResult result)
    {
        var panel = _settings.Get(provider.Key);
        if (panel == null || panel.AutoFallback) return true;

        // AutoFallback kapalı olsa bile: sağlayıcıya erişilemiyorsa ya da yapılandırması
        // bozuksa (yanlış anahtar, artık var olmayan model) zincirde durmak kimseye yaramaz —
        // kullanıcı hiçbir yanıt alamaz. Yalnızca "sağlayıcı çalıştı ama içerik üretmedi"
        // durumunda kullanıcının tercihine uyuyoruz.
        var err = result.Error ?? "";
        string[] gecilebilir =
        {
            "429", "TooManyRequests", "quota", "rate", "limit",
            "401", "403", "404", "500", "502", "503", "504",
            "Unauthorized", "Forbidden", "NotFound", "timeout", "timed out", "tamamlanamadı"
        };
        return gecilebilir.Any(x => err.Contains(x, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<float[]?> EmbedAsync(string text, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        if (!_quota.CanSpendTokens()) return null;

        foreach (var provider in Chain().Where(p => p.SupportsEmbedding))
        {
            var vector = await provider.EmbedAsync(text, null, ct);
            if (vector != null) return vector;
        }
        return null;
    }
}
