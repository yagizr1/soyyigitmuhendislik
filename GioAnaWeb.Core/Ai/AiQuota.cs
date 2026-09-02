using Microsoft.Extensions.Configuration;

namespace GioAnaWeb.Core.Ai;

/// <summary>
/// Günlük kullanım sınırı.
///
/// <c>Ai:DailyTokenQuota</c> ve <c>Ai:Replicate:DailyImageQuota</c> yapılandırmada yıllardır
/// duruyordu ama hiçbir kod okumuyordu — yani kota fiilen yoktu. Sayaç burada, tek yerde.
///
/// Bellekte tutulur: tek örnekli bir kurulumda yeterli, süreç yeniden başlarsa sayaç sıfırlanır.
/// Amaç kaçak bir döngünün ya da halka açık uçların faturayı şişirmesini engellemek; muhasebe değil.
/// </summary>
public sealed class AiQuota
{
    private readonly object _lock = new();
    private readonly int _dailyTokens;
    private readonly int _dailyImages;

    private DateOnly _day = DateOnly.FromDateTime(DateTime.UtcNow);
    private long _tokens;
    private int _images;

    public AiQuota(IConfiguration configuration)
    {
        _dailyTokens = ReadInt(configuration, "Ai:DailyTokenQuota", 0);
        _dailyImages = ReadInt(configuration, "Ai:Replicate:DailyImageQuota", 0);
    }

    private static int ReadInt(IConfiguration cfg, string key, int fallback) =>
        int.TryParse(cfg[key], out var v) ? v : fallback;

    /// <summary>Sınır tanımlı mı (0 ya da eksi = sınırsız).</summary>
    public bool TokensLimited => _dailyTokens > 0;
    public bool ImagesLimited => _dailyImages > 0;

    /// <summary>Bugünkü token kullanımı ve sınır — durum ekranı için.</summary>
    public (long Used, int Limit) TokenUsage { get { lock (_lock) { Roll(); return (_tokens, _dailyTokens); } } }
    public (int Used, int Limit) ImageUsage { get { lock (_lock) { Roll(); return (_images, _dailyImages); } } }

    /// <summary>Yeni bir sohbet çağrısına yer var mı.</summary>
    public bool CanSpendTokens()
    {
        if (!TokensLimited) return true;
        lock (_lock) { Roll(); return _tokens < _dailyTokens; }
    }

    /// <summary>Yeni bir görsel üretimine yer var mı.</summary>
    public bool CanSpendImage()
    {
        if (!ImagesLimited) return true;
        lock (_lock) { Roll(); return _images < _dailyImages; }
    }

    public void AddTokens(int? prompt, int? completion)
    {
        var total = (prompt ?? 0) + (completion ?? 0);
        if (total <= 0) return;
        lock (_lock) { Roll(); _tokens += total; }
    }

    public void AddImage()
    {
        lock (_lock) { Roll(); _images++; }
    }

    /// <summary>Kullanıcıya gösterilecek kısa Türkçe uyarı.</summary>
    public string TokenLimitMessage =>
        $"Günlük yapay zekâ kullanım sınırına ulaşıldı ({_dailyTokens:N0} token). Yarın sıfırlanır.";

    public string ImageLimitMessage =>
        $"Günlük görsel üretim sınırına ulaşıldı ({_dailyImages:N0} görsel). Yarın sıfırlanır.";

    /// <summary>Gün değiştiyse sayaçları sıfırla. Çağıran kilidi tutuyor olmalı.</summary>
    private void Roll()
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (today == _day) return;
        _day = today;
        _tokens = 0;
        _images = 0;
    }
}
