using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Admin için sistem bildirimi. Type: "NewOrder", "LowStock", "PendingReview", "AiSuggestion", "SystemError".
    /// Severity: "info"|"warn"|"error"|"success".
    /// </summary>
    public class AdminNotification : IEntity
    {
        public int AdminNotificationId { get; set; }
        public int? TargetUserId { get; set; }
        public string Type { get; set; }
        public string Severity { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string Link { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
    }
}
