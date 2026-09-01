using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("color_swatch_groups")]
public class ColorSwatchGroup
{
    [Key]
    public int Id { get; set; }

    [MaxLength(200)]
    public string? Name { get; set; }

    /// <summary>Metal, Ahsap, Doseme</summary>
    [MaxLength(50)]
    public string? MaterialType { get; set; }

    /// <summary>SuniDeri, DosemelikKumas, etc. (nullable for Metal/Ahsap)</summary>
    [MaxLength(100)]
    public string? SubType { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public ICollection<ColorSwatch> Swatches { get; set; } = new List<ColorSwatch>();
}
