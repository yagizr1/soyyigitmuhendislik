using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("pages")]
public class Page
{
    [Key]
    public int Id { get; set; }

    [MaxLength(100)]
    public string? Slug { get; set; }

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

    [Column(TypeName = "longtext")]
    public string? ContentTr { get; set; }
    [Column(TypeName = "longtext")]
    public string? ContentEn { get; set; }
    [Column(TypeName = "longtext")]
    public string? ContentDe { get; set; }
    [Column(TypeName = "longtext")]
    public string? ContentFr { get; set; }
    [Column(TypeName = "longtext")]
    public string? ContentEs { get; set; }
    [Column(TypeName = "longtext")]
    public string? ContentIt { get; set; }
    [Column(TypeName = "longtext")]
    public string? ContentPt { get; set; }
    [Column(TypeName = "longtext")]
    public string? ContentAr { get; set; }

    public bool IsActive { get; set; } = true;
}
