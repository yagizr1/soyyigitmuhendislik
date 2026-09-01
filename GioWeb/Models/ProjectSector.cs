using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("project_sectors")]
public class ProjectSector
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string NameTr { get; set; } = "";
    [MaxLength(100)]
    public string NameEn { get; set; } = "";
    [MaxLength(100)]
    public string NameDe { get; set; } = "";
    [MaxLength(100)]
    public string NameFr { get; set; } = "";
    [MaxLength(100)]
    public string NameEs { get; set; } = "";
    [MaxLength(100)]
    public string NameIt { get; set; } = "";
    [MaxLength(100)]
    public string NamePt { get; set; } = "";
    [MaxLength(100)]
    public string NameAr { get; set; } = "";

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    [MaxLength(200)]
    public string? Slug { get; set; }

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
