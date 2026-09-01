using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("categories")]
public class Category : GioAnaWeb.Core.Catalog.IChannelVisible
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

    public int? ParentId { get; set; }

    [ForeignKey("ParentId")]
    public Category? Parent { get; set; }

    public ICollection<Category> Children { get; set; } = new List<Category>();

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>Kurumsal sitede görünsün mü (mağaza tarafı ShowOnB2C kullanır).</summary>
    public bool ShowOnWeb { get; set; } = true;

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
