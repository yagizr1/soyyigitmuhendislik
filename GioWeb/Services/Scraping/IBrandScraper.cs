namespace GioWeb.Services.Scraping;

/// <summary>
/// Bir marka sitesinden kategori ve ürün çeken scraper sözleşmesi.
/// Her marka için ayrı bir uygulama vardır; <see cref="BrandScraperRegistry"/> ile çözümlenir.
/// </summary>
public interface IBrandScraper
{
    /// <summary>Marka anahtarı — Brand.Slug ile eşleşir (örn. "doxa", "dec-ofis").</summary>
    string BrandKey { get; }

    /// <summary>Kullanıcıya gösterilen marka adı.</summary>
    string DisplayName { get; }

    /// <summary>Markanın ana sitesi.</summary>
    string WebsiteUrl { get; }

    /// <summary>Markanın ait olduğu sektör(ler) — "office", "metal", "construction" vb.
    /// Bir marka birden fazla sektörde listelenebilir.</summary>
    string[] Sectors { get; }

    /// <summary>Markanın kategori listesini çeker.</summary>
    Task<IReadOnlyList<ScrapedCategory>> GetCategoriesAsync(CancellationToken ct);

    /// <summary>Verilen kategorideki ürünleri (görselleriyle) çeker.</summary>
    Task<IReadOnlyList<ScrapedProduct>> GetProductsAsync(ScrapedCategory category, CancellationToken ct);

    /// <summary>
    /// Ürünün detay sayfasını açıp galeri görsellerini ve "Koleksiyon Ürünleri"ni
    /// (varsa) doldurur. <see cref="ScrapedProduct.DetailLoaded"/> true olur.
    /// </summary>
    Task EnrichProductAsync(ScrapedProduct product, CancellationToken ct);

    /// <summary>
    /// Görseli scraper'ın kendi HttpClient'ı (varsa: cookie, login, referer) ile indirir.
    /// Login arkasındaki B2B portallarında (Kartepe gibi) gerekli. <c>null</c> dönerse
    /// <see cref="ProductImportService"/> paylaşılan "scraper" HttpClient'ına düşer.
    /// </summary>
    Task<byte[]?> DownloadImageAsync(string url, CancellationToken ct) => Task.FromResult<byte[]?>(null);
}
