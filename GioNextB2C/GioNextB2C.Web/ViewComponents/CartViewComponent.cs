using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Http;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Models;
using GioNextB2C.Web.Sevices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        private IBasketSessionService _basketSessionService;
        private IPuanService _puanService;
        private Microsoft.AspNetCore.Http.IHttpContextAccessor _httpAccessor;
        private NatraDbContext db = new NatraDbContext();

        public CartViewComponent(IBasketSessionService basketSessionService, IPuanService puanService, Microsoft.AspNetCore.Http.IHttpContextAccessor httpAccessor)
        {
            _basketSessionService = basketSessionService;
            _puanService = puanService;
            _httpAccessor = httpAccessor;
        }

        public ViewViewComponentResult Invoke()
        {
            var model = new CartSummaryViewModel();
            model.Basket = _basketSessionService.GetBasket();
            var seo = (from i in db.Settings select i).FirstOrDefault();

            ViewBag.seotitle = "Sepetiniz -" + seo.Title;
            ViewBag.seoDescription = seo.Description;
            ViewBag.seoKeyword = seo.Keyword;
            ViewBag.Teslimat = seo.TeslimatSaat;
            ViewBag.MenuLimit = seo.MenuLimit;
            ViewBag.KatLimit = seo.AnsayfaKatLimit;
            ViewBag.UcretsizKargo = seo.UcretsizKargo;
            ViewBag.SayfadaGoster = seo.SayfadaGoster;
            ViewBag.AltLimit = seo.AALimit;
            ViewBag.KargoFiyat = decimal.Zero;
            ViewBag.KargoFiyat = (from i in db.Kargo where i.Aktif == 1 select i).FirstOrDefault()?.KargoFiyat;

            ViewBag.PuanAktif = seo?.PuanAktif == 1;
            ViewBag.PuanTlDegeri = seo?.PuanTlDegeri ?? 1m;
            ViewBag.PuanMinKullanim = seo?.PuanMinKullanim ?? 0;
            ViewBag.PuanMaxKullanimYuzde = seo?.PuanMaxKullanimYuzde ?? 100;
            decimal bakiye = 0m;
            try
            {
                var uidStr = _httpAccessor.HttpContext?.Session?.GetString("userid");
                if (int.TryParse(uidStr, out var uid)) bakiye = _puanService.GetBakiye(uid);
            }
            catch { }
            ViewBag.PuanBakiye = bakiye;

            // Kupon durumu — çekmeceyle AYNI hesap (CouponState). Sepet sayfası
            // kuponu hiç bilmiyordu: çekmecede kupon uygulayan müşteri /cart'ta
            // indirimsiz toplam görüyordu.
            var _coupon = GioNextB2C.Web.Helpers.CouponState.Resolve(
                _httpAccessor.HttpContext?.Session, db, model.Basket?.Total ?? 0m);
            ViewBag.AppliedCouponCode = _coupon.Code;
            ViewBag.CouponDiscount = _coupon.Discount;

            return View(model: model);
        }
    }
}
