using System;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using GioNextB2C.Web.Helpers;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 5 — Müşteri favorileri (wishlist) toggle endpoint'i.
    /// </summary>
    public class WishlistController : Controller
    {
        private readonly NatraDbContext _db;
        public WishlistController(NatraDbContext db) { _db = db; }

        private int? CurrentUserId()
        {
            var v = HttpContext.Session.GetString("userid");
            return int.TryParse(v, out var id) ? id : (int?)null;
        }

        [HttpPost]
        [Route("wishlist/toggle")]
        public IActionResult Toggle(int productId)
        {
            var uid = CurrentUserId();
            if (uid == null) return Json(new { success = false, requireLogin = true, message = "Favorilere eklemek için giriş yapmalısınız." });

            var existing = _db.Wishlist.FirstOrDefault(w => w.UserId == uid.Value && w.ProductId == productId);
            bool nowAdded;
            if (existing != null) { _db.Wishlist.Remove(existing); nowAdded = false; }
            else { _db.Wishlist.Add(new Wishlist { UserId = uid.Value, ProductId = productId, AddedDate = DateTime.Now }); nowAdded = true; }
            _db.SaveChanges();

            var count = _db.Wishlist.Count(w => w.UserId == uid.Value);
            return Json(new { success = true, added = nowAdded, totalCount = count });
        }

        [Route("wishlist/check")]
        public IActionResult Check(int productId)
        {
            var uid = CurrentUserId();
            if (uid == null) return Json(new { isFavorite = false });
            var fav = _db.Wishlist.Any(w => w.UserId == uid.Value && w.ProductId == productId);
            return Json(new { isFavorite = fav });
        }

        [Route("account/wishlist")]
        [Route("favorilerim")]
        public IActionResult Index()
        {
            var uid = CurrentUserId();
            if (uid == null) return RedirectToAction("Login", "Account");
            // Vitrinde görünmeyen ürün favoriler listesinde de görünmez. Wishlist SATIRI
            // silinmiyor: marka yarın geri açılabilir ve müşterinin listesi aynen dönmeli.
            var items = (from w in _db.Wishlist
                         join p in _db.Products.Visible(_db) on w.ProductId equals p.ID
                         where w.UserId == uid.Value
                         orderby w.AddedDate descending
                         select p).ToList();
            ViewBag.WishlistCount = items.Count;
            return View(items);
        }
    }
}
