using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("site_settings")]
public class SiteSetting
{
    [Key]
    public int Id { get; set; }

    [MaxLength(100)]
    public string? Key { get; set; }

    [MaxLength(2000)]
    public string? Value { get; set; }
}
