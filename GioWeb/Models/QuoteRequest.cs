using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("quote_requests")]
public class QuoteRequest
{
    [Key]
    public int Id { get; set; }

    [MaxLength(100)]
    public string? Name { get; set; }

    [MaxLength(200)]
    public string? Email { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Company { get; set; }

    [MaxLength(50)]
    public string? RequestType { get; set; } // OzelUretim, IcMimari

    [Column(TypeName = "text")]
    public string? Details { get; set; }

    [MaxLength(50)]
    public string? Status { get; set; } // Beklemede, Onaylandı, Reddedildi, Arşiv

    public DateTime? RepliedAt { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
