using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// İsaş Demir — isasdemir.com (Heweso CMS). Ürün listesi:
/// https://www.isasdemir.com/267-urunler.html → kategori kartları
/// (/268-profil-cesitleri.html …). Kategori sayfalarında ayrı ürün URL'si yok;
/// sol sekme menüsü (<c>list-group-item</c> / <c>bhoechie-tab-content</c>) her
/// alt ürünü temsil eder; galeri <c>uploads/gallery/…</c> lightbox'larından gelir.
/// Sekmesiz sayfalar (ör. Çelik Hasır) tek ürün olarak sayılır.
/// </summary>
public class IsasDemirScraper : BrandScraperBase
{
    // https://www.isasdemir.com/267-urunler.html kartları — site CMS'i nadiren
    // değişir; canlı çekim windows-1254 / bot koruması yüzünden boş dönebildiği için
    // üst kategori listesi sabit (Sancaklı ile aynı yaklaşım).
    private static readonly (string Slug, string Name, string Path)[] TopCategories =
    {
        ("profil-cesitleri",     "Profil Çeşitleri",      "268-profil-cesitleri.html"),
        ("demir-boru-cesitleri", "Demir Boru Çeşitleri",  "269-demir-boru-cesitleri.html"),
        ("demir-cesitleri",      "Demir Çeşitleri",       "270-demir-cesitleri.html"),
        ("sac-cesitleri",        "Sac Çeşitleri",         "271-sac-cesitleri.html"),
        ("celik-hasir",          "Çelik Hasır",           "304-celik-hasir.html"),
        ("diger-urunler",        "Diğer Ürünler",         "272-diger-urunler.html"),
    };

    public IsasDemirScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "isasdemir";
    public override string DisplayName => "İsaş Demir";
    public override string WebsiteUrl => "https://www.isasdemir.com/";
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => "https://www.isasdemir.com/";

    public override Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        IReadOnlyList<ScrapedCategory> cats = TopCategories
            .Select(t => new ScrapedCategory
            {
                ExternalId = t.Slug,
                Name = t.Name,
                Url = BaseUrl + t.Path
            }).ToList();
        return Task.FromResult(cats);
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();

        var panels = doc.DocumentNode.SelectNodes("//div[contains(@class,'bhoechie-tab-content')]");
        if (panels != null && panels.Count > 0)
        {
            var list = new List<ScrapedProduct>();
            foreach (var panel in panels)
            {
                var titleNode = panel.SelectSingleNode(".//div[contains(@class,'SolTabMenu-Baslik')]");
                var name = Clean(titleNode?.InnerText);
                if (string.IsNullOrEmpty(name)) continue;

                var slug = Slugify(name);
                var images = ExtractPanelGallery(panel);
                var desc = ExtractPanelDescription(panel);

                list.Add(new ScrapedProduct
                {
                    ExternalId = $"{category.ExternalId}-{slug}",
                    Name = name,
                    ImageUrl = images.FirstOrDefault()?.Url,
                    ProductUrl = $"{category.Url}#{slug}",
                    Description = desc,
                    Images = images,
                    DetailLoaded = true // ayrı detay sayfası yok; her şey bu panelde
                });
            }
            return list;
        }

        // Sekmesiz kategori (Çelik Hasır): sayfanın kendisi tek ürün.
        var pageName = Clean(doc.DocumentNode.SelectSingleNode("//h1")?.InnerText);
        if (string.IsNullOrEmpty(pageName)) pageName = category.Name;
        var pageImages = ExtractPanelGallery(doc.DocumentNode);
        if (pageImages.Count == 0 && string.IsNullOrEmpty(pageName))
            return Array.Empty<ScrapedProduct>();

        return new[]
        {
            new ScrapedProduct
            {
                ExternalId = category.ExternalId,
                Name = pageName,
                ImageUrl = pageImages.FirstOrDefault()?.Url,
                ProductUrl = category.Url,
                Description = ExtractPanelDescription(doc.DocumentNode),
                Images = pageImages,
                DetailLoaded = true
            }
        };
    }

    /// <summary>Detay zaten GetProductsAsync'te dolduruldu — tekrar istek atılmaz.</summary>
    public override Task EnrichProductAsync(ScrapedProduct product, CancellationToken ct)
    {
        product.DetailLoaded = true;
        if (product.Images.Count == 0) SeedListingImage(product);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Panel (veya sayfa) içindeki lightbox galeri bağlantılarından görselleri toplar.
    /// Tam boy: href; yoksa img src (küçük k_ önekli sürüm tercih edilmez).
    /// </summary>
    private List<ScrapedImage> ExtractPanelGallery(HtmlNode root)
    {
        var result = new List<ScrapedImage>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var anchors = root.SelectNodes(".//a[@href and (contains(@class,'gallery') or @data-gallery or contains(@href,'uploads/gallery'))]");
        if (anchors != null)
        {
            foreach (var a in anchors)
            {
                var href = a.GetAttributeValue("href", "")?.Trim();
                if (string.IsNullOrEmpty(href) || href.StartsWith("#", StringComparison.Ordinal)) continue;
                if (!href.Contains("uploads/gallery", StringComparison.OrdinalIgnoreCase) &&
                    !href.Contains("/uploads/", StringComparison.OrdinalIgnoreCase))
                    continue;

                var url = Abs(href);
                // Thumbnail (k_ prefix) yerine mümkünse tam boy href kullanıldı.
                url = PreferFullGalleryUrl(url);
                if (!seen.Add(url)) continue;

                result.Add(new ScrapedImage
                {
                    Url = url,
                    Selected = true,
                    IsMain = result.Count == 0
                });
            }
        }

        if (result.Count == 0)
        {
            var imgs = root.SelectNodes(".//img[@src]");
            if (imgs != null)
            {
                foreach (var img in imgs)
                {
                    var src = PickImage(img);
                    if (string.IsNullOrEmpty(src)) continue;
                    if (!src.Contains("uploads/gallery", StringComparison.OrdinalIgnoreCase)) continue;
                    src = PreferFullGalleryUrl(src);
                    if (!seen.Add(src)) continue;
                    result.Add(new ScrapedImage { Url = src, Selected = true, IsMain = result.Count == 0 });
                }
            }
        }

        return result;
    }

    /// <summary>İçerikten tabloyu atıp kısa açıklama metni üretir.</summary>
    private static string? ExtractPanelDescription(HtmlNode root)
    {
        var content = root.SelectSingleNode(".//div[contains(@class,'SolTabMenu-UrunIcerik')]") ?? root;
        // Tablolar ölçü listesi — açıklamaya katma.
        foreach (var table in content.SelectNodes(".//table")?.ToList() ?? Enumerable.Empty<HtmlNode>())
            table.Remove();
        foreach (var gal in content.SelectNodes(".//a[contains(@class,'gallery') or @data-gallery]")?.ToList()
                 ?? Enumerable.Empty<HtmlNode>())
            gal.Remove();

        var text = HtmlEntity.DeEntitize(content.InnerText ?? "");
        text = Regex.Replace(text, @"\s+", " ").Trim();
        if (text.Length > 800) text = text[..800].TrimEnd() + "…";
        return string.IsNullOrWhiteSpace(text) ? null : text;
    }

    /// <summary>
    /// Heweso küçük önizleme: <c>k_282018….jpg</c> → tam boy <c>282018….jpg</c>.
    /// </summary>
    private static string PreferFullGalleryUrl(string url)
    {
        return Regex.Replace(url, @"/(k_)([^/]+)$", "/$2", RegexOptions.IgnoreCase);
    }

}
