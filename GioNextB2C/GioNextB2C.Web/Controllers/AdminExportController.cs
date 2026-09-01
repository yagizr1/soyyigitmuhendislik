using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 4 — Admin Excel export endpoint'leri. Yetki kontrolü Faz 6'da `RoleAuthorize` ile güçlendirilecek.
    /// </summary>
    public class AdminExportController : Controller
    {
        private readonly IExcelService _excel;
        public AdminExportController(IExcelService excel) { _excel = excel; }

        private bool IsAdmin() => HttpContext.Session.GetString("role") == "1";

        [Route("admin/export/products")]
        public IActionResult Products()
        {
            if (!IsAdmin()) return Unauthorized();
            using var db = new NatraDbContext();
            var data = db.Products.Take(10000).ToList();
            var bytes = _excel.Export(data, "Urunler", new[] { "ProductImages", "resimBase64", "resimBase64Trendyol", "ResimVar" });
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"urunler-{System.DateTime.Now:yyyyMMdd-HHmm}.xlsx");
        }

        [Route("admin/export/orders")]
        public IActionResult Orders()
        {
            if (!IsAdmin()) return Unauthorized();
            using var db = new NatraDbContext();
            var data = db.Order.OrderByDescending(o => o.AddedDate).Take(10000).ToList();
            var bytes = _excel.Export(data, "Siparisler");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"siparisler-{System.DateTime.Now:yyyyMMdd-HHmm}.xlsx");
        }

        [Route("admin/export/users")]
        public IActionResult Users()
        {
            if (!IsAdmin()) return Unauthorized();
            using var db = new NatraDbContext();
            var data = db.User.Take(10000).ToList();
            var bytes = _excel.Export(data, "Kullanicilar", new[] { "UserPassword", "UserPasswordV2", "PasswordSalt" });
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"kullanicilar-{System.DateTime.Now:yyyyMMdd-HHmm}.xlsx");
        }

        [Route("admin/export/stockmovements")]
        public IActionResult StockMovements()
        {
            if (!IsAdmin()) return Unauthorized();
            using var db = new NatraDbContext();
            var data = db.StockMovement.OrderByDescending(s => s.CreatedDate).Take(10000).ToList();
            var bytes = _excel.Export(data, "StokHareketleri");
            return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"stok-hareketleri-{System.DateTime.Now:yyyyMMdd-HHmm}.xlsx");
        }
    }
}
