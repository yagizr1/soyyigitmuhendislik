using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using HtmlAgilityPack;
// CodePagesEncodingProvider — windows-1254 decode (DecodeHtml)

namespace GioWeb.Services.Scraping;

/// <summary>
/// Marka scraper'ları için ortak altyapı: nazik HTTP indirme, HTML ayrıştırma yardımcıları,
/// ürün/kategori kartı çıkarımı. Somut scraper'lar yalnızca markaya özel URL kalıplarını verir.
/// </summary>
public abstract class BrandScraperBase : IBrandScraper
{
    private readonly IHttpClientFactory _httpFactory;

    protected BrandScraperBase(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;

    public abstract string BrandKey { get; }
    public abstract string DisplayName { get; }
    public abstract string WebsiteUrl { get; }

    /// <summary>Varsayılan sektör — "office" (Ofis Mobilya). Metal/İnşaat gibi
    /// başka sektörlerdeki scraper'lar override eder.</summary>
    public virtual string[] Sectors => new[] { "office" };

    /// <summary>Göreli bağlantıların çözümleneceği temel adres.</summary>
    protected abstract string BaseUrl { get; }

    public abstract Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct);
    public abstract Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct);

    /// <summary>
    /// Varsayılan: scraper'a özel indirme yapmaz (null döner → paylaşılan "scraper" HttpClient kullanılır).
    /// Login arkasındaki B2B portallar (Kartepe gibi) override edip kendi cookie'li client'larıyla indirir.
    /// </summary>
    public virtual Task<byte[]?> DownloadImageAsync(string url, CancellationToken ct) => Task.FromResult<byte[]?>(null);

    // ---- HTTP ----------------------------------------------------------

    /// <summary>Sayfayı nazikçe indirir (rastgele gecikme + 1 retry) ve HtmlDocument döner.</summary>
    protected async Task<HtmlDocument?> LoadAsync(string url, CancellationToken ct)
    {
        for (var attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                // Nezaket gecikmesi — siteyi yormamak ve bot tespitinden kaçınmak için.
                await Task.Delay(Random.Shared.Next(800, 1500), ct);

                var client = _httpFactory.CreateClient("scraper");
                // GetStringAsync windows-1254 vb. kod sayfalarında patlar (CodePages
                // kaydı yoksa "invalid character set"). Byte okuyup charset'e göre çözeriz.
                using var resp = await client.GetAsync(url, ct);
                if (!resp.IsSuccessStatusCode) return null;
                var bytes = await resp.Content.ReadAsByteArrayAsync(ct);
                if (bytes.Length == 0) return null;
                var html = DecodeHtml(bytes, resp.Content.Headers.ContentType?.CharSet);
                if (string.IsNullOrWhiteSpace(html)) return null;

                var doc = new HtmlDocument();
                doc.LoadHtml(html);
                return doc;
            }
            catch (OperationCanceledException) { throw; }
            catch when (attempt == 0)
            {
                await Task.Delay(1500, ct); // tek retry
            }
            catch
            {
                return null;
            }
        }
        return null;
    }

    /// <summary>
    /// Content-Type charset (örn. windows-1254 / iso-8859-9) ile decode eder.
    /// Bilinmeyen/kayıtsız kod sayfalarında UTF-8'e düşer — link/HTML yapısı korunur.
    /// </summary>
    private static string DecodeHtml(byte[] bytes, string? charset)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        if (!string.IsNullOrWhiteSpace(charset))
        {
            try
            {
                // Bazı sunucular "Charset=windows-1254" tırnaklı gönderir.
                var name = charset.Trim().Trim('"');
                return Encoding.GetEncoding(name).GetString(bytes);
            }
            catch (ArgumentException) { /* bilinmeyen charset */ }
        }
        return Encoding.UTF8.GetString(bytes);
    }

    // ---- URL yardımcıları ----------------------------------------------

    /// <summary>Göreli href'i site köküne göre mutlak adrese çevirir.</summary>
    protected string Abs(string href) => AbsFrom(BaseUrl, href);

    /// <summary>
    /// Göreli href'i, verilen sayfa adresine göre mutlak adrese çevirir.
    /// (Bazı siteler "/tr/x" sayfasında "urun-slug" gibi sayfaya göreli link verir.)
    /// </summary>
    protected static string AbsFrom(string baseUrl, string? href)
    {
        href = (href ?? "").Trim();
        if (string.IsNullOrEmpty(href)) return "";
        href = href.Replace("/./", "/"); // bazı siteler "./" prefix kullanıyor
        if (href.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return href;
        return Uri.TryCreate(new Uri(baseUrl), href, out var abs) ? abs.ToString() : href;
    }

    /// <summary>Bir URL'in yol kısmını ('/a/b/c') döner.</summary>
    protected static string PathOf(string url)
    {
        if (string.IsNullOrEmpty(url)) return "";
        if (Uri.TryCreate(url, UriKind.Absolute, out var u)) return u.AbsolutePath;
        var q = url.IndexOf('?');
        return q >= 0 ? url[..q] : url;
    }

    /// <summary>URL yolunun son anlamlı segmentini döner (slug).</summary>
    protected static string LastSegment(string url)
    {
        var path = PathOf(url).TrimEnd('/');
        var idx = path.LastIndexOf('/');
        return idx >= 0 ? path[(idx + 1)..] : path;
    }

    // ---- HTML yardımcıları ---------------------------------------------

    /// <summary>Bir img düğümünden gerçek görsel adresini çıkarır (lazyload öznitelikleri dahil).</summary>
    protected string? PickImage(HtmlNode? img)
    {
        if (img == null) return null;
        foreach (var attr in new[] { "data-src", "data-lazy-src", "data-original", "data-lazy", "src" })
        {
            var v = img.GetAttributeValue(attr, "")?.Trim();
            if (!string.IsNullOrEmpty(v) && !v.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                return Abs(v);
        }
        foreach (var attr in new[] { "data-srcset", "srcset" })
        {
            var v = img.GetAttributeValue(attr, "")?.Trim();
            if (!string.IsNullOrEmpty(v))
            {
                var first = v.Split(',')[0].Trim().Split(' ')[0].Trim();
                if (!string.IsNullOrEmpty(first) && !first.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                    return Abs(first);
            }
        }
        return null;
    }

    protected static string Clean(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        text = HtmlEntity.DeEntitize(text);
        text = Regex.Replace(text, @"\s+", " ").Trim();
        return text.Length > 200 ? text[..200] : text;
    }

    /// <summary>Türkçe karakterleri sadeleştirerek slug üretir.</summary>
    public static string Slugify(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "";
        var s = input.ToLowerInvariant()
            .Replace("ı", "i").Replace("ö", "o").Replace("ü", "u")
            .Replace("ç", "c").Replace("ş", "s").Replace("ğ", "g");
        s = Regex.Replace(s, @"[^a-z0-9]+", "-").Trim('-');
        return s;
    }

    // ---- Kart çıkarımı -------------------------------------------------

    /// <summary>
    /// Tüm markalarda kategori sayılmayan, kurumsal/yardımcı sayfalara ait slug'lar.
    /// Site CMS ne olursa olsun gözükebilirler — ExtractCategories her zaman eler.
    /// </summary>
    private static readonly HashSet<string> GlobalNonCategorySlugs = new(StringComparer.OrdinalIgnoreCase)
    {
        "bayilikler", "bayilikler-1", "bayilik", "bayi",
        "fiyat-listesi", "fiyat-listeleri", "fiyat", "fiyatlar",
        "iletisim", "iletisim-1", "contact",
        "hakkimizda", "hakkinda", "about", "kurumsal",
        "blog", "blog-1", "haberler", "news",
        "galeri", "gallery", "videolar", "video",
        "kariyer", "career", "ik", "insan-kaynaklari",
        "kvkk", "gizlilik", "gizlilik-politikasi", "aydinlatma-metni",
        "kataloglar", "katalog", "e-katalog", "ekatalog",
        "teknik-bilgiler", "agirlik-hesaplama", "hesaplama-araci",
        "sertifikalar", "kalite-politikamiz", "musteri-memnuniyet-anketi",
        "sss", "faq",
    };

    /// <summary>
    /// Bir listeleme sayfasından, <paramref name="isCategoryUrl"/> kalıbına uyan kategori
    /// bağlantılarını çıkarır.
    /// </summary>
    protected IReadOnlyList<ScrapedCategory> ExtractCategories(
        HtmlDocument doc, Func<string, bool> isCategoryUrl, ISet<string>? excludeSlugs = null)
    {
        var result = new Dictionary<string, ScrapedCategory>(StringComparer.OrdinalIgnoreCase);
        var anchors = doc.DocumentNode.SelectNodes("//a[@href]");
        if (anchors == null) return Array.Empty<ScrapedCategory>();

        foreach (var a in anchors)
        {
            var href = a.GetAttributeValue("href", "");
            var abs = Abs(href);
            var path = PathOf(abs);
            if (string.IsNullOrEmpty(path) || !isCategoryUrl(path)) continue;

            var slug = LastSegment(abs);
            if (string.IsNullOrEmpty(slug)) continue;
            if (GlobalNonCategorySlugs.Contains(slug)) continue;
            if (excludeSlugs != null && excludeSlugs.Contains(slug)) continue;

            var name = Clean(a.GetAttributeValue("title", "") is { Length: > 0 } t ? t : a.InnerText);
            if (string.IsNullOrEmpty(name)) name = slug.Replace('-', ' ');

            // slug ile tekille — aynı kategori "/x/" ve "/x" gibi farklı URL'lerle gelebilir.
            if (!result.ContainsKey(slug))
                result[slug] = new ScrapedCategory { ExternalId = slug, Name = name, Url = abs };
        }
        return result.Values.OrderBy(c => c.Name).ToList();
    }

    /// <summary>
    /// Bir kategori sayfasından, <paramref name="isProductUrl"/> kalıbına uyan ürün kartlarını
    /// çıkarır. Aynı ürüne giden görsel+başlık bağlantıları URL üzerinden birleştirilir.
    /// </summary>
    protected IReadOnlyList<ScrapedProduct> ExtractProducts(
        HtmlDocument doc, Func<string, bool> isProductUrl, string? pageUrl = null, bool requireImage = false)
        => ExtractProductsFromNode(doc.DocumentNode, isProductUrl, pageUrl, requireImage);

    /// <summary>
    /// ExtractProducts'ın belirli bir DOM düğümü altında çalışan sürümü.
    /// <paramref name="requireImage"/> true ise görseli olmayan öğeler elenir — bu
    /// yalnızca gevşek URL kalıplı markalarda (footer/SEO linki sızabilen) gerekir;
    /// kategori-kapsamlı sıkı kalıplı markalarda görselsiz gerçek ürünler korunur.
    /// </summary>
    protected IReadOnlyList<ScrapedProduct> ExtractProductsFromNode(
        HtmlNode root, Func<string, bool> isProductUrl, string? pageUrl = null, bool requireImage = false)
    {
        var resolveBase = string.IsNullOrEmpty(pageUrl) ? BaseUrl : pageUrl;
        var result = new Dictionary<string, ScrapedProduct>(StringComparer.OrdinalIgnoreCase);
        var strongNamed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var anchors = root.SelectNodes(".//a[@href]");
        if (anchors == null) return Array.Empty<ScrapedProduct>();

        // Dış host'lara giden bağlantılar (whatsapp, sosyal medya, tedarikçi) ürün değildir.
        string? siteHost = Uri.TryCreate(BaseUrl, UriKind.Absolute, out var bu) ? bu.Host : null;

        foreach (var a in anchors)
        {
            var href = a.GetAttributeValue("href", "");
            var abs = AbsFrom(resolveBase, href);
            var path = PathOf(abs);
            if (string.IsNullOrEmpty(path) || !isProductUrl(path)) continue;
            // Aynı siteye mi gidiyor? Değilse atla.
            if (siteHost != null && Uri.TryCreate(abs, UriKind.Absolute, out var au) &&
                !string.Equals(au.Host, siteHost, StringComparison.OrdinalIgnoreCase) &&
                au.Host.Replace("www.", "") != siteHost.Replace("www.", "")) continue;

            var slug = LastSegment(abs);
            if (string.IsNullOrEmpty(slug)) continue;

            var img = a.SelectSingleNode(".//img");
            if (img == null)
            {
                // Atalar arasında img'i ara — bazı temalarda (Erensan/Yılgenci) ürün
                // adı/görseli farklı anchor'larda durur; kart kökü 4-5 seviye yukarıda.
                var card = a.ParentNode;
                for (var depth = 0; depth < 6 && card != null && img == null; depth++)
                {
                    img = card.SelectSingleNode(".//img");
                    card = card.ParentNode;
                }
            }
            var imageUrl = PickImage(img);

            // Güçlü isim: çapanın title'ı/metni. Zayıf: img alt (çoğu sitede jenerik).
            var strongName = Clean(a.GetAttributeValue("title", ""));
            if (string.IsNullOrEmpty(strongName) || IsJunkLinkText(strongName))
                strongName = Clean(a.InnerText);
            if (IsJunkLinkText(strongName)) strongName = "";
            var weakName = img != null ? Clean(img.GetAttributeValue("alt", "")) : "";
            if (weakName.Equals("image-product", StringComparison.OrdinalIgnoreCase) ||
                weakName.Equals("image", StringComparison.OrdinalIgnoreCase) ||
                weakName.Equals("product", StringComparison.OrdinalIgnoreCase))
                weakName = "";
            var isStrong = !string.IsNullOrEmpty(strongName);
            var name = isStrong ? strongName : weakName;

            if (result.TryGetValue(abs, out var existing))
            {
                if (string.IsNullOrEmpty(existing.ImageUrl) && !string.IsNullOrEmpty(imageUrl))
                    existing.ImageUrl = imageUrl;
                // Güçlü isim, zayıf ismin yerini alır.
                if (!string.IsNullOrEmpty(name) &&
                    (string.IsNullOrEmpty(existing.Name) || (isStrong && !strongNamed.Contains(abs))))
                {
                    existing.Name = name;
                    if (isStrong) strongNamed.Add(abs);
                }
            }
            else if (!string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(imageUrl))
            {
                result[abs] = new ScrapedProduct
                {
                    ExternalId = slug,
                    Name = string.IsNullOrEmpty(name) ? slug.Replace('-', ' ') : name,
                    ImageUrl = imageUrl,
                    ProductUrl = abs
                };
                if (isStrong) strongNamed.Add(abs);
            }
        }
        // Gevşek kalıplı markalarda görseli olmayan öğeler ürün değildir
        // (footer/SEO/içerik linkleri elenir). Sıkı kalıplı markalarda korunur.
        return requireImage
            ? result.Values.Where(x => !string.IsNullOrEmpty(x.ImageUrl)).ToList()
            : result.Values.ToList();
    }

    // ---- Ürün detayı (galeri) ------------------------------------------

    /// <summary>
    /// Ürünün detay sayfasını açıp galeri görsellerini doldurur. Markalar
    /// "Koleksiyon Ürünleri" gibi ek bilgi için bu metodu override edebilir.
    /// </summary>
    public virtual async Task EnrichProductAsync(ScrapedProduct product, CancellationToken ct)
    {
        if (product.DetailLoaded) return;
        product.DetailLoaded = true;
        if (string.IsNullOrEmpty(product.ProductUrl)) { SeedListingImage(product); return; }

        var doc = await LoadAsync(product.ProductUrl, ct);
        if (doc == null) { SeedListingImage(product); return; }

        product.Images = ExtractGalleryImages(doc, product.ProductUrl, product.ExternalId, product.ImageUrl);
        if (product.Images.Count == 0) SeedListingImage(product);

        // Açıklama varsa çek — kullanıcı içe aktarmadan önce düzenleyebilir.
        product.Description ??= ExtractDescription(doc);
    }

    /// <summary>
    /// Detay sayfasından ürün açıklamasını çıkarır. Yaygın CMS/WC kalıplarını sırayla dener;
    /// hiçbiri eşleşmezse <c>&lt;meta name="description"&gt;</c>'a düşer. Sonuç düz metin,
    /// fazla beyaz alan sadeleştirilmiş, 4000 karakterle sınırlandırılmıştır.
    /// </summary>
    protected static string? ExtractDescription(HtmlDocument doc)
    {
        string[] xpaths =
        {
            "//div[contains(@class,'woocommerce-Tabs-panel--description')]",
            "//div[@id='tab-description']",
            "//div[contains(@class,'product-description')]",
            "//div[contains(@class,'product_description')]",
            "//div[contains(@class,'urun-aciklama')]",
            "//div[contains(@class,'urun-detay')]",
            "//div[@itemprop='description']",
            "//section[contains(@class,'description')]",
            "//div[contains(@class,'entry-content')]",
        };
        foreach (var xp in xpaths)
        {
            var node = doc.DocumentNode.SelectSingleNode(xp);
            if (node == null) continue;
            var text = CleanLong(node.InnerText);
            if (text.Length >= 40) return text;
        }
        var meta = doc.DocumentNode.SelectSingleNode("//meta[@name='description']");
        if (meta != null)
        {
            var v = CleanLong(meta.GetAttributeValue("content", ""));
            if (v.Length >= 30) return v;
        }
        return null;
    }

    /// <summary>Clean'in uzun-metin sürümü — 200 yerine 4000 ile sınırlı.</summary>
    private static string CleanLong(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        text = HtmlEntity.DeEntitize(text);
        text = Regex.Replace(text, @"\s+", " ").Trim();
        return text.Length > 4000 ? text[..4000] : text;
    }

    /// <summary>Detay çekilemezse listeleme görselini tek galeri öğesi yapar.</summary>
    protected static void SeedListingImage(ScrapedProduct product)
    {
        if (product.Images.Count == 0 && !string.IsNullOrEmpty(product.ImageUrl))
            product.Images.Add(new ScrapedImage { Url = product.ImageUrl!, Selected = true, IsMain = true });
    }

    // "Devamını oku", "İncele" gibi jenerik bağlantı metinleri ürün adı sayılmaz.
    private static readonly HashSet<string> JunkLinkTexts = new(StringComparer.OrdinalIgnoreCase)
    {
        "devamını oku", "devamini oku", "read more", "incele", "ürünü incele",
        "urunu incele", "ürünü görüntüle", "urunu goruntule", "detay", "detaylar",
        "detayları gör", "daha fazla",
        "more", "view more", "view", "satın al", "satin al", "sepete ekle",
        "teklif al", "teklif iste", "add to cart", "select options",
        "seçenekleri seç", "secenekleri sec", "hızlı bakış", "hizli bakis",
        "quick view", "incele »", "›", "»"
    };

    private static bool IsJunkLinkText(string? text)
        => !string.IsNullOrWhiteSpace(text) && JunkLinkTexts.Contains(text.Trim());

    // "ofis-koltugu-ureticisi-..." gibi SEO/landing sayfaları ürün değildir.
    private static readonly string[] SeoJunkMarkers =
    {
        "uretici", "fabrika", "imalat", "toptan", "fiyatlari", "fiyati",
        "kampanya", "indirim", "nedir", "nasil"
    };

    protected static bool IsSeoJunkSlug(string? seg)
        => !string.IsNullOrEmpty(seg) &&
           SeoJunkMarkers.Any(m => seg.Contains(m, StringComparison.OrdinalIgnoreCase));

    private static bool IsJunkImage(string url)
    {
        var u = url.ToLowerInvariant();
        var path = u.Split('?')[0];
        string[] junk =
        {
            "logo", "/icon", "sprite", "favicon", "placeholder", "loading",
            "blank.", "spacer", "avatar", "/flag", "/theme/", "whatsapp",
            "facebook", "instagram", "twitter", "youtube", "/email-", "pixel",
            "noimage", "no-image", "no_image", "nophoto", "dummy", "1x1", "transparent"
        };
        if (junk.Any(j => u.Contains(j))) return true;

        // Uzantı varsa gerçek bir görsel uzantısı olmalı (.svg, .ico vb. elenir).
        var slash = path.LastIndexOf('/');
        var dot = path.LastIndexOf('.');
        if (dot > slash && dot >= 0)
        {
            var ext = path[dot..];
            string[] imageExt = { ".jpg", ".jpeg", ".png", ".webp", ".gif", ".avif", ".bmp" };
            if (!imageExt.Contains(ext)) return true;
        }
        return false;
    }

    /// <summary>
    /// Detay sayfasından ürün galeri görsellerini çıkarır. Görsel adresi ürün
    /// slug'ını içeriyorsa öncelik verilir (diğer ürünlerin görsellerini eler).
    /// </summary>
    protected List<ScrapedImage> ExtractGalleryImages(HtmlDocument doc, string pageUrl, string slug, string? listingImage)
    {
        var found = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var imgs = doc.DocumentNode.SelectNodes("//img");
        if (imgs != null)
        {
            foreach (var img in imgs)
            {
                string? raw = null;
                foreach (var attr in new[] { "data-image-src", "data-src", "data-lazy-src", "data-original", "src" })
                {
                    var v = img.GetAttributeValue(attr, "")?.Trim();
                    if (!string.IsNullOrEmpty(v) && !v.StartsWith("data:", StringComparison.OrdinalIgnoreCase)) { raw = v; break; }
                }
                if (raw == null) continue;
                var url = AbsFrom(pageUrl, raw);
                if (string.IsNullOrEmpty(url) || !seen.Add(url) || IsJunkImage(url)) continue;
                found.Add(url);
            }
        }

        var slugVariants = new[] { slug, slug.Replace('-', '_'), slug.Replace('_', '-') }
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.ToLowerInvariant())
            .Distinct().ToArray();
        var matched = found.Where(u => slugVariants.Any(s => u.ToLowerInvariant().Contains(s))).ToList();

        var chosen = matched.Count > 0 ? matched : found;
        if (!string.IsNullOrEmpty(listingImage) &&
            !chosen.Any(u => u.Equals(listingImage, StringComparison.OrdinalIgnoreCase)))
            chosen.Insert(0, listingImage);
        if (chosen.Count > 20) chosen = chosen.Take(20).ToList();

        // İlk görsel varsayılan ana görsel.
        return chosen.Select((u, idx) => new ScrapedImage { Url = u, Selected = true, IsMain = idx == 0 }).ToList();
    }
}
