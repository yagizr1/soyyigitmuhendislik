using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Sevices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Frues sağdan slide-in sepet drawer'ı. Session sepet verisini render eder + "siz de bunu beğenebilirsiniz" cross-sell.
    /// </summary>
    public class FruesCartDrawerViewComponent : ViewComponent
    {
        private readonly IBasketSessionService _basketSession;
        public FruesCartDrawerViewComponent(IBasketSessionService basketSession) { _basketSession = basketSession; }

        public IViewComponentResult Invoke()
        {
            using var db = new NatraDbContext();
            var basket = _basketSession.GetBasket();
            var settings = db.Settings.FirstOrDefault();
            // Sepetteki ürün ID'lerini exclude et — cross-sell'de gösterme
            var basketProductIds = basket?.Basketlines?
                .Where(l => l.ProductsBasket != null)
                .Select(l => l.ProductsBasket.ID)
                .ToHashSet() ?? new HashSet<int>();
            var crossSell = db.Products
                .Where(p => p.B2C == true && p.Vitrinurun == 1 && !basketProductIds.Contains(p.ID))
                .OrderByDescending(p => p.ID)
                .Take(8)
                .ToList();
            // Sepet item'ları için resim fallback'i DB'den fresh çek — session deserialization sırasında bazı alanlar boşaltıyor olabilir
            if (basket?.Basketlines != null)
            {
                foreach (var line in basket.Basketlines)
                {
                    if (line.ProductsBasket == null) continue;
                    var fresh = db.Products.FirstOrDefault(p => p.ID == line.ProductsBasket.ID);
                    if (fresh != null)
                    {
                        if (string.IsNullOrWhiteSpace(line.ProductsBasket.resim)) line.ProductsBasket.resim = fresh.resim;
                    }
                    var pi = db.ProductImages.Where(i => i.StockCode == line.ProductsBasket.stokKodu && i.IsActive).ToList();
                    if (pi.Any()) line.ProductsBasket.ProductImages = pi;
                }
            }
            decimal threshold = settings?.UcretsizKargo ?? 0m;
            decimal total = basket?.Total ?? 0m;
            decimal remaining = threshold > 0 ? System.Math.Max(0, threshold - total) : 0m;
            int progressPct = (threshold > 0)
                ? System.Math.Min(100, System.Math.Max(0, (int)System.Math.Round(total / threshold * 100m)))
                : 0;
            // Uygulanan kupon (varsa) Session'dan oku + indirimi hesapla
            string couponCode = null;
            decimal couponDiscount = 0m;
            try
            {
                var session = HttpContext.Session;
                var json = session.GetString("applied_coupon");
                if (!string.IsNullOrWhiteSpace(json))
                {
                    var snap = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(json);
                    string code = snap?.Code;
                    if (!string.IsNullOrWhiteSpace(code))
                    {
                        // Kuponu DB'den tekrar valide et (süresi dolmuş olabilir)
                        var c = db.Coupon.FirstOrDefault(x => x.Code.ToLower() == code.ToLower() && x.IsActive);
                        var now = System.DateTime.Now;
                        bool valid = c != null
                            && (c.ValidFrom == default || c.ValidFrom <= now)
                            && (c.ValidUntil == default || c.ValidUntil >= now)
                            && (c.UsageLimit == 0 || c.UsedCount < c.UsageLimit)
                            && total >= c.MinBasketTotal;
                        if (valid)
                        {
                            decimal disc = (c.DiscountType == 0) ? total * (c.DiscountValue / 100m) : c.DiscountValue;
                            if (c.MaxDiscount > 0 && disc > c.MaxDiscount) disc = c.MaxDiscount;
                            if (disc > total) disc = total;
                            couponCode = c.Code;
                            couponDiscount = disc;
                        }
                        else
                        {
                            // Geçersizse Session'dan kaldır
                            session.Remove("applied_coupon");
                        }
                    }
                }
            }
            catch { }
            decimal finalTotal = total - couponDiscount;
            return View(new FruesCartDrawerModel
            {
                Basket = basket,
                CrossSell = crossSell,
                FreeShippingThreshold = threshold,
                Remaining = remaining,
                ProgressPct = progressPct,
                AppliedCouponCode = couponCode,
                CouponDiscount = couponDiscount,
                FinalTotal = finalTotal
            });
        }
    }

    public class FruesCartDrawerModel
    {
        public GioNextB2C.Db.Entities.Concrete.Basket Basket { get; set; }
        public List<Products> CrossSell { get; set; } = new();
        public decimal FreeShippingThreshold { get; set; }
        public decimal Remaining { get; set; }
        public int ProgressPct { get; set; }
        public string AppliedCouponCode { get; set; }
        public decimal CouponDiscount { get; set; }
        public decimal FinalTotal { get; set; }
    }
}
