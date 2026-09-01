using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Sevices
{
    /// <summary>
    /// Telegram bot üzerinden admin'e operasyon bildirimleri gönderir.
    /// Settings.TelegramBotToken + Settings.TelegramChatId üzerinden çalışır.
    /// </summary>
    public class TelegramNotifier : ITelegramNotifier
    {
        private readonly IHttpClientFactory _httpFactory;
        public TelegramNotifier(IHttpClientFactory httpFactory) { _httpFactory = httpFactory; }

        public async Task<(bool ok, string msg)> SendAsync(string text)
        {
            using var db = new NatraDbContext();
            var s = db.Settings.FirstOrDefault();
            if (s == null) return (false, "Settings yok");
            if (string.IsNullOrWhiteSpace(s.TelegramBotToken) || string.IsNullOrWhiteSpace(s.TelegramChatId))
                return (false, "Telegram token/chatId yapılandırılmamış");
            return await CallAsync(s.TelegramBotToken, s.TelegramChatId, text);
        }

        public Task<(bool ok, string msg)> TestAsync(string botToken, string chatId)
            => CallAsync(botToken, chatId, "✅ <b>Bağlantı test mesajı</b>\nGioNextB2C admin → Telegram entegrasyonu çalışıyor.");

        public async Task<(bool ok, string msg)> NotifyEventAsync(string eventKey, string text)
        {
            using var db = new NatraDbContext();
            var s = db.Settings.FirstOrDefault();
            if (s == null) return (false, "Settings yok");
            bool enabled = eventKey switch
            {
                "new-order" => s.TelegramNotifyNewOrder,
                "new-customer" => s.TelegramNotifyNewCustomer,
                "payment" => s.TelegramNotifyPayment,
                "order-shipped" => s.TelegramNotifyOrderShipped,
                "order-delivered" => s.TelegramNotifyOrderDelivered,
                _ => false
            };
            if (!enabled) return (false, "Bu olay için bildirim kapalı");
            return await SendAsync(text);
        }

        private async Task<(bool ok, string msg)> CallAsync(string botToken, string chatId, string text)
        {
            if (string.IsNullOrWhiteSpace(botToken) || string.IsNullOrWhiteSpace(chatId))
                return (false, "Token veya chat ID boş");
            try
            {
                var http = _httpFactory.CreateClient();
                http.Timeout = TimeSpan.FromSeconds(8);
                var payload = JsonSerializer.Serialize(new
                {
                    chat_id = chatId,
                    text = text,
                    parse_mode = "HTML",
                    disable_web_page_preview = true
                });
                var content = new StringContent(payload, Encoding.UTF8, "application/json");
                var url = $"https://api.telegram.org/bot{botToken}/sendMessage";
                var resp = await http.PostAsync(url, content);
                if (resp.IsSuccessStatusCode) return (true, "OK");
                var body = await resp.Content.ReadAsStringAsync();
                return (false, $"HTTP {(int)resp.StatusCode}: {body}");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }
    }
}
