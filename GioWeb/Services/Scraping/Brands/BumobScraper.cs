using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Bümob — bumob.com (WooCommerce, iç içe kategoriler + sayfalama).
/// Kategori: /urun-kategori/.../ · Ürün: /urun/{slug}/
/// </summary>
public class BumobScraper : BrandScraperBase
{
    public BumobScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "bumob";
    public override string DisplayName => "Bümob";
    public override string WebsiteUrl => "https://bumob.com/";
    protected override string BaseUrl => "https://bumob.com/";

    private static bool IsProduct(string p) =>
        Regex.IsMatch(p, @"^/urun/[^/]+/?$", RegexOptions.IgnoreCase);

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await LoadAsync("https://bumob.com/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();

        // İç içe kategoriler — ExternalId olarak tam alt-yol kullanılır (benzersizlik için).
        var result = new Dictionary<string, ScrapedCategory>(StringComparer.OrdinalIgnoreCase);
        var anchors = doc.DocumentNode.SelectNodes("//a[@href]");
        if (anchors == null) return Array.Empty<ScrapedCategory>();

        foreach (var a in anchors)
        {
            var abs = Abs(a.GetAttributeValue("href", ""));
            var path = PathOf(abs);
            var m = Regex.Match(path, @"^/urun-kategori/(.+?)/?$", RegexOptions.IgnoreCase);
            if (!m.Success) continue;
            var sub = m.Groups[1].Value;            // örn. "ofis-koltuklari/yonetici-koltuklari"
            if (sub.Contains("feed") || sub.Contains("page/")) continue;

            var name = Clean(a.GetAttributeValue("title", "") is { Length: > 0 } t ? t : a.InnerText);
            if (string.IsNullOrEmpty(name)) name = sub.Split('/').Last().Replace('-', ' ');
            if (!result.ContainsKey(sub))
                result[sub] = new ScrapedCategory { ExternalId = sub, Name = name, Url = abs };
        }
        return result.Values.OrderBy(c => c.Name).ToList();
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var all = new Dictionary<string, ScrapedProduct>(StringComparer.OrdinalIgnoreCase);
        var baseUrl = category.Url.TrimEnd('/') + "/";
        for (var page = 1; page <= 30; page++)
        {
            ct.ThrowIfCancellationRequested();
            var url = page == 1 ? baseUrl : $"{baseUrl}page/{page}/";
            HtmlDocument? doc = await LoadAsync(url, ct);
            if (doc == null) break;
            var items = ExtractProducts(doc, IsProduct);
            var added = 0;
            foreach (var it in items)
                if (all.TryAdd(it.ProductUrl, it)) added++;
            if (added == 0) break;
        }
        return all.Values.ToList();
    }
}
