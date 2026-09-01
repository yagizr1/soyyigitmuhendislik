using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Rapido — rapido.com.tr (WordPress portföy). Kategori: /urunler/{slug}/ · Ürün: /urun/{slug}/
/// </summary>
public class RapidoScraper : BrandScraperBase
{
    public RapidoScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "rapido";
    public override string DisplayName => "Rapido";
    public override string WebsiteUrl => "https://www.rapido.com.tr/";
    protected override string BaseUrl => "https://www.rapido.com.tr/";

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://www.rapido.com.tr/urunler", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/urunler/[^/]+/?$", RegexOptions.IgnoreCase));
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        return ExtractProducts(doc, p =>
            Regex.IsMatch(p, @"^/urun/[^/]+/?$", RegexOptions.IgnoreCase));
    }
}
