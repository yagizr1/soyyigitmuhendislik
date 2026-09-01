using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Admin AI Asistan sohbet geçmişi. Role: "user", "assistant", "system", "tool".
    /// </summary>
    public class AiChatHistory : IEntity
    {
        public int AiChatHistoryId { get; set; }
        public int? UserId { get; set; }
        public string SessionId { get; set; }
        public string Role { get; set; }
        public string Content { get; set; }
        public int? Tokens { get; set; }
        public string Model { get; set; }
        public string Provider { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
