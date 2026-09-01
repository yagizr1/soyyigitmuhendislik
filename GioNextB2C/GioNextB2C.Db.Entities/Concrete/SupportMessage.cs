using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Faz 8 — Canlı destek (LiveSupport) mesajı.
    /// Sender: "customer" | "operator" | "system" | "ai".
    /// </summary>
    public class SupportMessage : IEntity
    {
        public int SupportMessageId { get; set; }
        public string ThreadId { get; set; }
        public int? CustomerUserId { get; set; }
        public int? OperatorUserId { get; set; }
        public string Sender { get; set; }
        public string Body { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string MetaJson { get; set; }
    }
}
