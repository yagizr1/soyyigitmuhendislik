using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Yılgenci Ticaret — yilgenci.com/ticaret/. Kategoriler: /ticaret/urun-kategori/{slug}
/// · Ürünler: /ticaret/urun/{slug}. Site bağlantıları kısmen sayfaya göredir (./).
/// </summary>
public class YilgenciScraper : BrandScraperBase
{
    public YilgenciScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "yilgenci";
    public override string DisplayName => "Yılgenci Ticaret";
    public override string WebsiteUrl => "https://yilgenci.com/ticaret/";
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => "https://www.yilgenci.com/ticaret/";

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://www.yilgenci.com/ticaret/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/ticaret/urun-kategori/[^/]+/?$", RegexOptions.IgnoreCase));
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        // pageUrl vermiyoruz: kategori URL sonu slash'sız; göreli "urun/..." bağlantısı
        // BaseUrl ile /ticaret/ köküne çözümlensin (Erensan ile aynı kalıp).
        return ExtractProducts(doc, p =>
            Regex.IsMatch(p, @"^/ticaret/urun/[^/]+/?$", RegexOptions.IgnoreCase));
    }
}
