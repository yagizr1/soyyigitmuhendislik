using System;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Sevices;
using GioNextB2C.Web.ExtensionsMethod;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Müşteri puan sayfası ve sepet/katalog harcama endpoint'leri.
    /// </summary>
    public class PuanController : Controller
    {
        private readonly IPuanService _puanService;
        private readonly IBasketSessionService _basketSession;

        public PuanController(IPuanService puanService, IBasketSessionService basketSession)
        {
            _puanService = puanService;
            _basketSession = basketSession;
        }

        private int? CurrentUserId()
        {
            var v = HttpContext.Session.GetString("userid");
            return int.TryParse(v, out var id) ? id : (int?)null;
        }

        [Route("puanlarim")]
        public IActionResult Index()
        {
            var uid = CurrentUserId();
            if (uid == null) return RedirectToAction("Login", "Account");

            using var db = new NatraDbContext();
            var settings = db.Settings.FirstOrDefault();

            ViewBag.Bakiye = _puanService.GetBakiye(uid.Value);
            ViewBag.Hareketler = _puanService.GetHareketler(uid.Value, 50);
            ViewBag.Katalog = _puanService.GetKatalog(true);
            var ozet = _puanService.GetOzet(uid.Value);
            ViewBag.ToplamKazanim = ozet.kazanilan;
            ViewBag.ToplamHarcama = ozet.harcanan;
            ViewBag.PuanAktif = settings?.PuanAktif == 1;
            ViewBag.PuanTlDegeri = settings?.PuanTlDegeri ?? 1m;
            ViewBag.PuanMinKullanim = settings?.PuanMinKullanim ?? 0;
            return View();
        }

        [HttpPost]
        [Route("puan/katalog-talep")]
        public async Task<IActionResult> KatalogTalep(int katalogId)
        {
            var uid = CurrentUserId();
            if (uid == null) return Json(new { success = false, requireLogin = true });
            var r = await _puanService.KatalogTalepOlustur(uid.Value, katalogId);
            var bakiye = _puanService.GetBakiye(uid.Value);
            return Json(new { success = r.ok, message = r.msg, bakiye });
        }

        [HttpPost]
        [Route("basket/puan-kullan")]
        public IActionResult SepetPuanKullan(decimal puan)
        {
            var uid = CurrentUserId();
            if (uid == null) return Json(new { success = false, requireLogin = true });
            if (puan <= 0) return Json(new { success = false, message = "Geçersiz puan" });

            using var db = new NatraDbContext();
            var settings = db.Settings.FirstOrDefault();
            if (settings == null || settings.PuanAktif != 1)
                return Json(new { success = false, message = "Puan sistemi pasif" });

            var bakiye = _puanService.GetBakiye(uid.Value);
            if (puan > bakiye) return Json(new { success = false, message = $"Yetersiz bakiye ({bakiye:N2})" });

            var basket = _basketSession.GetBasket();
            var sepetTutar = basket.Total;
            if (sepetTutar <= 0) return Json(new { success = false, message = "Sepet boş" });

            var tlDegeri = settings.PuanTlDegeri > 0 ? settings.PuanTlDegeri : 1m;
            var indirim = puan * tlDegeri;
            var maxIndirim = sepetTutar * (settings.PuanMaxKullanimYuzde / 100m);
            if (indirim > maxIndirim)
            {
                var maxPuan = Math.Floor(maxIndirim / tlDegeri);
                return Json(new { success = false, message = $"En fazla {maxPuan:N0} puan kullanabilirsin" });
            }
            if (settings.PuanMinKullanim > 0 && puan < settings.PuanMinKullanim)
                return Json(new { success = false, message = $"Minimum {settings.PuanMinKullanim} puan" });

            basket.KullanilanPuan = puan;
            basket.PuanIndirimTL = indirim;
            _basketSession.SetBasket(basket);

            return Json(new { success = true, kullanilanPuan = puan, indirimTL = indirim, yeniToplam = sepetTutar - indirim });
        }

        [HttpPost]
        [Route("basket/puan-iptal")]
        public IActionResult SepetPuanIptal()
        {
            var basket = _basketSession.GetBasket();
            basket.KullanilanPuan = 0;
            basket.PuanIndirimTL = 0;
            _basketSession.SetBasket(basket);
            return Json(new { success = true });
        }
    }
}
