using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Sevices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

using GioNextB2C.Web.Helpers;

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
                .BrandActive(db).Where(p => p.B2C == true && p.Vitrinurun == 1 && !basketProductIds.Contains(p.ID))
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
            decimal total = basket?.Total ?? 0m;
            // Hesap sepet sayfasıyla ortak: iki yerde farklı yuvarlama olmasın.
            var shipping = GioNextB2C.Web.Helpers.ShippingProgress.From(
                settings?.UcretsizKargo ?? 0m, total);
            // Uygulanan kupon: mantık CouponState'e taşındı, çünkü sepet SAYFASI da
            // aynı hesabı yapmak zorunda ve burada gömülü kaldığı sürece o sayfa
            // kuponu hiç göremiyordu.
            var _coupon = GioNextB2C.Web.Helpers.CouponState.Resolve(HttpContext.Session, db, total);
            string couponCode = _coupon.Code;
            decimal couponDiscount = _coupon.Discount;
            decimal finalTotal = total - couponDiscount;
            return View(new FruesCartDrawerModel
            {
                Basket = basket,
                CrossSell = crossSell,
                FreeShippingThreshold = shipping.Threshold,
                Remaining = shipping.Remaining,
                ProgressPct = shipping.Percent,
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
