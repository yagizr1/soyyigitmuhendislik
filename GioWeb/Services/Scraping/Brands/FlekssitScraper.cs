using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Flekssit — flekssit.com.tr. Düz yapı: kategori ve ürün /{slug}.
/// Kategoriler sabit listeden; ürünler kategori sayfasından çekilir.
/// </summary>
public class FlekssitScraper : BrandScraperBase
{
    public FlekssitScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "flekssit";
    public override string DisplayName => "Flekssit";
    public override string WebsiteUrl => "https://www.flekssit.com.tr/";
    protected override string BaseUrl => "https://www.flekssit.com.tr/";

    // Flekssit kategori menüsü (flekssit.com.tr ana sayfa menüsünden).
    private static readonly (string Slug, string Name)[] Categories =
    {
        ("vip-gruplari", "Vip Grupları"),
        ("yonetici_gruplari", "Yönetici Grupları"),
        ("calisma-gruplari", "Çalışma Grupları"),
        ("meshli-koltuklar", "Meshli Koltuklar"),
        ("yonetici-koltuklari", "Yönetici Koltukları"),
        ("operasyonel-koltuklar", "Operasyonel Koltuklar"),
        ("koltuklar-sandalyeler", "Koltuklar & Sandalyeler"),
        ("oturma-grubu", "Oturma Grubu"),
        ("loby-bekleme", "Loby & Bekleme"),
        ("depolama-sistemleri", "Depolama Sistemleri"),
        ("metal-urunler", "Metal Ürünler"),
        ("akustik-odalar", "Akustik Odalar"),
        ("toplanti-konferans-katlanir-masa", "Toplantı & Konferans - Katlanır Masa"),
        ("bolme-panelleri", "Bölme Panelleri"),
        ("cool-working", "Cool Working"),
    };

    private static readonly HashSet<string> NavSlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        "urunler", "kurumsal", "iletisim", "kariyer", "haberler", "medya",
        "projeler", "belgeler", "gizlilik-ve-guvenlik", "en", "tr", "giris",
        "sifremi-unuttum", "flekssit", "flekssitoffice", "katalog", "kataloglar",
        "uye-ol", "uyelik", "sepet", "hesabim", "favoriler", "begenilenler",
        "arama", "anasayfa", "hakkimizda", "bayilik", "sss", "blog",
        "yeni-urunler", "yeni-koleksiyon", "koleksiyon", "koleksiyonlar", "yeniler"
    };

    public override Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        IReadOnlyList<ScrapedCategory> cats = Categories
            .Select(c => new ScrapedCategory
            {
                ExternalId = c.Slug,
                Name = c.Name,
                Url = Abs("/" + c.Slug)
            })
            .ToList();
        return Task.FromResult(cats);
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();

        var catSlugs = new HashSet<string>(
            Categories.Select(c => c.Slug.Replace('_', '-').ToLowerInvariant()),
            StringComparer.OrdinalIgnoreCase);
        return ExtractProducts(doc, p =>
        {
            var m = Regex.Match(p, @"^/([^/.]+)/?$", RegexOptions.IgnoreCase);
            if (!m.Success) return false;
            // Alt çizgileri normalize et (örn. "Sifremi_Unuttum" -> "sifremi-unuttum").
            var seg = m.Groups[1].Value.Replace('_', '-').ToLowerInvariant();
            return !catSlugs.Contains(seg) && !NavSlugs.Contains(seg) && !IsSeoJunkSlug(seg);
        }, requireImage: true);
    }
}
