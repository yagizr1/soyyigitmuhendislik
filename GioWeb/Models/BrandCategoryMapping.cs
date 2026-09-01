using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

/// <summary>
/// Bir marka sitesindeki dış kategorinin, bizim iç kategorimize eşlenmesini kalıcı tutar.
/// Böylece kullanıcı her içe aktarımda kategorileri yeniden eşlemek zorunda kalmaz.
/// </summary>
[Table("brand_category_mappings")]
public class BrandCategoryMapping
{
    [Key]
    public int Id { get; set; }

    public int BrandId { get; set; }

    [ForeignKey("BrandId")]
    public Brand? Brand { get; set; }

    /// <summary>Marka sitesindeki kategori slug'ı — marka bazında benzersiz anahtar.</summary>
    [MaxLength(300)]
    public string? ExternalCategoryId { get; set; }

    [MaxLength(300)]
    public string? ExternalCategoryName { get; set; }

    [MaxLength(500)]
    public string? ExternalCategoryUrl { get; set; }

    /// <summary>Bu dış kategorinin eşlendiği iç kategori. Henüz eşlenmediyse null.</summary>
    public int? CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public Category? Category { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
