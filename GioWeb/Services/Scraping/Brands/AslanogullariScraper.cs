using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Aslanoğulları Doğanay — aslanogullari.com.tr (WordPress). Kategoriler:
/// /category/{slug}/ · Ürünler: /{slug}/ (kategoriden bağımsız, ana site kök seviyesinde).
/// </summary>
public class AslanogullariScraper : BrandScraperBase
{
    public AslanogullariScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "aslanogullari";
    public override string DisplayName => "Aslanoğulları Doğanay";
    public override string WebsiteUrl => "https://aslanogullari.com.tr/";
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => "https://aslanogullari.com.tr/";

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://aslanogullari.com.tr/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/category/[^/]+/?$", RegexOptions.IgnoreCase));
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        // Ürünler /{slug}/ formatında; kategori URL'leri /category/... ile ayrılır.
        return ExtractProducts(doc, p =>
        {
            if (!Regex.IsMatch(p, @"^/[^/]+/?$", RegexOptions.IgnoreCase)) return false;
            return !p.StartsWith("/category/", StringComparison.OrdinalIgnoreCase)
                && !p.StartsWith("/wp-", StringComparison.OrdinalIgnoreCase)
                && !p.StartsWith("/en/", StringComparison.OrdinalIgnoreCase);
        }, pageUrl: category.Url, requireImage: true);
    }
}
