using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Dec Ofis — decofis.com.tr (WooCommerce). Kategori: /urun-kategori/{slug}/ · Ürün: /urun/{slug}/
/// </summary>
public class DecOfisScraper : BrandScraperBase
{
    public DecOfisScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "dec-ofis";
    public override string DisplayName => "Dec Ofis";
    public override string WebsiteUrl => "https://www.decofis.com.tr/";
    protected override string BaseUrl => "https://www.decofis.com.tr/";

    private static bool IsProduct(string p) =>
        Regex.IsMatch(p, @"^/urun/[^/]+/?$", RegexOptions.IgnoreCase);

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://www.decofis.com.tr/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();
        return ExtractCategories(doc, p =>
            Regex.IsMatch(p, @"^/urun-kategori/[^/]+/?$", RegexOptions.IgnoreCase));
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        // WooCommerce sayfalama: {kategoriUrl}page/{n}/
        var all = new Dictionary<string, ScrapedProduct>(StringComparer.OrdinalIgnoreCase);
        var baseUrl = category.Url.TrimEnd('/') + "/";
        for (var page = 1; page <= 25; page++)
        {
            ct.ThrowIfCancellationRequested();
            var url = page == 1 ? baseUrl : $"{baseUrl}page/{page}/";
            var doc = await LoadAsync(url, ct);
            if (doc == null) break;
            var items = ExtractProducts(doc, IsProduct);
            var added = 0;
            foreach (var it in items)
                if (all.TryAdd(it.ProductUrl, it)) added++;
            if (added == 0) break; // yeni ürün yoksa son sayfaya gelindi
        }
        return all.Values.ToList();
    }
}
