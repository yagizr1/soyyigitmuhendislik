using System.Threading.Tasks;

namespace GioNextB2C.Web.Sevices
{
    /// <summary>
    /// Sipariş durumu değiştiğinde müşteriye otomatik e-posta + admin'e Telegram bildirim gönderir.
    /// Status: 0=Bekliyor, 1=Tamamlandı/Alındı, 2=Kargoda, 3=İptal/Teslim
    /// </summary>
    public interface IOrderNotificationService
    {
        Task NotifyNewOrderAsync(int orderHId);
        Task NotifyOrderStatusChangedAsync(int orderHId, int oldStatus, int newStatus);
        Task<(bool ok, string msg)> SendTestEmailAsync(string toEmail, string templateKey);
    }
}
