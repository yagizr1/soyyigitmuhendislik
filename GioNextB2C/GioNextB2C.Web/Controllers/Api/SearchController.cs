using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Services.Ai;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers.Api
{
    /// <summary>
    /// Faz 7.D — Müşteri tarafı semantic search. Mevcut kelime-eşleşme aramasına ek (hibrit).
    /// </summary>
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly ISemanticSearchService _semantic;
        private readonly NatraDbContext _db;

        public SearchController(ISemanticSearchService semantic, NatraDbContext db) { _semantic = semantic; _db = db; }

        [HttpGet]
        [Route("api/search/semantic")]
        public async Task<IActionResult> Semantic(string q, int top = 12)
        {
            if (string.IsNullOrWhiteSpace(q)) return Ok(new { hits = new object[0] });
            var hits = await _semantic.SearchAsync(q, top);
            if (hits.Count == 0) return Ok(new { hits = new object[0], message = "Embedding hazır değil veya sonuç yok. /admin/ai/embed-products ile ürünleri embed edin." });

            var ids = hits.Select(h => h.ProductId).ToList();
            var products = _db.Products.Where(p => ids.Contains(p.ID))
                .Select(p => new { p.ID, p.stokKodu, p.stokAciklamasi, p.marka, p.satisFiyati1, p.resim }).ToList();

            var result = hits.Join(products, h => h.ProductId, p => p.ID, (h, p) => new
            {
                p.ID, p.stokKodu, p.stokAciklamasi, p.marka, p.satisFiyati1, p.resim,
                score = System.Math.Round(h.Score, 4)
            });
            return Ok(new { hits = result });
        }
    }
}
