using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("visitor_logs")]
public class VisitorLog
{
    public const string EventPageView = "pageview";
    public const string EventQuote = "quote";
    public const string EventWhatsApp = "whatsapp";
    public const string EventLiveSupport = "live_support";

    [Key]
    public int Id { get; set; }

    [MaxLength(50)]
    public string? IpAddress { get; set; }

    [MaxLength(100)]
    public string? Country { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(500)]
    public string? PageUrl { get; set; }

    [MaxLength(500)]
    public string? Referrer { get; set; }

    [MaxLength(500)]
    public string? UserAgent { get; set; }

    public int StayDurationSeconds { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [MaxLength(50)]
    public string? SessionId { get; set; }

    /// <summary>pageview | quote | whatsapp | live_support</summary>
    [MaxLength(40)]
    public string EventType { get; set; } = EventPageView;

    [MaxLength(40)]
    public string? DeviceOs { get; set; }

    [MaxLength(40)]
    public string? Browser { get; set; }

    public int? ProductId { get; set; }

    public int? CategoryId { get; set; }

    [MaxLength(200)]
    public string? EventLabel { get; set; }
}
