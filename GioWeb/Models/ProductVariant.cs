using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("product_variants")]
public class ProductVariant
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public Product? Product { get; set; }

    [MaxLength(100)]
    public string? VariantCode { get; set; }

    [MaxLength(100)]
    public string? Width { get; set; }

    [MaxLength(100)]
    public string? Depth { get; set; }

    [MaxLength(100)]
    public string? Height { get; set; }

    [MaxLength(500)]
    public string? VectorImageUrl { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SalePrice { get; set; }

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
