using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Baccata — baccata.com.tr. Düz yapı: kategori ve ürün /tr/{slug}.
/// Kategoriler sabit listeden; ürünler kategori sayfasından çekilir.
/// </summary>
public class BaccataScraper : BrandScraperBase
{
    public BaccataScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "baccata";
    public override string DisplayName => "Baccata";
    public override string WebsiteUrl => "https://www.baccata.com.tr/";
    protected override string BaseUrl => "https://www.baccata.com.tr/";

    // Baccata kategori menüsü (site yapısından).
    private static readonly (string Slug, string Name)[] Categories =
    {
        ("yonetici-koltuklari", "Yönetici Koltukları"),
        ("makam-koltuklari", "Makam Koltukları"),
        ("calisma-koltuklari", "Çalışma Koltukları"),
        ("misafir-koltuklari", "Misafir Koltukları"),
        ("bekleme-koltuklari", "Bekleme Koltukları"),
        ("kanepeler", "Kanepeler"),
        ("tabureler", "Tabureler"),
    };

    private static readonly HashSet<string> NavSlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        "urunler", "kurumsal", "iletisim", "blog", "fabrika", "satis-noktalari",
        "begenilenler", "turkiye", "en", "tr", "anasayfa", "hakkimizda",
        "katalog", "kataloglar", "giris", "sifremi-unuttum", "uye-ol", "uyelik",
        "sepet", "hesabim", "favoriler", "arama", "bayilik", "sss",
        "yeni-urunler", "yeni-koleksiyon", "koleksiyon", "koleksiyonlar", "yeniler"
    };

    public override Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        IReadOnlyList<ScrapedCategory> cats = Categories
            .Select(c => new ScrapedCategory
            {
                ExternalId = c.Slug,
                Name = c.Name,
                Url = Abs("/tr/" + c.Slug)
            })
            .ToList();
        return Task.FromResult(cats);
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();

        var catSlugs = new HashSet<string>(Categories.Select(c => c.Slug), StringComparer.OrdinalIgnoreCase);
        // Baccata kategori sayfasında ürün linkleri sayfaya görelidir ("urun-slug");
        // bu yüzden çözümleme tabanı olarak kategori URL'i verilir.
        return ExtractProducts(doc, p =>
        {
            var m = Regex.Match(p, @"^/tr/([^/]+)/?$", RegexOptions.IgnoreCase);
            if (!m.Success) return false;
            var seg = m.Groups[1].Value.Replace('_', '-').ToLowerInvariant();
            return !catSlugs.Contains(seg) && !NavSlugs.Contains(seg) && !IsSeoJunkSlug(seg);
        }, category.Url, requireImage: true);
    }

    public override async Task EnrichProductAsync(ScrapedProduct product, CancellationToken ct)
    {
        if (product.DetailLoaded) return;
        product.DetailLoaded = true;
        if (string.IsNullOrEmpty(product.ProductUrl)) { SeedListingImage(product); return; }

        var doc = await LoadAsync(product.ProductUrl, ct);
        if (doc == null) { SeedListingImage(product); return; }

        product.Images = ExtractGalleryImages(doc, product.ProductUrl, product.ExternalId, product.ImageUrl);
        if (product.Images.Count == 0) SeedListingImage(product);

        // "Koleksiyon Ürünleri" — sayfada id="relatedProducts" iki kez geçer:
        // ilki gerçek koleksiyon sekmesi, ikincisi kategori benzer ürünleridir.
        var section = doc.DocumentNode
            .SelectNodes("//*[@id='relatedProducts']")?
            .FirstOrDefault();
        if (section == null) return;

        var navAndCats = new HashSet<string>(NavSlugs, StringComparer.OrdinalIgnoreCase);
        foreach (var c in Categories) navAndCats.Add(c.Slug);

        var items = ExtractProductsFromNode(section, p =>
        {
            var m = Regex.Match(p, @"^/tr/([^/]+)/?$", RegexOptions.IgnoreCase);
            if (!m.Success) return false;
            var seg = m.Groups[1].Value.Replace('_', '-').ToLowerInvariant();
            return !navAndCats.Contains(seg) && !IsSeoJunkSlug(seg);
        }, product.ProductUrl, requireImage: true);

        product.CollectionItems = items
            .Where(i => i.ExternalId != product.ExternalId)
            .Select(i => { i.Selected = true; return i; })
            .ToList();
    }
}
