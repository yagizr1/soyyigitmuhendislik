namespace GioWeb.Services.Scraping;

/// <summary>Marka sitesinden çekilen bir kategori.</summary>
public class ScrapedCategory
{
    /// <summary>Marka bazında benzersiz anahtar (genelde URL slug'ı).</summary>
    public string ExternalId { get; set; } = "";
    public string Name { get; set; } = "";
    public string Url { get; set; } = "";
    /// <summary>Yaklaşık ürün sayısı. Ürünler yüklenene kadar 0 olabilir.</summary>
    public int ProductCount { get; set; }

    /// <summary>Bu dış kategorinin eşlendiği iç kategori (UI binding).</summary>
    public int? MappedCategoryId { get; set; }
}

/// <summary>Çekilen bir ürün görseli (galeri) — seçilebilir.</summary>
public class ScrapedImage
{
    public string Url { get; set; } = "";
    public bool Selected { get; set; } = true;
    /// <summary>Bu görsel ürünün ana görseli mi?</summary>
    public bool IsMain { get; set; }
}

/// <summary>Marka sitesinden çekilen bir ürün.</summary>
public class ScrapedProduct
{
    /// <summary>Marka bazında benzersiz anahtar (ürün detay URL slug'ı).</summary>
    public string ExternalId { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Code { get; set; }
    public string? ImageUrl { get; set; }
    public string ProductUrl { get; set; } = "";

    /// <summary>Detay sayfasından çekilen ürün açıklaması (düz metin). Kullanıcı
    /// içe aktarmadan önce düzenleyebilir; boş bırakılabilir.</summary>
    public string? Description { get; set; }

    /// <summary>İçe aktarma grid'inde seçim durumu (UI binding).</summary>
    public bool Selected { get; set; }

    /// <summary>Detay sayfasından çekilen galeri görselleri (seçilebilir).</summary>
    public List<ScrapedImage> Images { get; set; } = new();

    /// <summary>Detay sayfasındaki "Koleksiyon Ürünleri" — bu ürünün alt ürünleri.</summary>
    public List<ScrapedProduct> CollectionItems { get; set; } = new();

    /// <summary>Detay sayfası (galeri + koleksiyon) çekildi mi?</summary>
    public bool DetailLoaded { get; set; }
}

/// <summary>İçe aktarma sırasında canlı ilerleme bilgisi.</summary>
public class ImportProgress
{
    public int Total { get; set; }
    public int Done { get; set; }
    public int Created { get; set; }
    public int Skipped { get; set; }
    public int Failed { get; set; }
    public string? CurrentItem { get; set; }
}

/// <summary>İçe aktarma sonucu özeti.</summary>
public class ImportResult
{
    public int Created { get; set; }
    public int Skipped { get; set; }
    public int Failed { get; set; }
    public List<string> Errors { get; } = new();
}
