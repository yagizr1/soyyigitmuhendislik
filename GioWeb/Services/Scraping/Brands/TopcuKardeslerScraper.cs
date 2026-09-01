using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Topçu Kardeşler Demir San. — topcukardesler.com. Ferforje motif/aksesuar üreticisi.
/// Kategoriler: /urunler/{slug} (örn. /urunler/yaprakli-kare-motifler).
/// Ürünler: /{kategori-slug}/{id}-{tk-kod} (örn. /yaprakli-kare-motifler/448-tk-206) — DİKKAT: ürün URL'inde /urunler/ prefix yok.
/// Pagination: /urunler/{slug}/{sayfa-no} (1..N).
/// </summary>
public class TopcuKardeslerScraper : BrandScraperBase
{
    public TopcuKardeslerScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "topcu-kardesler";
    public override string DisplayName => "Topçu Kardeşler";
    public override string WebsiteUrl => "https://topcukardesler.com/";
    public override string[] Sectors => new[] { "metal" };
    protected override string BaseUrl => "https://topcukardesler.com/";

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://topcukardesler.com/urunler/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/urunler/[^/]+/?$", RegexOptions.IgnoreCase));
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var first = await LoadAsync(category.Url, ct);
        if (first == null) return Array.Empty<ScrapedProduct>();

        // İlk sayfanın ürünleri.
        // pageUrl vermiyoruz: ürün href'i "yaprakli-kare-motifler/448-tk-206" şeklinde göreli;
        // BaseUrl köküne çözümlensin (Erensan/Yılgenci ile aynı tuzak — bkz. memory).
        var products = ExtractProducts(first, IsProductUrl).ToDictionary(p => p.ProductUrl!, p => p, StringComparer.OrdinalIgnoreCase);

        // Pagination — kategori URL altındaki sayfa numaralarını bul.
        var slug = LastSegment(category.Url);
        var pageNums = FindPageNumbers(first, slug);
        foreach (var n in pageNums.Where(n => n >= 2))
        {
            var pageUrl = $"https://topcukardesler.com/urunler/{slug}/{n}";
            var pageDoc = await LoadAsync(pageUrl, ct);
            if (pageDoc == null) continue;
            foreach (var p in ExtractProducts(pageDoc, IsProductUrl))
            {
                if (!products.ContainsKey(p.ProductUrl!))
                    products[p.ProductUrl!] = p;
            }
        }
        return products.Values.ToList();
    }

    private static bool IsProductUrl(string path)
        => Regex.IsMatch(path, @"^/[^/]+/\d+-[^/]+/?$", RegexOptions.IgnoreCase);

    /// <summary>
    /// Topçu Kardeşler detay sayfasında ek galeri görseli yok — tek bir ana görsel mevcut.
    /// Base sınıfın genel galeri tarayıcısı UI ikonlarını ve CMS asset'lerini hücre olarak
    /// listelediği için boş kareler doluyordu. Burada sadece listing görselini ana görsel
    /// olarak set edip detay sayfasından açıklamayı çekiyoruz.
    /// </summary>
    public override async Task EnrichProductAsync(ScrapedProduct product, CancellationToken ct)
    {
        if (product.DetailLoaded) return;
        product.DetailLoaded = true;
        SeedListingImage(product);

        if (string.IsNullOrEmpty(product.ProductUrl)) return;
        var doc = await LoadAsync(product.ProductUrl, ct);
        if (doc == null) return;
        product.Description ??= ExtractDescription(doc);
    }

    /// <summary>Kategori sayfasındaki pagination anchor'larından numaraları toplar.</summary>
    private static IReadOnlyCollection<int> FindPageNumbers(HtmlDocument doc, string categorySlug)
    {
        var set = new HashSet<int>();
        var anchors = doc.DocumentNode.SelectNodes("//a[@href]");
        if (anchors == null) return set;
        var rx = new Regex($@"(?:^|/)urunler/{Regex.Escape(categorySlug)}/(\d+)/?$", RegexOptions.IgnoreCase);
        foreach (var a in anchors)
        {
            var href = a.GetAttributeValue("href", "")?.Trim();
            if (string.IsNullOrEmpty(href)) continue;
            var m = rx.Match(href);
            if (m.Success && int.TryParse(m.Groups[1].Value, out var n) && n >= 1 && n <= 200)
                set.Add(n);
        }
        return set;
    }
}
