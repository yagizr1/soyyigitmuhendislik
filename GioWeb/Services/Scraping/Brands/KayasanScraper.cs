using System.Text.RegularExpressions;

namespace GioWeb.Services.Scraping.Brands;

/// <summary>
/// Kayasan Metal — kayasanmetal.com.tr (WooCommerce ama tek "urunler" kategorisi altında
/// tüm ürünler düz listeleniyor; alt kategori yok). Listeleme: /urunler/ · Ürünler: /urun/{slug}.
/// </summary>
public class KayasanScraper : BrandScraperBase
{
    public KayasanScraper(IHttpClientFactory f) : base(f) { }

    public override string BrandKey => "kayasan";
    public override string DisplayName => "Kayasan Metal";
    public override string WebsiteUrl => "https://kayasanmetal.com.tr/";
    public override string[] Sectors => new[] { "metal", "construction" };
    protected override string BaseUrl => "https://kayasanmetal.com.tr/";

    public override Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct)
    {
        // Site alt kategori taşımıyor; tek bir sanal kategori sunuyoruz ki kullanıcı
        // standart "kategori → eşle → ürünler" akışını izleyebilsin.
        IReadOnlyList<ScrapedCategory> single = new[]
        {
            new ScrapedCategory
            {
                ExternalId = "urunler",
                Name = "Tüm Ürünler",
                Url = "https://kayasanmetal.com.tr/urunler/"
            }
        };
        return Task.FromResult(single);
    }

    public override async Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct)
    {
        var doc = await LoadAsync(category.Url, ct);
        if (doc == null) return Array.Empty<ScrapedProduct>();
        return ExtractProducts(doc, p =>
            Regex.IsMatch(p, @"^/urun/[^/]+/?$", RegexOptions.IgnoreCase),
            pageUrl: category.Url);
    }
}
