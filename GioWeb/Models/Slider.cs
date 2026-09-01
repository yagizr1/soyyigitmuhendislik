using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("sliders")]
public class Slider
{
    [Key]
    public int Id { get; set; }

    [MaxLength(200)]
    public string? TitleTr { get; set; }
    [MaxLength(200)]
    public string? TitleEn { get; set; }
    [MaxLength(200)]
    public string? TitleDe { get; set; }
    [MaxLength(200)]
    public string? TitleFr { get; set; }
    [MaxLength(200)]
    public string? TitleEs { get; set; }
    [MaxLength(200)]
    public string? TitleIt { get; set; }
    [MaxLength(200)]
    public string? TitlePt { get; set; }
    [MaxLength(200)]
    public string? TitleAr { get; set; }

    [MaxLength(500)]
    public string? SubtitleTr { get; set; }
    [MaxLength(500)]
    public string? SubtitleEn { get; set; }
    [MaxLength(500)]
    public string? SubtitleDe { get; set; }
    [MaxLength(500)]
    public string? SubtitleFr { get; set; }
    [MaxLength(500)]
    public string? SubtitleEs { get; set; }
    [MaxLength(500)]
    public string? SubtitleIt { get; set; }
    [MaxLength(500)]
    public string? SubtitlePt { get; set; }
    [MaxLength(500)]
    public string? SubtitleAr { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(500)]
    public string? Link { get; set; }

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
