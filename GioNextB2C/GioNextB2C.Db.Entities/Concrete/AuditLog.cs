using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Admin/sistem aktivite günlüğü. EF Core SaveChanges interceptor (Faz 4'te aktif edilir)
    /// her CUD işleminde kayıt atar.
    /// </summary>
    public class AuditLog : IEntity
    {
        public int AuditLogId { get; set; }
        public int? UserId { get; set; }
        public string UserName { get; set; }
        public string EntityType { get; set; }
        public string EntityId { get; set; }
        public string Action { get; set; }
        public string Changes { get; set; }
        public string IpAddress { get; set; }
        public string UserAgent { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
