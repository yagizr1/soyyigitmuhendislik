using System.Threading.Tasks;
using GioNextB2C.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 5.D + Faz 0 NatraERP — Admin stok eşitleme endpoint'leri.
    /// </summary>
    public class AdminStockController : Controller
    {
        private readonly IStockSyncService _stock;
        private readonly GioNextB2C.Web.Services.NatraERPClient _natra;
        public AdminStockController(IStockSyncService stock, GioNextB2C.Web.Services.NatraERPClient natra)
        { _stock = stock; _natra = natra; }

        private bool IsAdmin() => HttpContext.Session.GetString("role") == "1";

        /// <summary>Son 72 saatteki siparişler için StockMovement kayıtlarını idempotent oluşturur.</summary>
        [HttpPost]
        [Route("admin/stock/sync-orders")]
        public async Task<IActionResult> SyncOrders(int hoursBack = 72)
        {
            if (!IsAdmin()) return Unauthorized();
            var result = await _stock.SyncRecentOrdersAsync(hoursBack);
            return Json(new
            {
                success = result.Errors.Count == 0,
                ordersProcessed = result.OrdersProcessed,
                movementsCreated = result.MovementsCreated,
                lowStockProducts = result.LowStockProducts,
                errors = result.Errors
            });
        }

        /// <summary>Manuel stok düzeltme.</summary>
        [HttpPost]
        [Route("admin/stock/adjust")]
        public async Task<IActionResult> Adjust(int productId, decimal newQuantity, string note)
        {
            if (!IsAdmin()) return Unauthorized();
            var result = await _stock.AdjustStockAsync(productId, newQuantity, note);
            return Json(new { success = result.Errors.Count == 0, errors = result.Errors });
        }

        /// <summary>NatraERP'den stok verilerini çekip lokale uygular.</summary>
        [HttpPost]
        [Route("admin/stock/sync-natra")]
        public async Task<IActionResult> SyncFromNatra()
        {
            if (!IsAdmin()) return Unauthorized();
            try
            {
                var stocks = await _natra.GetStockAsync();
                return Json(new { success = true, message = $"NatraERP'den {stocks.Count} stok kaydı alındı. (Otomatik uygulama Faz 6'da; şimdilik sadece çekildi.)" });
            }
            catch (System.Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }
    }
}
