using System.Net;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Kartepe Hırdavat B2B portalı (ASP.NET MVC, bayi.kartepehirdavat.com).
/// Oturum tabanlı giriş gerekir: ilk istek öncesi /Home/Giris'e POST atılır,
/// dönen ASP.NET_SessionId çerezi sonraki tüm istekler için kullanılır.
/// Kategori URL'leri /Home/AramaSonuc?KategoriAgacID={id}, ürün URL'leri /Home/UrunDetay?ID={id}
/// — query-param tabanlı olduğu için BrandScraperBase'in yol kalıplı yardımcıları yerine
/// burada kendi ayrıştırma mantığı yazıldı.
/// </summary>
public class KartepeScraper : BrandScraperBase
{
    private readonly HttpClient _http;
    private readonly SemaphoreSlim _loginGate = new(1, 1);
    private bool _loggedIn;

    private const string BaseRoot = "http://bayi.kartepehirdavat.com";
    private const string UserName = "0400270";
    private const string Password = "SOYYİĞİT";

    public KartepeScraper(IHttpClientFactory f) : base(f)
    {
        // Çerez-bilinçli kendi HttpClient'ımız — fabrika sunucusu paylaşılan,
        // buradaki oturumun başka scraper'lara sızmaması için ayrı.
        var handler = new HttpClientHandler
        {
            CookieContainer = new CookieContainer(),
            UseCookies = true,
            AllowAutoRedirect = true
        };
        _http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(30) };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 " +
            "(KHTML, like Gecko) Chrome/120.0 Safari/537.36");
        _http.DefaultRequestHeaders.AcceptLanguage.ParseAdd("tr-TR,tr;q=0.9");
    }

    public override string BrandKey => "kartepe";
    public override string DisplayName => "Kartepe Hırdavat";
    public override string WebsiteUrl => "http://bayi.kartepehirdavat.com/";
    // Hırdavat geniş bir kategori — Metal ve İnşaat (yapı malzemeleri) bayilerinde sık kullanılır.
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => BaseRoot + "/";

    private async Task EnsureLoggedInAsync(CancellationToken ct)
    {
        if (_loggedIn) return;
        await _loginGate.WaitAsync(ct);
        try
        {
            if (_loggedIn) return;
            // Önce GET / — sunucunun SessionId çerezini bize set etmesi için.
            try { await _http.GetAsync(BaseRoot + "/Home/Giris", ct); } catch { }

            var form = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string,string>("KullaniciAdi", UserName),
                new KeyValuePair<string,string>("Parola", Password),
            });
            using var resp = await _http.PostAsync(BaseRoot + "/Home/Giris", form, ct);
            // Başarılı girişte sunucu /'a yönlendiriyor; AutoRedirect ile direkt anasayfa HTML'i döner.
            // Giriş hatasında yine Giris sayfası gelir.
            var html = await resp.Content.ReadAsStringAsync(ct);
            if (html.Contains("KullaniciAdi", StringComparison.OrdinalIgnoreCase) &&
                html.Contains("Parola", StringComparison.OrdinalIgnoreCase) &&
                !html.Contains("AramaSonuc", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Kartepe Hırdavat girişi reddedildi (kullanıcı adı/şifre doğru mu?).");
            _loggedIn = true;
        }
        finally { _loginGate.Release(); }
    }

    private async Task<HtmlDocument?> GetAuthedAsync(string url, CancellationToken ct)
    {
        await EnsureLoggedInAsync(ct);
        try
        {
            await Task.Delay(Random.Shared.Next(600, 1200), ct);
            var html = await _http.GetStringAsync(url, ct);
            if (string.IsNullOrWhiteSpace(html)) return null;
            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            return doc;
        }
        catch (OperationCanceledException) { throw; }
        catch { return null; }
    }

    public override async Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        var doc = await GetAuthedAsync(BaseRoot + "/", ct);
        if (doc == null) return Array.Empty<ScrapedCategory>();

        var result = new Dictionary<string, ScrapedCategory>(StringComparer.OrdinalIgnoreCase);
        foreach (var a in doc.DocumentNode.SelectNodes("//a[@href]") ?? Enumerable.Empty<HtmlNode>())
        {
            var href = a.GetAttributeValue("href", "");
            var m = Regex.Match(href, @"/Home/AramaSonuc\?KategoriAgacID=(\d+)(?!\d)", RegexOptions.IgnoreCase);
            if (!m.Success) continue;
            var id = m.Groups[1].Value;
            if (id == "0") continue; // "Tüm Ürünler" gibi anahtarsız bağlantılar

            var name = Clean(a.InnerText);
            if (string.IsNullOrEmpty(name) ||
                name.Equals("Tümünü Gör", StringComparison.OrdinalIgnoreCase)) continue;

            if (!result.ContainsKey(id))
                result[id] = new ScrapedCategory
                {
                    ExternalId = id,
                    Name = name,
                    Url = BaseRoot + "/Home/AramaSonuc?KategoriAgacID=" + id
                };
        }
        return result.Values.OrderBy(c => c.Name).ToList();
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await GetAuthedAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();

        var result = new Dictionary<string, ScrapedProduct>(StringComparer.OrdinalIgnoreCase);
        foreach (var a in doc.DocumentNode.SelectNodes("//a[@href]") ?? Enumerable.Empty<HtmlNode>())
        {
            var href = a.GetAttributeValue("href", "");
            var m = Regex.Match(href, @"/Home/UrunDetay\?ID=(\d+)(?!\d)", RegexOptions.IgnoreCase);
            if (!m.Success) continue;
            var id = m.Groups[1].Value;

            // Görsel: çapanın altında veya kartın içinde
            var img = a.SelectSingleNode(".//img");
            if (img == null)
            {
                var card = a.ParentNode;
                for (var d = 0; d < 3 && card != null && img == null; d++)
                {
                    img = card.SelectSingleNode(".//img");
                    card = card.ParentNode;
                }
            }
            var imageUrl = PickImage(img);

            var name = Clean(a.GetAttributeValue("title", ""));
            if (string.IsNullOrEmpty(name)) name = Clean(a.InnerText);
            if (string.IsNullOrEmpty(name) && img != null) name = Clean(img.GetAttributeValue("alt", ""));
            if (string.IsNullOrEmpty(name)) name = "Ürün " + id;

            var url = BaseRoot + "/Home/UrunDetay?ID=" + id;
            if (result.TryGetValue(id, out var ex))
            {
                if (string.IsNullOrEmpty(ex.ImageUrl) && !string.IsNullOrEmpty(imageUrl)) ex.ImageUrl = imageUrl;
                if (!string.IsNullOrEmpty(name) && (string.IsNullOrEmpty(ex.Name) || ex.Name.StartsWith("Ürün "))) ex.Name = name;
            }
            else
            {
                result[id] = new ScrapedProduct
                {
                    ExternalId = id,
                    Name = name,
                    ImageUrl = imageUrl,
                    ProductUrl = url
                };
            }
        }
        return result.Values.ToList();
    }

    public override async Task EnrichProductAsync(ScrapedProduct product, CancellationToken ct)
    {
        if (product.DetailLoaded) return;
        product.DetailLoaded = true;
        if (string.IsNullOrEmpty(product.ProductUrl)) { SeedListingImage(product); return; }

        var doc = await GetAuthedAsync(product.ProductUrl, ct);
        if (doc == null) { SeedListingImage(product); return; }

        product.Images = ExtractGalleryImages(doc, product.ProductUrl, product.ExternalId, product.ImageUrl);
        if (product.Images.Count == 0) SeedListingImage(product);
    }

    /// <summary>
    /// Kartepe görselleri bayi portalında, login arkasında. Paylaşılan "scraper" client
    /// session cookie'si olmadığı için 302 → login sayfasına düşer. Burada kendi
    /// cookie'li _http'mizle indiriyoruz; Referer da bayi portalı olmalı.
    /// </summary>
    public override async Task<byte[]?> DownloadImageAsync(string url, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        if (!url.Contains("kartepehirdavat", StringComparison.OrdinalIgnoreCase)) return null;
        try
        {
            await EnsureLoggedInAsync(ct);
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Referrer = new Uri(BaseRoot + "/");
            using var resp = await _http.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode) return null;
            var contentType = resp.Content.Headers.ContentType?.MediaType ?? "";
            if (!contentType.StartsWith("image", StringComparison.OrdinalIgnoreCase)) return null;
            return await resp.Content.ReadAsByteArrayAsync(ct);
        }
        catch (OperationCanceledException) { throw; }
        catch { return null; }
    }
}
