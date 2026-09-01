using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Özel Ferforje Metal — ozelferforjemetal.com. Standart e-ticaret düzeni.
/// Kategoriler: /kategori/{slug} · Ürünler: /urun/{slug}.
/// </summary>
public class OzelFerforjeScraper : BrandScraperBase
{
    public OzelFerforjeScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "ozel-ferforje";
    public override string DisplayName => "Özel Ferforje Metal";
    public override string WebsiteUrl => "https://www.ozelferforjemetal.com/";
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => "https://www.ozelferforjemetal.com/";

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://www.ozelferforjemetal.com/kategori", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/kategori/[^/]+/?$", RegexOptions.IgnoreCase));
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        return ExtractProducts(doc, p =>
            Regex.IsMatch(p, @"^/urun/[^/]+/?$", RegexOptions.IgnoreCase));
    }
}
