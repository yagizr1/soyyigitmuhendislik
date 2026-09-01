using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Zafer Boru Profil — zaferboruprofil.com.tr. Kategoriler: /kategori/{id}/{slug}
/// · Ürünler: /urun/{id}/{slug}. Listeleme kartı sade (img yok), ad anchor metnindedir.
/// </summary>
public class ZaferScraper : BrandScraperBase
{
    public ZaferScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "zafer-boru-profil";
    public override string DisplayName => "Zafer Boru Profil";
    public override string WebsiteUrl => "https://zaferboruprofil.com.tr/";
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => "https://zaferboruprofil.com.tr/";

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://zaferboruprofil.com.tr/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/kategori/\d+/[^/]+/?$", RegexOptions.IgnoreCase));
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        return ExtractProducts(doc, p =>
            Regex.IsMatch(p, @"^/urun/\d+/[^/]+/?$", RegexOptions.IgnoreCase));
    }
}
