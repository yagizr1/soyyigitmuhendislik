using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Doxa — doxa.com.tr. Kategori: /tr/{slug}/ · Ürün: /tr/{kategori}/{slug}/
/// </summary>
public class DoxaScraper : BrandScraperBase
{
    public DoxaScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "doxa";
    public override string DisplayName => "Doxa";
    public override string WebsiteUrl => "https://doxa.com.tr/tr/";
    protected override string BaseUrl => "https://doxa.com.tr/";

    // Üst seviye /tr/{slug}/ formatında olan ama kategori OLMAYAN sayfalar.
    private static readonly HashSet<string> NonCategorySlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        "kurumsal", "iletisim", "e-kutuphane", "blog", "tasarimcilar",
        "urunler", "bayisiparis", "tasarim", "uretim-tesisleri"
    };

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        // Doxa'da ayrı bir "/tr/urunler/" sayfası yok (404); kategoriler ana sayfanın menüsünde,
        // /tr/{slug}/ formatında. Kurumsal sayfaları NonCategorySlugs ile hariç tutuyoruz.
        var doc = await LoadAsync("https://doxa.com.tr/tr/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/tr/[^/]+/?$", RegexOptions.IgnoreCase), NonCategorySlugs);
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        var slug = Regex.Escape(category.ExternalId);
        // Kategori altındaki /tr/{kategori}/{urun}/ yolları = ürün
        return ExtractProducts(doc, p =>
            Regex.IsMatch(p, $@"^/tr/{slug}/[^/]+/?$", RegexOptions.IgnoreCase));
    }
}
