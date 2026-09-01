using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("about")]
public class AboutContent
{
    [Key]
    public int Id { get; set; }

    public string? TitleTr { get; set; }
    public string? TitleEn { get; set; }
    public string? TitleDe { get; set; }
    public string? TitleFr { get; set; }
    public string? TitleEs { get; set; }
    public string? TitleIt { get; set; }
    public string? TitlePt { get; set; }
    public string? TitleAr { get; set; }

    // "BİZ KİMİZ?" / "WHO WE ARE?" gibi üst overline
    public string? SubtitleTr { get; set; }
    public string? SubtitleEn { get; set; }
    public string? SubtitleDe { get; set; }
    public string? SubtitleFr { get; set; }
    public string? SubtitleEs { get; set; }
    public string? SubtitleIt { get; set; }
    public string? SubtitlePt { get; set; }
    public string? SubtitleAr { get; set; }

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

    public int ProjectsCount { get; set; } = 500;
    public int ExperienceYears { get; set; } = 15;
    public int HappyCustomers { get; set; } = 1000;

    public List<AboutImage> Images { get; set; } = new();
}

[Table("about_images")]
public class AboutImage
{
    [Key]
    public int Id { get; set; }
    public int AboutContentId { get; set; }
    public string? ImageUrl { get; set; }
    public int SortOrder { get; set; }
}
