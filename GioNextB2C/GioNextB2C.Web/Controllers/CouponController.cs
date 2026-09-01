using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Sevices;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Frues cart drawer kupon endpoint'leri — kupon kodu uygula / kaldır.
    /// Session key: "applied_coupon" → JSON { Code, DiscountType, DiscountValue, MaxDiscount }
    /// </summary>
    public class CouponController : Controller
    {
        private readonly IBasketSessionService _basketSession;
        public CouponController(IBasketSessionService basketSession) { _basketSession = basketSession; }

        [HttpPost]
        [Route("coupon/apply")]
        public JsonResult Apply(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return Json(new { success = false, message = "Kupon kodu boş." });

            using var db = new NatraDbContext();
            var c = db.Coupon.FirstOrDefault(x => x.Code.ToLower() == code.Trim().ToLower());
            if (c == null) return Json(new { success = false, message = "Kupon bulunamadı." });
            if (!c.IsActive) return Json(new { success = false, message = "Kupon aktif değil." });
            var now = DateTime.Now;
            if (c.ValidFrom != default && c.ValidFrom > now) return Json(new { success = false, message = "Kupon henüz geçerli değil." });
            if (c.ValidUntil != default && c.ValidUntil < now) return Json(new { success = false, message = "Kuponun süresi dolmuş." });
            if (c.UsageLimit > 0 && c.UsedCount >= c.UsageLimit) return Json(new { success = false, message = "Kupon kullanım limiti dolmuş." });

            var basket = _basketSession.GetBasket();
            var total = basket?.Total ?? 0m;
            if (c.MinBasketTotal > 0 && total < c.MinBasketTotal)
                return Json(new { success = false, message = $"Min. sepet tutarı {c.MinBasketTotal:C}. Mevcut sepet: {total:C}" });

            // İndirim hesaplama
            decimal discount = 0m;
            if (c.DiscountType == 0) discount = total * (c.DiscountValue / 100m);
            else discount = c.DiscountValue;
            if (c.MaxDiscount > 0 && discount > c.MaxDiscount) discount = c.MaxDiscount;
            if (discount > total) discount = total;

            // Session'a kaydet
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                Code = c.Code,
                DiscountType = c.DiscountType,
                DiscountValue = c.DiscountValue,
                MaxDiscount = c.MaxDiscount,
                MinBasketTotal = c.MinBasketTotal,
                AppliedAt = DateTime.Now
            });
            HttpContext.Session.SetString("applied_coupon", json);

            return Json(new
            {
                success = true,
                message = $"Kupon uygulandı: {c.Code} — {discount:C} indirim",
                code = c.Code,
                discount = discount,
                discountFormatted = discount.ToString("C"),
                newTotal = (total - discount).ToString("C")
            });
        }

        [HttpPost]
        [Route("coupon/remove")]
        public JsonResult Remove()
        {
            HttpContext.Session.Remove("applied_coupon");
            return Json(new { success = true });
        }
    }
}
