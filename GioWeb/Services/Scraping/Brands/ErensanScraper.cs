using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Erensan Demir Çelik — erensandemir.com. Klasik HTML, WP/WC değil.
/// Kategoriler: /urun-kategori/{slug} · Ürünler: /urun/{slug} (kategoriden bağımsız, flat).
/// </summary>
public class ErensanScraper : BrandScraperBase
{
    public ErensanScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "erensan";
    public override string DisplayName => "Erensan Demir Çelik";
    public override string WebsiteUrl => "https://erensandemir.com/";
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => "https://erensandemir.com/";

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://erensandemir.com/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/urun-kategori/[^/]+/?$", RegexOptions.IgnoreCase));
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        // Ürünler /urun/{slug} formatında, kategoriden bağımsız.
        // pageUrl vermiyoruz: kategori URL'inde sonek slash olmadığından göreli
        // "urun/..." bağlantısı yanlış yere çözülürdü; BaseUrl ile site köküne çözümlensin.
        return ExtractProducts(doc, p =>
            Regex.IsMatch(p, @"^/urun/[^/]+/?$", RegexOptions.IgnoreCase));
    }
}
