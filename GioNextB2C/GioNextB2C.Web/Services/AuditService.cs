using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace GioNextB2C.Web.Services
{
    /// <summary>
    /// EF Core ISaveChangesInterceptor — her CUD operasyonunda AuditLog kaydı atar.
    /// AuditLog ve AdminNotification entity'lerinin kendisi izlenmez (sonsuz döngü riski).
    /// </summary>
    public class AuditSaveInterceptor : SaveChangesInterceptor
    {
        private static readonly HashSet<string> _excluded = new()
        {
            nameof(AuditLog), nameof(AdminNotification), nameof(MigrationHistory),
            nameof(AiChatHistory), nameof(RecommendationLog)
        };

        private readonly IHttpContextAccessor _http;

        public AuditSaveInterceptor(IHttpContextAccessor http)
        {
            _http = http;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            CaptureAudits(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            CaptureAudits(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void CaptureAudits(DbContext ctx)
        {
            if (ctx == null) return;
            var ip = _http?.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "";
            var ua = _http?.HttpContext?.Request?.Headers["User-Agent"].ToString() ?? "";
            var userIdStr = _http?.HttpContext?.Session?.GetString("userid");
            var userName = _http?.HttpContext?.Session?.GetString("username") ?? "";
            int? userId = int.TryParse(userIdStr, out var u) ? u : (int?)null;

            var entries = ctx.ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified || e.State == EntityState.Deleted)
                .ToList();

            var auditDbSet = ctx.Set<AuditLog>();
            foreach (var entry in entries)
            {
                var entityType = entry.Entity.GetType().Name;
                if (_excluded.Contains(entityType)) continue;

                string changes = null;
                try
                {
                    if (entry.State == EntityState.Modified)
                    {
                        var changed = entry.Properties
                            .Where(p => p.IsModified)
                            .ToDictionary(p => p.Metadata.Name, p => new { Old = p.OriginalValue?.ToString(), New = p.CurrentValue?.ToString() });
                        changes = JsonSerializer.Serialize(changed);
                    }
                    else if (entry.State == EntityState.Added)
                    {
                        var snap = entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.CurrentValue?.ToString());
                        changes = JsonSerializer.Serialize(snap);
                    }
                    else if (entry.State == EntityState.Deleted)
                    {
                        var snap = entry.Properties.ToDictionary(p => p.Metadata.Name, p => p.OriginalValue?.ToString());
                        changes = JsonSerializer.Serialize(snap);
                    }
                }
                catch { }

                string entityId = "";
                try
                {
                    var pk = entry.Metadata.FindPrimaryKey();
                    if (pk != null)
                    {
                        var values = pk.Properties.Select(p => entry.Property(p.Name).CurrentValue?.ToString() ?? "");
                        entityId = string.Join(",", values);
                    }
                }
                catch { }

                auditDbSet.Add(new AuditLog
                {
                    UserId = userId,
                    UserName = userName?.Length > 80 ? userName.Substring(0, 80) : userName,
                    EntityType = entityType,
                    EntityId = entityId?.Length > 80 ? entityId.Substring(0, 80) : entityId,
                    Action = entry.State.ToString(),
                    Changes = changes,
                    IpAddress = ip?.Length > 60 ? ip.Substring(0, 60) : ip,
                    UserAgent = ua?.Length > 512 ? ua.Substring(0, 512) : ua,
                    CreatedAt = DateTime.Now
                });
            }
        }
    }
}
