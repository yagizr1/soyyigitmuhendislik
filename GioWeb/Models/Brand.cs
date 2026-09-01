using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("brands")]
public class Brand
{
    [Key]
    public int Id { get; set; }

    [MaxLength(200)]
    public string? Name { get; set; }

    [MaxLength(200)]
    public string? Slug { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(500)]
    public string? WebsiteUrl { get; set; }

    public string? DescriptionTr { get; set; }
    public string? DescriptionEn { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsHidden { get; set; } = false;
    public int SortOrder { get; set; }

    /// <summary>0 = External website, 1 = Filter products by this brand on /urunler</summary>
    public int ClickAction { get; set; } = 0;
}
