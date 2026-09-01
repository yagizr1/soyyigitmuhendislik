using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Services
{
    /// <summary>
    /// Admin'lere bildirim gönderir/listeler. Uygulamadan tetiklenir
    /// (sipariş alındı, stok düştü, yorum geldi vs).
    /// </summary>
    public interface INotificationDispatcher
    {
        Task NotifyAsync(string type, string title, string body, string link = null, string severity = "info");
        List<AdminNotification> GetUnread(int top = 20);
        int CountUnread();
        Task MarkReadAsync(int id);
        Task MarkAllReadAsync();
    }

    public class NotificationDispatcher : INotificationDispatcher
    {
        private readonly NatraDbContext _db;
        public NotificationDispatcher(NatraDbContext db) { _db = db; }

        public async Task NotifyAsync(string type, string title, string body, string link = null, string severity = "info")
        {
            var n = new AdminNotification
            {
                Type = type,
                Severity = severity,
                Title = title,
                Body = body,
                Link = link,
                IsRead = false,
                CreatedAt = DateTime.Now
            };
            _db.AdminNotification.Add(n);
            await _db.SaveChangesAsync();
        }

        public List<AdminNotification> GetUnread(int top = 20)
            => _db.AdminNotification.Where(n => !n.IsRead).OrderByDescending(n => n.CreatedAt).Take(top).ToList();

        public int CountUnread() => _db.AdminNotification.Count(n => !n.IsRead);

        public async Task MarkReadAsync(int id)
        {
            var n = _db.AdminNotification.Find(id);
            if (n != null && !n.IsRead) { n.IsRead = true; n.ReadAt = DateTime.Now; await _db.SaveChangesAsync(); }
        }

        public async Task MarkAllReadAsync()
        {
            var unread = _db.AdminNotification.Where(n => !n.IsRead).ToList();
            foreach (var n in unread) { n.IsRead = true; n.ReadAt = DateTime.Now; }
            await _db.SaveChangesAsync();
        }
    }
}
