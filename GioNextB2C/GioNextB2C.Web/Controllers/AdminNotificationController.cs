using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Authorize;
using GioNextB2C.Web.Sevices;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Bildirim ayarları için admin endpoint'ler — Telegram test, email test, ayar kaydet.
    /// </summary>
    [AdminAuthorize]
    public class AdminNotificationController : Controller
    {
        private readonly ITelegramNotifier _telegram;
        private readonly IOrderNotificationService _orderNotify;

        public AdminNotificationController(ITelegramNotifier telegram, IOrderNotificationService orderNotify)
        {
            _telegram = telegram;
            _orderNotify = orderNotify;
        }

        [HttpPost]
        [Route("admin/notify/telegram-test")]
        public async Task<IActionResult> TelegramTest(string botToken, string chatId)
        {
            var r = await _telegram.TestAsync(botToken, chatId);
            return Json(new { success = r.ok, message = r.msg });
        }

        [HttpPost]
        [Route("admin/notify/email-test")]
        public async Task<IActionResult> EmailTest(string toEmail, string templateKey)
        {
            if (string.IsNullOrWhiteSpace(toEmail) || !toEmail.Contains("@"))
                return Json(new { success = false, message = "Geçerli e-posta gerekli" });
            var r = await _orderNotify.SendTestEmailAsync(toEmail, templateKey ?? "received");
            return Json(new { success = r.ok, message = r.msg });
        }
    }
}
