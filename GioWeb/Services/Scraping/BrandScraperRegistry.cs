namespace GioWeb.Services.Scraping;

/// <summary>Kayıtlı tüm marka scraper'larını barındırır ve anahtar üzerinden çözümler.</summary>
public class BrandScraperRegistry
{
    private readonly Dictionary<string, IBrandScraper> _byKey;

    public BrandScraperRegistry(IEnumerable<IBrandScraper> scrapers)
        => _byKey = scrapers.ToDictionary(s => s.BrandKey, StringComparer.OrdinalIgnoreCase);

    /// <summary>Tüm scraper'lar (ad sırasına göre).</summary>
    public IReadOnlyList<IBrandScraper> All => _byKey.Values.OrderBy(s => s.DisplayName).ToList();

    /// <summary>Anahtara göre scraper döner; yoksa null.</summary>
    public IBrandScraper? Resolve(string? brandKey)
        => brandKey != null && _byKey.TryGetValue(brandKey, out var s) ? s : null;
}
