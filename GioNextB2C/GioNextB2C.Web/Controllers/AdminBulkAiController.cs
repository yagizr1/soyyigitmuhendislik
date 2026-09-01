using System.Threading.Tasks;
using GioNextB2C.Web.Authorize;
using GioNextB2C.Web.Sevices.Ai;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Toplu AI Araçları — tüm entity'leri tek istekle TR'den 7 dile çevirir.
    /// </summary>
    [AdminAuthorize]
    public class AdminBulkAiController : Controller
    {
        private readonly IBulkTranslationService _bulk;
        public AdminBulkAiController(IBulkTranslationService bulk) { _bulk = bulk; }

        [HttpPost, Route("admin/ai/bulk/products")]
        public async Task<IActionResult> Products() => J(await _bulk.TranslateAllProductsAsync());

        [HttpPost, Route("admin/ai/bulk/blog")]
        public async Task<IActionResult> Blog() => J(await _bulk.TranslateAllBlogPostsAsync());

        [HttpPost, Route("admin/ai/bulk/sliders")]
        public async Task<IActionResult> Sliders() => J(await _bulk.TranslateAllSlidersAsync());

        [HttpPost, Route("admin/ai/bulk/announcements")]
        public async Task<IActionResult> Announcements() => J(await _bulk.TranslateAllAnnouncementsAsync());

        [HttpPost, Route("admin/ai/bulk/heroes")]
        public async Task<IActionResult> Heroes() => J(await _bulk.TranslateAllHeroBlocksAsync());

        [HttpPost, Route("admin/ai/bulk/collections")]
        public async Task<IActionResult> Collections() => J(await _bulk.TranslateAllCollectionsAsync());

        [HttpPost, Route("admin/ai/bulk/categories")]
        public async Task<IActionResult> Categories() => J(await _bulk.TranslateAllCategoriesAsync());

        [HttpPost, Route("admin/ai/bulk/pages")]
        public async Task<IActionResult> Pages() => J(await _bulk.TranslateAllPagesAsync());

        private IActionResult J((int total, int translated, int skipped, string log) r)
            => Json(new { success = true, total = r.total, translated = r.translated, skipped = r.skipped, log = r.log });
    }
}
