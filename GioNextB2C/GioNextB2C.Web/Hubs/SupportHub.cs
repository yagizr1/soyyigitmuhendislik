using System;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Services;
using Microsoft.AspNetCore.SignalR;

namespace GioNextB2C.Web.Hubs
{
    /// <summary>
    /// Faz 8 — Canlı destek SignalR hub. İki tip client:
    /// - Müşteri (kendi ThreadId'si var, "thread:<id>" group'una katılır)
    /// - Operatör (admin) ("operators" group'una katılır, tüm aktif thread'leri görür)
    /// </summary>
    public class SupportHub : Hub
    {
        private readonly NatraDbContext _db;
        private readonly INotificationDispatcher _notify;

        public SupportHub(NatraDbContext db, INotificationDispatcher notify) { _db = db; _notify = notify; }

        public async Task JoinThread(string threadId)
        {
            if (string.IsNullOrWhiteSpace(threadId)) return;
            await Groups.AddToGroupAsync(Context.ConnectionId, $"thread:{threadId}");
        }

        public async Task JoinOperator()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "operators");
        }

        public async Task LeaveThread(string threadId)
        {
            if (string.IsNullOrWhiteSpace(threadId)) return;
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"thread:{threadId}");
        }

        /// <summary>Müşteri mesaj gönderir.</summary>
        public async Task CustomerSend(string threadId, string body, int? customerUserId)
        {
            if (string.IsNullOrWhiteSpace(threadId) || string.IsNullOrWhiteSpace(body)) return;

            var msg = new SupportMessage
            {
                ThreadId = threadId,
                CustomerUserId = customerUserId,
                Sender = "customer",
                Body = body,
                IsRead = false,
                CreatedAt = DateTime.Now
            };
            _db.SupportMessage.Add(msg);
            await _db.SaveChangesAsync();

            // Bu thread'e bağlı tüm istemcilere ve operatörlere broadcast
            await Clients.Group($"thread:{threadId}").SendAsync("MessageReceived", FormatMsg(msg));
            await Clients.Group("operators").SendAsync("ThreadActivity", new { threadId, msg = FormatMsg(msg) });

            // Eğer ilk müşteri mesajıysa admin'e bildirim
            var msgCount = _db.SupportMessage.Count(m => m.ThreadId == threadId);
            if (msgCount == 1)
            {
                try { await _notify.NotifyAsync("LiveSupport", "Yeni canlı destek talebi", $"Thread {threadId}: {Truncate(body, 100)}", "/manager/support", "warn"); } catch { }
            }
        }

        /// <summary>Operatör (admin) yanıtlar.</summary>
        public async Task OperatorSend(string threadId, string body, int operatorUserId)
        {
            if (string.IsNullOrWhiteSpace(threadId) || string.IsNullOrWhiteSpace(body)) return;

            var msg = new SupportMessage
            {
                ThreadId = threadId,
                OperatorUserId = operatorUserId,
                Sender = "operator",
                Body = body,
                IsRead = false,
                CreatedAt = DateTime.Now
            };
            _db.SupportMessage.Add(msg);
            await _db.SaveChangesAsync();

            await Clients.Group($"thread:{threadId}").SendAsync("MessageReceived", FormatMsg(msg));
            await Clients.Group("operators").SendAsync("ThreadActivity", new { threadId, msg = FormatMsg(msg) });
        }

        public async Task MarkRead(string threadId)
        {
            var unread = _db.SupportMessage.Where(m => m.ThreadId == threadId && !m.IsRead).ToList();
            foreach (var m in unread) m.IsRead = true;
            if (unread.Count > 0) await _db.SaveChangesAsync();
        }

        private static object FormatMsg(SupportMessage m) => new
        {
            id = m.SupportMessageId,
            threadId = m.ThreadId,
            sender = m.Sender,
            body = m.Body,
            createdAt = m.CreatedAt.ToString("HH:mm")
        };

        private static string Truncate(string s, int n) => s == null ? "" : (s.Length <= n ? s : s.Substring(0, n) + "...");
    }
}
