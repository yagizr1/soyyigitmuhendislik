using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("references")]
public class Reference
{
    [Key]
    public int Id { get; set; }
    public string? CompanyName { get; set; }
    public string? LogoUrl { get; set; }
    public string? WebUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
