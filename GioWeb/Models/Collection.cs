using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("collections")]
public class Collection
{
    [Key]
    public int Id { get; set; }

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

    [MaxLength(200)]
    public string? Slug { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(1000)]
    public string? DescriptionTr { get; set; }
    [MaxLength(1000)]
    public string? DescriptionEn { get; set; }
    [MaxLength(1000)]
    public string? DescriptionDe { get; set; }
    [MaxLength(1000)]
    public string? DescriptionFr { get; set; }
    [MaxLength(1000)]
    public string? DescriptionEs { get; set; }
    [MaxLength(1000)]
    public string? DescriptionIt { get; set; }
    [MaxLength(1000)]
    public string? DescriptionPt { get; set; }
    [MaxLength(1000)]
    public string? DescriptionAr { get; set; }

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
