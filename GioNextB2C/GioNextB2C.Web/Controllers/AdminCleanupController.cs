using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Authorize;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.Controllers
{
    [AdminAuthorize]
    public class AdminCleanupController : Controller
    {
        private readonly NatraDbContext _db;
        public AdminCleanupController(NatraDbContext db) { _db = db; }

        // Marka tablosunu tamamen temizle (kullanıcı isteği — tekrarlanan kayıtlar nedeniyle)
        [HttpGet, Route("admin/cleanup/brands")]
        public IActionResult ClearBrands()
        {
            var n = _db.Database.ExecuteSqlRaw("DELETE FROM `Branding`;");
            return Json(new { ok = true, deleted = n });
        }

        // Banner tablosunu tamamen temizle
        [HttpGet, Route("admin/cleanup/banners")]
        public IActionResult ClearBanners()
        {
            var n = _db.Database.ExecuteSqlRaw("DELETE FROM `Banner`;");
            return Json(new { ok = true, deleted = n });
        }
    }
}
