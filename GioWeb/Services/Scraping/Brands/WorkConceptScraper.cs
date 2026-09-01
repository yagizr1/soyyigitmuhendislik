using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Work Concept — workconcept.com.tr. Kategori: /tr/kategori/{slug} · Ürün: /tr/{slug} (düz yapı)
/// </summary>
public class WorkConceptScraper : BrandScraperBase
{
    public WorkConceptScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "work-concept";
    public override string DisplayName => "Work Concept";
    public override string WebsiteUrl => "https://www.workconcept.com.tr/tr";
    protected override string BaseUrl => "https://www.workconcept.com.tr/";

    // Düz /tr/{slug} yapısında ürün olmayan gezinme sayfaları.
    private static readonly HashSet<string> NavSlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        "anasayfa", "hakkimizda", "iletisim", "urunler", "blog", "kategori",
        "products", "en", "tr", "kurumsal", "haberler", "bayilik", "galeri",
        "katalog", "kataloglar", "giris", "sifremi-unuttum", "uye-ol", "uyelik",
        "sepet", "hesabim", "favoriler", "arama", "sss",
        "yeni-urunler", "yeni-koleksiyon", "koleksiyon", "koleksiyonlar", "yeniler"
    };

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://www.workconcept.com.tr/tr/kategori/products", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(
            doc,
            p => Regex.IsMatch(p, @"^/tr/kategori/[^/]+/?$", RegexOptions.IgnoreCase),
            new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "products" });
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        return ExtractProducts(doc, p =>
        {
            var m = Regex.Match(p, @"^/tr/([^/]+)/?$", RegexOptions.IgnoreCase);
            if (!m.Success) return false;
            var seg = m.Groups[1].Value.Replace('_', '-').ToLowerInvariant();
            return !NavSlugs.Contains(seg) && !IsSeoJunkSlug(seg);
        }, requireImage: true);
    }
}
