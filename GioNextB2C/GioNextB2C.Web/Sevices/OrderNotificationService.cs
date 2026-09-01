using System;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Helpers;

namespace GioNextB2C.Web.Sevices
{
    public class OrderNotificationService : IOrderNotificationService
    {
        private readonly ITelegramNotifier _telegram;
        private readonly IMailLogService _mailLog;

        public OrderNotificationService(ITelegramNotifier telegram, IMailLogService mailLog)
        {
            _telegram = telegram;
            _mailLog = mailLog;
        }

        public async Task NotifyNewOrderAsync(int orderHId)
        {
            try
            {
                using var db = new NatraDbContext();
                var orderH = db.OrderH.FirstOrDefault(o => o.Id == orderHId);
                if (orderH == null) return;
                var settings = db.Settings.FirstOrDefault();
                var orderLine = db.Order.FirstOrDefault(o => o.OrderHId == orderHId);
                var userId = orderLine?.UserID ?? 0;
                var user = userId > 0 ? db.User.FirstOrDefault(u => u.ID == userId) : null;

                // Admin'e Telegram
                if (settings?.TelegramNotifyNewOrder == true)
                {
                    var msg = $"🛒 <b>Yeni Sipariş!</b>\n" +
                              $"Sipariş No: <code>{orderH.OrderNumber}</code>\n" +
                              $"Tutar: <b>₺{orderH.Total:N2}</b>\n" +
                              $"Müşteri: {user?.UserName ?? $"#{userId}"}\n" +
                              $"Tarih: {orderH.RecDate:dd.MM.yyyy HH:mm}";
                    await _telegram.NotifyEventAsync("new-order", msg);
                }

                // Müşteriye e-posta — "Siparişiniz alındı"
                if (settings?.EmailNotifyOrderReceived == true && !string.IsNullOrEmpty(user?.UserEmail))
                {
                    var body = RenderTemplate(
                        settings.EmailTemplateOrderReceived ?? DefaultTemplate("received"),
                        orderH, user, settings);
                    SafeSend(user.UserEmail, $"Siparişiniz Alındı — #{orderH.OrderNumber}", body);
                }
            }
            catch { }
        }

        public async Task NotifyOrderStatusChangedAsync(int orderHId, int oldStatus, int newStatus)
        {
            if (oldStatus == newStatus) return;
            try
            {
                using var db = new NatraDbContext();
                var orderH = db.OrderH.FirstOrDefault(o => o.Id == orderHId);
                if (orderH == null) return;
                var settings = db.Settings.FirstOrDefault();
                var orderLine = db.Order.FirstOrDefault(o => o.OrderHId == orderHId);
                var userId = orderLine?.UserID ?? 0;
                var user = userId > 0 ? db.User.FirstOrDefault(u => u.ID == userId) : null;

                // Status mapping (proje konvansiyonu):
                // 1 = Tamamlandı / Hazırlanıyor
                // 2 = Kargoda
                // 3 = Teslim Edildi / İptal
                var statusKey = newStatus switch
                {
                    1 => "prepared",
                    2 => "shipped",
                    3 => "delivered",
                    _ => null
                };
                if (statusKey == null) return;

                // Admin'e Telegram
                if (statusKey == "shipped" && settings?.TelegramNotifyOrderShipped == true)
                {
                    var msg = $"🚚 <b>Sipariş Kargoya Verildi</b>\n" +
                              $"Sipariş No: <code>{orderH.OrderNumber}</code>\n" +
                              $"Müşteri: {user?.UserName ?? "—"}\n" +
                              $"Tutar: ₺{orderH.Total:N2}";
                    await _telegram.NotifyEventAsync("order-shipped", msg);
                }
                else if (statusKey == "delivered" && settings?.TelegramNotifyOrderDelivered == true)
                {
                    var msg = $"✅ <b>Sipariş Teslim Edildi</b>\n" +
                              $"Sipariş No: <code>{orderH.OrderNumber}</code>\n" +
                              $"Müşteri: {user?.UserName ?? "—"}";
                    await _telegram.NotifyEventAsync("order-delivered", msg);
                }

                // Müşteriye e-posta
                bool emailEnabled = statusKey switch
                {
                    "prepared" => settings?.EmailNotifyOrderPrepared == true,
                    "shipped" => settings?.EmailNotifyOrderShipped == true,
                    "delivered" => settings?.EmailNotifyOrderDelivered == true,
                    _ => false
                };
                if (emailEnabled && !string.IsNullOrEmpty(user?.UserEmail))
                {
                    var template = statusKey switch
                    {
                        "prepared" => settings.EmailTemplateOrderPrepared,
                        "shipped" => settings.EmailTemplateOrderShipped,
                        "delivered" => settings.EmailTemplateOrderDelivered,
                        _ => null
                    } ?? DefaultTemplate(statusKey);

                    var subject = statusKey switch
                    {
                        "prepared" => $"Siparişiniz Hazırlandı — #{orderH.OrderNumber}",
                        "shipped" => $"Siparişiniz Kargoya Verildi — #{orderH.OrderNumber}",
                        "delivered" => $"Siparişiniz Teslim Edildi — #{orderH.OrderNumber}",
                        _ => $"Sipariş Güncelleme — #{orderH.OrderNumber}"
                    };
                    var body = RenderTemplate(template, orderH, user, settings);
                    SafeSend(user.UserEmail, subject, body);
                }
            }
            catch { }
        }

