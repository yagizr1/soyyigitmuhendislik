using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Sancaklı Metal — sancaklimetal.com. Yapı düz: kategoriler ve ürünler aynı /{slug}
/// formatında. Site menüsü açılır dropdown'larda ÜST kategorinin altındaki ÜRÜNLERİ
/// de aynı seviyede HTML'e basıyor → /urunler sayfasından tüm slug'ları çekersek
/// ürünleri de "kategori" sayıyorduk. Bu yüzden ÜST kategori listesi sabit tutuldu.
/// </summary>
public class SancakliScraper : BrandScraperBase
{
    public SancakliScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "sancakli";
    public override string DisplayName => "Sancaklı Metal";
    public override string WebsiteUrl => "https://www.sancaklimetal.com/";
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => "https://www.sancaklimetal.com/";

    // /urunler menüsündeki ÜST seviye kategoriler. Sancaklı dropdown yapısı
    // alt kategorileri (ör. dikdortgen-profiller) da menü HTML'inde bastığı için
    // sayfayı tarayıp slug toplamak yerine bu sabit liste kullanılıyor.
    private static readonly (string Slug, string Name)[] TopCategories =
    {
        ("boru-ve-profiller",    "Boru ve Profiller"),
        ("saclar",               "Saclar"),
        ("celik-hasir",          "Çelik Hasır"),
        ("paslanmaz",            "Paslanmaz"),
        ("fittings",             "Fittings"),
        ("ipe-hea-heb-demiri",   "IPE-HEA-HEB Demiri"),
        ("npu-demiri",           "NPU Demiri"),
        ("cit-sistemleri",       "Çit Sistemleri"),
        ("dort-kose",            "Dört Köşe"),
        ("t-demiri",             "T Demiri"),
        ("silme-demiri",         "Silme Demiri"),
        ("npi-demiri",           "NPI Demiri"),
        ("hirdavat-malzemeleri", "Hırdavat Malzemeleri"),
        ("kosebent",             "Köşebent"),
        ("paslanmaz-malzemeler", "Paslanmaz Malzemeler"),
        ("lama-demir",           "Lama Demir"),
        ("sandvic-panel",        "Sandviç Panel"),
    };

    public override Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        IReadOnlyList<ScrapedCategory> cats = TopCategories
            .Select(t => new ScrapedCategory
            {
                ExternalId = t.Slug,
                Name = t.Name,
                Url = BaseUrl + t.Slug
            }).ToList();
        return Task.FromResult(cats);
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();

        var topSet = TopCategories.Select(t => t.Slug).ToHashSet(StringComparer.OrdinalIgnoreCase);

        return ExtractProducts(doc, p =>
        {
            if (!Regex.IsMatch(p, @"^/[^/]+/?$", RegexOptions.IgnoreCase)) return false;
            var slug = p.Trim('/').ToLowerInvariant();
            if (slug == category.ExternalId) return false;
            if (topSet.Contains(slug)) return false;
            // Diğer kurumsal/yardımcı sayfalar
            return slug switch
            {
                "" or "urunler" or "hakkimizda" or "iletisim" or "blog" or "blog-1"
                  or "galeri" or "teknik-bilgiler" or "fiyat-listesi" or "kariyer"
                  or "kvkk" or "ik" or "bayilikler" or "bayilikler-1" or "hizmetlerimiz"
                  or "hizmetlerimiz-1"
                  // Hizmetler alt sayfaları — üretim/işleme servisleri, ürün değil
                  or "lazer-kesim" or "abkant-bukum" or "kaynakli-imalat"
                  or "giyotin-kesim" or "cizim-ve-imalat" or "kumlama"
                  // Fiyat listesi alt sayfaları
                  or "boru-fiyat-listesi" or "profil-fiyat-listesi"
                  or "celik-hasir-fiyat-listesi" or "metal-agirlik-hesaplama"
                  or "disli-ek-parcalar" or "kaynakli-ek-parcalar" => false,
                _ => true
            };
        });
    }
}
