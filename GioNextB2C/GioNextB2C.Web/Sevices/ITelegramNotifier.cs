using System.Threading.Tasks;

namespace GioNextB2C.Web.Sevices
{
    public interface ITelegramNotifier
    {
        Task<(bool ok, string msg)> SendAsync(string text);
        Task<(bool ok, string msg)> TestAsync(string botToken, string chatId);
        Task<(bool ok, string msg)> NotifyEventAsync(string eventKey, string text);
    }
}
