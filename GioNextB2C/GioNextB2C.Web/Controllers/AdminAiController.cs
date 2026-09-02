using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Web.Services.Ai;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 7 — Admin AI endpoint'leri. Tüm endpoint'ler "role=1" gerektirir.
    /// </summary>
    public class AdminAiController : Controller
    {
        private readonly IAiAssistantService _assistant;
        private readonly IAiContentService _content;
        private readonly ISemanticSearchService _semantic;
        private readonly IAiRouter _router;

        public AdminAiController(IAiAssistantService a, IAiContentService c, ISemanticSearchService s, IAiRouter r)
        { _assistant = a; _content = c; _semantic = s; _router = r; }

        private bool IsAdmin() => HttpContext.Session.GetString("role") == "1";
        private int? CurrentUserId()
        {
            var v = HttpContext.Session.GetString("userid");
            return int.TryParse(v, out var id) ? id : (int?)null;
        }

        [Route("admin/ai/status")]
        public IActionResult Status()
        {
            if (!IsAdmin()) return Unauthorized();
            var st = _router.Status();
            return Json(new
            {
                chatReady = _router.IsChatReady(),
                embedReady = _router.IsEmbedReady(),
                defaultProvider = st.DefaultProvider,
                // Yalnızca hangi sağlayıcının hazır olduğu ve zincirdeki yeri —
                // API anahtarları hiçbir zaman bu yanıta girmez.
                providers = st.Providers.Select(p => new
                {
                    key = p.Key,
                    name = p.Name,
                    configured = p.Configured,
                    embedding = p.SupportsEmbedding,
                    order = p.Order
                }),
                quota = new
                {
                    tokensUsed = st.TokensUsed,
                    tokenLimit = st.TokenLimit,
                    imagesUsed = st.ImagesUsed,
                    imageLimit = st.ImageLimit
                }
            });
        }

        [Route("admin/ai")]
        public IActionResult Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        [Route("admin/ai/ask")]
        public async Task<IActionResult> Ask(string question, string sessionId)
        {
            if (!IsAdmin()) return Unauthorized();
            if (string.IsNullOrWhiteSpace(question)) return Json(new { success = false, message = "Soru boş olamaz." });
            var reply = await _assistant.AskAsync(question, CurrentUserId(), sessionId);
            return Json(new { success = reply.Success, answer = reply.Answer, toolsUsed = reply.ToolsUsed, error = reply.Error });
        }

        [HttpPost]
        [Route("admin/ai/describe-product")]
        public async Task<IActionResult> DescribeProduct(int productId, string keywords)
        {
            if (!IsAdmin()) return Unauthorized();
            var suggestions = await _content.GenerateProductDescriptionsAsync(productId, keywords ?? "", CurrentUserId());
            return Json(new { success = true, suggestions });
        }

        [HttpPost]
        [Route("admin/ai/translate")]
        public async Task<IActionResult> Translate(string text, string sourceLang, string entityType, int entityId, string field)
        {
            if (!IsAdmin()) return Unauthorized();
            var translations = await _content.TranslateTextAsync(text, sourceLang ?? "tr", entityType ?? "Generic", entityId, field ?? "text", CurrentUserId());
            return Json(new { success = true, translations });
        }

        [HttpPost]
        [Route("admin/ai/translate-bulk")]
        public async Task<IActionResult> TranslateBulk([FromForm] string fieldsJson, string sourceLang = "tr", string entityType = "Generic", int entityId = 0)
        {
            if (!IsAdmin()) return Unauthorized();
            if (string.IsNullOrWhiteSpace(fieldsJson)) return Json(new { success = false, error = "fieldsJson boş" });
            Dictionary<string, string> fields;
            try { fields = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(fieldsJson) ?? new(); }
            catch (Exception ex) { return Json(new { success = false, error = "fieldsJson parse hatası: " + ex.Message }); }
            var translations = await _content.TranslateBulkAsync(fields, sourceLang ?? "tr", entityType ?? "Generic", entityId, CurrentUserId());
            return Json(new { success = true, translations });
        }

        [HttpPost]
        [Route("admin/ai/summarize-reviews")]
        public async Task<IActionResult> SummarizeReviews(int productId)
        {
            if (!IsAdmin()) return Unauthorized();
            var summary = await _content.SummarizeReviewsAsync(productId);
            return Json(new { success = true, summary });
        }

        /// <summary>
        /// Rich editor içeriğini AI ile dönüştürür (özetle / genişlet / iyileştir / SEO).
        /// POST /admin/ai/rewrite  form: html, mode, lang
        /// </summary>
        [HttpPost]
        [Route("admin/ai/rewrite")]
        public async Task<IActionResult> Rewrite([FromForm] string html, [FromForm] string mode, [FromForm] string lang = "tr")
        {
            if (!IsAdmin()) return Unauthorized();
            if (string.IsNullOrWhiteSpace(html)) return Json(new { success = false, error = "İçerik boş." });
            try
            {
                var result = await _content.RewriteHtmlAsync(html, mode ?? "improve", lang ?? "tr");
                if (string.IsNullOrWhiteSpace(result))
                    return Json(new { success = false, error = "AI servisi yanıt vermedi. Groq/OpenAI anahtarını kontrol edin." });
                return Json(new { success = true, html = result });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        [Route("admin/ai/embed-products")]
        public async Task<IActionResult> EmbedProducts(int batch = 50)
        {
            if (!IsAdmin()) return Unauthorized();
            var n = await _semantic.EmbedNewOrChangedProductsAsync(batch);
            return Json(new { success = true, processed = n });
        }
    }
}