        public async Task<(bool ok, string msg)> SendTestEmailAsync(string toEmail, string templateKey)
        {
            try
            {
                using var db = new NatraDbContext();
                var settings = db.Settings.FirstOrDefault();
                var template = templateKey switch
                {
                    "received" => settings?.EmailTemplateOrderReceived,
                    "prepared" => settings?.EmailTemplateOrderPrepared,
                    "shipped" => settings?.EmailTemplateOrderShipped,
                    "delivered" => settings?.EmailTemplateOrderDelivered,
                    _ => null
                } ?? DefaultTemplate(templateKey);

                var fakeOrder = new OrderH { OrderNumber = "TEST-" + DateTime.Now.Ticks.ToString().Substring(10), Total = 999.99m, RecDate = DateTime.Now };
                var fakeUser = new User { UserName = "Test Müşteri", UserEmail = toEmail };
                var body = RenderTemplate(template, fakeOrder, fakeUser, settings);
                MailHelper.SendMail(_mailLog, "Test Bildirim", body, new System.Collections.Generic.List<string> { toEmail });
                await Task.CompletedTask;
                return (true, $"Test e-postası {toEmail} adresine gönderildi");
            }
            catch (Exception ex) { return (false, ex.Message); }
        }

        private void SafeSend(string email, string subject, string body)
        {
            try { MailHelper.SendMail(_mailLog, subject, body, new System.Collections.Generic.List<string> { email }); } catch { }
        }

        private static string DefaultTemplate(string key) => key switch
        {
            "received" => "<h2>Siparişiniz Alındı 🛒</h2><p>Merhaba <b>{{Name}}</b>,</p><p><b>#{{OrderNo}}</b> numaralı siparişiniz başarıyla alındı. En kısa sürede hazırlanacaktır.</p><p>Toplam: <b>₺{{Total}}</b></p><p>{{Company}} ekibi</p>",
            "prepared" => "<h2>Siparişiniz Hazırlandı 📦</h2><p>Merhaba <b>{{Name}}</b>,</p><p><b>#{{OrderNo}}</b> numaralı siparişiniz hazırlandı ve yakında kargoya verilecek.</p><p>{{Company}} ekibi</p>",
            "shipped" => "<h2>Siparişiniz Kargoya Verildi 🚚</h2><p>Merhaba <b>{{Name}}</b>,</p><p><b>#{{OrderNo}}</b> numaralı siparişiniz kargoya verilmiştir. Takip için kargo firmanızdan bilgi alabilirsiniz.</p><p>{{Company}} ekibi</p>",
            "delivered" => "<h2>Siparişiniz Teslim Edildi ✅</h2><p>Merhaba <b>{{Name}}</b>,</p><p><b>#{{OrderNo}}</b> numaralı siparişiniz teslim edilmiştir. Ürünlerimizden memnun kalmanızı dileriz!</p><p>{{Company}} ekibi</p>",
            _ => "<p>Sipariş bilgilendirme</p>"
        };

        private static string RenderTemplate(string template, OrderH order, User user, Settings settings)
        {
            if (string.IsNullOrEmpty(template)) return "";
            return template
                .Replace("{{Name}}", user?.UserName ?? "Müşteri")
                .Replace("{{Email}}", user?.UserEmail ?? "")
                .Replace("{{OrderNo}}", order?.OrderNumber ?? "")
                .Replace("{{Total}}", (order?.Total ?? 0).ToString("N2"))
                .Replace("{{Date}}", (order?.RecDate ?? DateTime.Now).ToString("dd.MM.yyyy HH:mm"))
                .Replace("{{Company}}", settings?.CompanyName ?? "GioNextB2C")
                .Replace("{{Phone}}", settings?.Phone ?? "")
                .Replace("{{Address}}", settings?.Address ?? "");
        }
    }
}
