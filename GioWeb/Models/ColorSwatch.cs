using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("color_swatches")]
public class ColorSwatch
{
    [Key]
    public int Id { get; set; }

    public int GroupId { get; set; }

    [ForeignKey("GroupId")]
    public ColorSwatchGroup? Group { get; set; }

    /// <summary>Renk Kodu (ör: Asos 01, RAL 9005)</summary>
    [MaxLength(100)]
    public string? Code { get; set; }

    /// <summary>Renk Açıklaması</summary>
    [MaxLength(300)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
}
