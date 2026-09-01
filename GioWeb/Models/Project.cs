using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("projects")]
public class Project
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
    public string? ClientName { get; set; }

    [Obsolete("Use ProjectSector relation instead")]
    [MaxLength(100)]
    public string? Sector { get; set; }

    public int? ProjectSectorId { get; set; }
    [ForeignKey("ProjectSectorId")]
    public ProjectSector? ProjectSector { get; set; }

    [MaxLength(50)]
    public string? ServiceType { get; set; } // Mobilya, İçMimari, Karma

    [MaxLength(200)]
    public string? Slug { get; set; }

    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    public ICollection<ProjectImage> Images { get; set; } = new List<ProjectImage>();
}
