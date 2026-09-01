using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("ai_chat_history")]
public class AiChatHistory
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [Column(TypeName = "text")]
    public string? UserMessage { get; set; }

    [Column(TypeName = "text")]
    public string? AiResponse { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
