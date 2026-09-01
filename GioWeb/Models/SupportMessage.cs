using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models
{
    [Table("support_messages")]
    public class SupportMessage
    {
        [Key]
        public int Id { get; set; }
        
        [MaxLength(200)]
        public string? SessionId { get; set; }
        
        [MaxLength(200)]
        public string? SenderName { get; set; }
        
        public string? Message { get; set; }
        
        public bool IsFromAdmin { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        public bool IsRead { get; set; }
    }
}
