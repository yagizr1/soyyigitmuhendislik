using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("products")]
public class Product : GioAnaWeb.Core.Catalog.IChannelVisible
{
    [Key]
    public int Id { get; set; }

    public int? CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public Category? Category { get; set; }

    public int? CollectionId { get; set; }

    [ForeignKey("CollectionId")]
    public Collection? Collection { get; set; }

    [MaxLength(200)]
    public string? NameTr { get; set; }
    [MaxLength(200)]
    public string? NameEn { get; set; }
    [MaxLength(200)]
    public string? NameDe { get; set; }
    [MaxLength(200)]
    public string? NameFr { get; set; }
    [MaxLength(200)]
    public string? NameEs { get; set; }
    [MaxLength(200)]
    public string? NameIt { get; set; }
    [MaxLength(200)]
    public string? NamePt { get; set; }
    [MaxLength(200)]
    public string? NameAr { get; set; }

    [Column(TypeName = "text")]
    public string? DescTr { get; set; }
    [Column(TypeName = "text")]
    public string? DescEn { get; set; }
    [Column(TypeName = "text")]
    public string? DescDe { get; set; }
    [Column(TypeName = "text")]
    public string? DescFr { get; set; }
    [Column(TypeName = "text")]
    public string? DescEs { get; set; }
    [Column(TypeName = "text")]
    public string? DescIt { get; set; }
    [Column(TypeName = "text")]
    public string? DescPt { get; set; }
    [Column(TypeName = "text")]
    public string? DescAr { get; set; }

    [MaxLength(200)]
    public string? Slug { get; set; }

    public int? BrandId { get; set; }
    [ForeignKey("BrandId")]
    public Brand? Brand { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsMaster { get; set; } = true;
    public int SortOrder { get; set; }

    // Materyal Tipi Seçimleri
    public bool HasMetal { get; set; }
    public bool HasWood { get; set; }
    public bool HasUpholstery { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(500)]
    public string? ExternalUrl { get; set; }

    [MaxLength(100)]
    public string? DeliveryTime { get; set; }

    [MaxLength(100)]
    public string? ProductCode { get; set; }

    [MaxLength(100)]
    public string? Width { get; set; }
    [MaxLength(100)]
    public string? Depth { get; set; }
    [MaxLength(100)]
    public string? Height { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Kurumsal sitede görünsün mü. Veritabanı GioNextB2C (mağaza) ile paylaşıldığında
    /// devreye girer: mağaza tarafının `B2C` kolonu bu tablonun diğer kanalını yönetir.
    /// GioWeb'in kendi eklediği kayıtlar varsayılan olarak kendi sitesinde görünür.
    /// </summary>
    public bool ShowOnWeb { get; set; } = true;


    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    
    [InverseProperty("Product")]
    public ICollection<ProductAlternative> ProductAlternatives { get; set; } = new List<ProductAlternative>();

    public ICollection<ProductVariant> Variants { get; set; } = new List<ProductVariant>();
}
