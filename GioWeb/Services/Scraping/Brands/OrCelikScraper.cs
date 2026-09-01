using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Or-Çelik — or-celik.com.tr (WordPress + WooCommerce). Kategoriler:
/// /urun-kategori/{slug}/ · Ürünler: /urun/{slug}/.
/// </summary>
public class OrCelikScraper : BrandScraperBase
{
    public OrCelikScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "or-celik";
    public override string DisplayName => "Or-Çelik";
    public override string WebsiteUrl => "https://or-celik.com.tr/";
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => "https://or-celik.com.tr/";

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://or-celik.com.tr/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/urun-kategori/[^/]+/?$", RegexOptions.IgnoreCase));
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        return ExtractProducts(doc, p =>
            Regex.IsMatch(p, @"^/urun/[^/]+/?$", RegexOptions.IgnoreCase));
    }
}
