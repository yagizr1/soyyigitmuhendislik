using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioWeb.Data;
using GioWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GioWeb.Services
{
    public class LiveSupportService
    {
        private readonly IDbContextFactory<GioWebDbContext> _dbFactory;
        
        // Key: SessionId, Value: List of active handlers (could be multiple tabs)
        public event Action<string, SupportMessage>? OnNewMessage;
        public event Action<string?>? OnRequestToggle;

        public LiveSupportService(IDbContextFactory<GioWebDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public async Task<List<SupportMessage>> GetChatHistoryAsync(string sessionId)
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            return await db.SupportMessages
                .Where(m => m.SessionId == sessionId)
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<string>> GetActiveSessionsAsync()
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            return await db.SupportMessages
                .Select(m => m.SessionId)
                .Distinct()
                .ToListAsync();
        }

        public async Task SendMessageAsync(string sessionId, string message, bool isFromAdmin, string senderName = "Misafir")
        {
            var msg = new SupportMessage
            {
                SessionId = sessionId,
                Message = message,
                IsFromAdmin = isFromAdmin,
                SenderName = senderName,
                CreatedAt = DateTime.Now
            };

            using var db = await _dbFactory.CreateDbContextAsync();
            db.SupportMessages.Add(msg);
            await db.SaveChangesAsync();

            OnNewMessage?.Invoke(sessionId, msg);
        }

        public async Task MarkAsReadAsync(string sessionId)
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            var unread = await db.SupportMessages
                .Where(m => m.SessionId == sessionId && !m.IsRead)
                .ToListAsync();
            
            foreach (var m in unread) m.IsRead = true;
            await db.SaveChangesAsync();
        }
        public void RequestToggle(string? initialMessage = null) => OnRequestToggle?.Invoke(initialMessage);
    }
}
