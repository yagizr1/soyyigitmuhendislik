using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GioAnaWeb.Core.Ai;

/// <summary>
/// OpenAI'ın <c>/chat/completions</c> sözleşmesini konuşan sağlayıcılar için ortak taban.
/// Groq, OpenRouter, DeepSeek, Ollama ve OpenAI'ın kendisi aynı gövdeyi kullanır; aralarındaki
/// fark yalnızca uç nokta adresi, varsayılan model ve anahtarın nereden okunduğudur.
///
/// Buraya taşınan iki davranış daha önce eksikti:
/// <list type="bullet">
///   <item><b>Model panelden okunuyor.</b> Önceden yalnızca appsettings'e bakılıyordu; panelde
///   seçilen model yok sayılıyordu — kullanıcı 429'dan kaçmak için küçük model seçse bile
///   büyük model çağrılmaya devam ediyordu.</item>
///   <item><b>429 için artan bekleme.</b> GioWeb'in tek sağlayıcılı servisinde vardı, B2C'de yoktu.</item>
/// </list>
/// </summary>
public abstract class OpenAiCompatibleProvider : IAiProvider
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _cfg;
    private readonly IAiSettingsSource _settings;
    private readonly ILogger _log;

    protected OpenAiCompatibleProvider(IHttpClientFactory factory, IConfiguration cfg,
                                       IAiSettingsSource settings, ILogger log)
    {
        _factory = factory;
        _cfg = cfg;
        _settings = settings;
        _log = log;
    }

    public abstract string Key { get; }
    public abstract string Name { get; }

    /// <summary>Uç nokta kökü; <c>Ai:{Key}:BaseUrl</c> ile ezilebilir.</summary>
    protected abstract string DefaultBaseUrl { get; }

    /// <summary>Hiçbir yerde model yazmıyorsa kullanılacak model.</summary>
    protected abstract string DefaultModel { get; }

    /// <summary>Ortam değişkeni adı (ör. <c>GROQ_API_KEY</c>); yoksa null.</summary>
    protected virtual string? EnvironmentVariable => null;

    /// <summary>Model için ek yapılandırma anahtarları (ör. OpenAI'da eski <c>ChatModel</c>).</summary>
    protected virtual string[] ModelConfigKeys => new[] { $"Ai:{Key}:Model" };

    /// <summary>Anahtar gerektirmeyen yerel sağlayıcılar (Ollama) bunu false yapar.</summary>
    protected virtual bool RequiresApiKey => true;

    public virtual bool SupportsEmbedding => false;

    public virtual bool IsConfigured => !RequiresApiKey || !string.IsNullOrWhiteSpace(ResolveApiKey());

    /// <summary>Panelde seçilen model; yoksa yapılandırma; yoksa sınıfın varsayılanı.</summary>
    protected string ResolveModel(string? explicitModel)
    {
        if (!string.IsNullOrWhiteSpace(explicitModel)) return explicitModel!;

        var panel = _settings.Get(Key);
        if (panel != null && panel.Active && !string.IsNullOrWhiteSpace(panel.Model)) return panel.Model;

        foreach (var key in ModelConfigKeys)
        {
            var v = _cfg[key];
            if (!string.IsNullOrWhiteSpace(v)) return v!;
        }
        return DefaultModel;
    }

    /// <summary>Panel → appsettings → ortam değişkeni. Değer hiçbir yere loglanmaz.</summary>
    protected string ResolveApiKey()
    {
        var panel = _settings.Get(Key);
        if (panel != null && panel.Active && !string.IsNullOrWhiteSpace(panel.ApiKey)) return panel.ApiKey;

        var fromConfig = _cfg[$"Ai:{Key}:ApiKey"];
        if (!string.IsNullOrWhiteSpace(fromConfig)) return fromConfig!;

        if (EnvironmentVariable != null)
            return Environment.GetEnvironmentVariable(EnvironmentVariable) ?? "";

        return "";
    }

    protected HttpClient CreateClient()
    {
        var http = _factory.CreateClient($"ai-{Key}");
        if (http.BaseAddress == null)
        {
            var baseUrl = _cfg[$"Ai:{Key}:BaseUrl"];
            if (string.IsNullOrWhiteSpace(baseUrl)) baseUrl = DefaultBaseUrl;
            http.BaseAddress = new Uri(baseUrl!.EndsWith("/") ? baseUrl : baseUrl + "/");
        }
        if (http.Timeout == TimeSpan.FromSeconds(100)) http.Timeout = TimeSpan.FromSeconds(60);
        return http;
    }

    public virtual async Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string? model = null,
                                                      double temperature = 0.7, CancellationToken ct = default)
    {
        if (!IsConfigured)
            return AiChatResult.Fail($"{Name} anahtarı tanımlı değil (Ai:{Key}:ApiKey ya da panel).", Name);

        var chosen = ResolveModel(model);
        var http = CreateClient();

        // Panelde seçilen model sağlayıcı tarafından kaldırılmış olabilir. Bu durumda tüm AI
        // özelliklerinin ölmesindense sınıfın bilinen varsayılanıyla bir kez daha deniyoruz;
        // yöneticiye de log'da ne yapması gerektiğini söylüyoruz.
        var modelFallbackUsed = false;

        // 429 (hız/kota sınırı) geçici bir durum; üç kez artan beklemeyle deniyoruz. Hâlâ
        // düşmüyorsa AiRouter sıradaki sağlayıcıya geçer.
        const int maxAttempts = 3;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, "chat/completions");
            if (RequiresApiKey)
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ResolveApiKey());
            req.Content = JsonContent.Create(BuildBody(messages, chosen, temperature));

            try
            {
                using var resp = await http.SendAsync(req, ct);

                if (resp.StatusCode == HttpStatusCode.TooManyRequests && attempt < maxAttempts)
                {
                    var wait = RetryDelay(resp, attempt);
                    _log.LogWarning("{Provider} 429 — {Delay} ms bekleyip yeniden denenecek ({Attempt}/{Max}).",
                                    Name, wait.TotalMilliseconds, attempt, maxAttempts);
                    await Task.Delay(wait, ct);
                    continue;
                }

                if (!resp.IsSuccessStatusCode)
                {
                    // Modeli ve sunucunun kısa açıklamasını mesaja koyuyoruz: "404" tek başına
                    // teşhis edilemiyor, oysa sebep genelde artık var olmayan bir model adı.
                    var body = await resp.Content.ReadAsStringAsync(ct);
                    var detail = Summarize(body);

                    if (!modelFallbackUsed && IsUnknownModel(resp.StatusCode, detail) && chosen != DefaultModel)
                    {
                        _log.LogWarning(
                            "{Provider}: \"{Bad}\" modeli kullanılamıyor ({Detail}). Varsayılan \"{Fallback}\" ile " +
                            "yeniden deneniyor — panelden model seçimini güncelleyin.",
                            Name, chosen, detail, DefaultModel);
                        chosen = DefaultModel;
                        modelFallbackUsed = true;
                        attempt--;   // bu deneme sayılmasın
                        continue;
                    }

                    _log.LogWarning("{Provider} hata: {Status} (model: {Model}) {Detail}",
                                    Name, resp.StatusCode, chosen, detail);
                    return AiChatResult.Fail(
                        $"{Name}: {(int)resp.StatusCode} {resp.StatusCode} — model \"{chosen}\"" +
                        (string.IsNullOrEmpty(detail) ? "" : $" ({detail})"), Name);
                }

                var json = await resp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
                return Parse(json, chosen);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "{Provider} ChatAsync hatası", Name);
                if (attempt == maxAttempts) return AiChatResult.Fail($"{Name}: {ex.Message}", Name);
                await Task.Delay(TimeSpan.FromMilliseconds(700 * attempt), ct);
            }
        }

        return AiChatResult.Fail($"{Name}: istek {maxAttempts} denemede tamamlanamadı.", Name);
    }

    /// <summary>Hata "böyle bir model yok" anlamına mı geliyor.</summary>
    private static bool IsUnknownModel(HttpStatusCode status, string detail)
    {
        if (status != HttpStatusCode.NotFound && status != HttpStatusCode.BadRequest) return false;
        return detail.Contains("model", StringComparison.OrdinalIgnoreCase) &&
               (detail.Contains("does not exist", StringComparison.OrdinalIgnoreCase) ||
                detail.Contains("not found", StringComparison.OrdinalIgnoreCase) ||
                detail.Contains("decommission", StringComparison.OrdinalIgnoreCase) ||
                detail.Contains("unsupported", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>Hata gövdesinden kısa, loglanabilir bir özet çıkarır (anahtar içermez).</summary>
    private static string Summarize(string? body)
    {
        if (string.IsNullOrWhiteSpace(body)) return "";
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var err))
            {
                if (err.ValueKind == JsonValueKind.Object && err.TryGetProperty("message", out var m))
                    return Trim(m.GetString());
                if (err.ValueKind == JsonValueKind.String) return Trim(err.GetString());
            }
        }
        catch { /* JSON değilse ham metnin başını al */ }
        return Trim(body);
    }

    private static string Trim(string? text) =>
        string.IsNullOrWhiteSpace(text) ? "" : (text.Length > 180 ? text.Substring(0, 180) + "…" : text).Replace("\n", " ");

    /// <summary>Sunucu <c>Retry-After</c> söylüyorsa ona uy, yoksa artan bekleme.</summary>
    private static TimeSpan RetryDelay(HttpResponseMessage resp, int attempt)
    {
        var retryAfter = resp.Headers.RetryAfter;
        if (retryAfter?.Delta is { } delta && delta > TimeSpan.Zero && delta < TimeSpan.FromSeconds(30))
            return delta;
        return TimeSpan.FromMilliseconds(1500 * attempt);
    }

    protected virtual object BuildBody(IList<AiChatMessage> messages, string model, double temperature) => new
    {
        model,
        temperature,
        messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToArray()
    };

    protected virtual AiChatResult Parse(JsonElement json, string model)
    {
        var content = json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

        int? prompt = null, completion = null;
        if (json.TryGetProperty("usage", out var usage) && usage.ValueKind == JsonValueKind.Object)
        {
            if (usage.TryGetProperty("prompt_tokens", out var pt) && pt.TryGetInt32(out var p)) prompt = p;
            if (usage.TryGetProperty("completion_tokens", out var ctk) && ctk.TryGetInt32(out var c)) completion = c;
        }

        return new AiChatResult
        {
            Success = true,
            Content = content,
            Model = model,
            Provider = Name,
            PromptTokens = prompt,
            CompletionTokens = completion
        };
    }

    public virtual Task<float[]?> EmbedAsync(string text, string? model = null, CancellationToken ct = default)
        => Task.FromResult<float[]?>(null);
}
