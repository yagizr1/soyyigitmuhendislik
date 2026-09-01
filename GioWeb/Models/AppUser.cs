using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("app_users")]
public class AppUser
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string? Username { get; set; }

    [Required, MaxLength(256)]
    public string? PasswordHash { get; set; }

    [MaxLength(100)]
    public string? FullName { get; set; }

    [MaxLength(20)]
    public string? Role { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
