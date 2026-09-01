using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("product_alternatives")]
public class ProductAlternative
{
    [Key]
    public int Id { get; set; }

    public int ProductId { get; set; }
    [ForeignKey("ProductId")]
    public Product? Product { get; set; }

    public int AlternativeProductId { get; set; }
    [ForeignKey("AlternativeProductId")]
    public Product? AlternativeProduct { get; set; }
}
