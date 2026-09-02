using System.Collections.Generic;
using System.Threading.Tasks;
using GioNextB2C.Web.Services;
using GioNextB2C.Web.Services.Ai;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 7.D — Müşteri tarafı AI chatbot. SSS odaklı, context: site bilgileri.
    /// Karmaşık sorularda "canlı destek" tavsiye eder (Faz 8 hub).
    /// </summary>
    public class AiChatPublicController : Controller
    {
        private readonly IAiRouter _ai;
        private readonly RateLimiter _limiter;

        public AiChatPublicController(IAiRouter ai, RateLimiter limiter) { _ai = ai; _limiter = limiter; }

        [HttpPost]
        [Route("api/chat/public")]
        public async Task<IActionResult> Chat(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return Json(new { success = false });

            // Bu uç kasten kimlik doğrulamasız (misafir de sorabilsin) — bu yüzden hız sınırı şart:
            // aksi halde bir betik siteyi döngüye alıp AI kotasını tüketebilir.
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "anon";
            if (!_limiter.Allow("chat", ip, limit: 15, window: System.TimeSpan.FromMinutes(5)))
                return Json(new { success = false, answer = "Çok fazla istek gönderdiniz. Lütfen birkaç dakika sonra tekrar deneyin." });

            if (message.Length > 1000) message = message.Substring(0, 1000);

            var system =
                "Sen GioNextB2C e-ticaret sitesinin müşteri asistanısın. Türkçe ve kısa yanıtla. " +
                "Site bilgileri: Türkiye geneli kargo, kapıda ödeme + kredi kartı kabul, iade 14 gün içinde. " +
                "Müşteri sorusu sipariş durumu / hesap işlemleri / teknik şikayet ise 'Canlı destek bağlamak için sağ-altta canlı destek butonuna tıklayabilirsiniz' yanıtı ver. " +
                "Ürün önerisi sorulursa kategorileri kullanmaları için anasayfaya yönlendir.";

            var msgs = new List<AiChatMessage>
            {
                new() { Role = "system", Content = system },
                new() { Role = "user", Content = message }
            };
            var r = await _ai.ChatAsync(msgs, temperature: 0.5);
            return Json(new { success = r.Success, answer = r.Success ? r.Content : "Şu an yanıt veremiyorum. Lütfen canlı destek ile iletişime geçin." });
        }
    }
}
