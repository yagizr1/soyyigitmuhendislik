using System;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 5 — Sepete kupon kodu uygulama. BasketController'a dokunmadan ek endpoint.
    /// Frontend AJAX ile çağırır, response'taki indirim oranı sepet UI'da gösterilir.
    /// Sipariş tamamlandığında OrderH.CouponId/DiscountAmount alanları doldurulur.
    /// </summary>
    public class BasketCouponController : Controller
    {
        private readonly NatraDbContext _db;
        public BasketCouponController(NatraDbContext db) { _db = db; }

        [HttpPost]
        [Route("basket/coupon/apply")]
        public IActionResult Apply(string code, decimal basketTotal)
        {
            if (string.IsNullOrWhiteSpace(code))
                return Json(new { success = false, message = "Kupon kodu giriniz." });

            var now = DateTime.Now;
            var c = _db.Coupon.FirstOrDefault(x => x.Code == code);
            if (c == null) return Json(new { success = false, message = "Kupon bulunamadı." });
            if (!c.IsActive) return Json(new { success = false, message = "Bu kupon aktif değil." });
            if (c.ValidFrom > now) return Json(new { success = false, message = "Kupon henüz aktif değil." });
            if (c.ValidUntil < now) return Json(new { success = false, message = "Kuponun süresi doldu." });
            if (c.UsageLimit > 0 && c.UsedCount >= c.UsageLimit) return Json(new { success = false, message = "Kupon kullanım limiti doldu." });
            if (basketTotal < c.MinBasketTotal) return Json(new { success = false, message = $"Bu kupon için minimum sepet tutarı: ₺{c.MinBasketTotal:N2}" });

            decimal discount = c.DiscountType == 0
                ? basketTotal * c.DiscountValue / 100m
                : c.DiscountValue;
            if (c.MaxDiscount > 0 && discount > c.MaxDiscount) discount = c.MaxDiscount;

            // Sepet session'ına kaydet — checkout sırasında OrderH'a yansıtılacak
            HttpContext.Session.SetString("CouponId", c.CouponId.ToString());
            HttpContext.Session.SetString("CouponCode", c.Code);
            HttpContext.Session.SetString("CouponDiscount", discount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture));

            return Json(new
            {
                success = true,
                couponId = c.CouponId,
                code = c.Code,
                discountAmount = Math.Round(discount, 2),
                newTotal = Math.Round(basketTotal - discount, 2),
                message = $"✓ Kupon uygulandı: ₺{discount:N2} indirim"
            });
        }

        [HttpPost]
        [Route("basket/coupon/remove")]
        public IActionResult Remove()
        {
            HttpContext.Session.Remove("CouponId");
            HttpContext.Session.Remove("CouponCode");
            HttpContext.Session.Remove("CouponDiscount");
            return Json(new { success = true });
        }

        [Route("basket/coupon/current")]
        public IActionResult Current()
        {
            var id = HttpContext.Session.GetString("CouponId");
            var code = HttpContext.Session.GetString("CouponCode");
            var disc = HttpContext.Session.GetString("CouponDiscount");
            if (string.IsNullOrEmpty(id)) return Json(new { hasCoupon = false });
            return Json(new { hasCoupon = true, couponId = id, code, discount = disc });
        }
    }
}
