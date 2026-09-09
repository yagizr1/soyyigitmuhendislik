using System;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Helpers;
using GioNextB2C.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// "Fiyat Alınız" / "Stok Tükendi" penceresinden gelen teklif talepleri.
    ///
    /// Uç bilerek kimlik doğrulamasız: müşteri giriş yapmadan da fiyat sorabilmeli. Bu yüzden
    /// hız sınırı ve alan doğrulaması burada; ürün bilgisi de istemciden değil veritabanından
    /// okunuyor — penceredeki data-* değerleri yalnızca gösterim içindir.
    /// </summary>
    public class TeklifController : Controller
    {
        private readonly NatraDbContext _db;
        private readonly RateLimiter _limiter;
        private readonly IOrderMailAddressService _mailAddresses;
        private readonly IMailLogService _mailLog;

        public TeklifController(NatraDbContext db, RateLimiter limiter,
                                IOrderMailAddressService mailAddresses, IMailLogService mailLog)
        {
            _db = db;
            _limiter = limiter;
            _mailAddresses = mailAddresses;
            _mailLog = mailLog;
        }

        [HttpPost]
        [Route("teklif-iste")]
        [ValidateAntiForgeryToken]
        public IActionResult Iste(int productId, string adSoyad, string telefon, string eposta,
                                  string firma, string mesaj, int adet = 1, string kanal = "fiyat")
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "anon";
            if (!_limiter.Allow("teklif", ip, limit: 5, window: TimeSpan.FromMinutes(10)))
                return Json(new { isSuccess = false, message = "Çok fazla talep gönderdiniz. Lütfen bir süre sonra tekrar deneyin." });

            adSoyad = Kirp(adSoyad, 150);
            telefon = Kirp(telefon, 40);
            eposta = Kirp(eposta, 200);
            firma = Kirp(firma, 200);
            mesaj = Kirp(mesaj, 2000);

            if (string.IsNullOrWhiteSpace(adSoyad))
                return Json(new { isSuccess = false, message = "Lütfen adınızı yazın." });

            // Telefon ya da e-postadan en az biri şart — yoksa talebe dönüş yapılamaz.
            if (string.IsNullOrWhiteSpace(telefon) && string.IsNullOrWhiteSpace(eposta))
                return Json(new { isSuccess = false, message = "Size ulaşabilmemiz için telefon ya da e-posta yazın." });

            if (!string.IsNullOrWhiteSpace(eposta) && !eposta.Contains('@'))
                return Json(new { isSuccess = false, message = "E-posta adresi geçerli görünmüyor." });

            // Ürün bilgisi sunucudan; istemciden gelen ada/koda güvenilmez.
            // Görünürlük de burada kontrol ediliyor: vitrinde olmayan (kanal bayrağı
            // kapalı ya da markası pasife alınmış) bir ürün için teklif toplanmamalı.
            var product = _db.Products.FirstOrDefault(p => p.ID == productId);
            if (product == null || !GioNextB2C.Web.Helpers.ProductVisibility.IsVisible(product, _db))
                return Json(new { isSuccess = false, message = "Ürün bulunamadı." });

            var urunAd = string.IsNullOrWhiteSpace(product.StokAciklamaB2C)
                ? product.stokAciklamasi
                : product.StokAciklamaB2C;

            var talep = new TeklifTalep
            {
                ProductId = product.ID,
                StokKodu = product.stokKodu,
                UrunAd = Kirp(urunAd, 300),
                UrunGorsel = Kirp(ProductMedia.Find(product), 500),
                Adet = adet < 1 ? 1 : (adet > 9999 ? 9999 : adet),
                AdSoyad = adSoyad,
                Telefon = telefon,
                Eposta = eposta,
                Firma = firma,
                Mesaj = mesaj,
                UserId = CurrentUserId(),
                Durum = TeklifDurum.Beklemede,
                Kanal = kanal == "stok" ? "stok" : "fiyat",
                IpAdresi = Kirp(ip, 45),
                Tarih = DateTime.Now
            };

            // ÖNCE kayıt: MailHelper istisnaları sessizce yutuyor ve SMTP ayarı koda gömülü.
            // Mail gitmese bile talebin kaybolmaması gerekiyor.
            _db.TeklifTalep.Add(talep);
            _db.SaveChanges();

            BildirimGonder(talep);

            return Json(new
            {
                isSuccess = true,
                message = "Talebiniz bize ulaştı. En kısa sürede sizinle iletişime geçeceğiz."
            });
        }

        private int? CurrentUserId()
        {
            var v = HttpContext.Session.GetString("userid");
            return int.TryParse(v, out var id) ? id : (int?)null;
        }

        private static string Kirp(string value, int max)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            var t = value.Trim();
            return t.Length <= max ? t : t.Substring(0, max);
        }

        /// <summary>
        /// Yöneticilere bildirim maili. Sipariş bildirimindeki desenin aynısı
        /// (<c>BasketController</c>): arka planda, hata yutularak — istek yolu bloklanmasın.
        /// </summary>
        private void BildirimGonder(TeklifTalep t)
        {
            try
            {
                var alicilar = _mailAddresses.GetAll(x => x.IsActive)
                                             .Select(x => x.MailAddress)
                                             .Where(x => !string.IsNullOrWhiteSpace(x))
                                             .ToList();
                if (alicilar.Count == 0) return;

                var baslik = t.Kanal == "stok" ? "Stok Bildirimi Talebi" : "Yeni Teklif Talebi";
                var govde =
                    $"{baslik}\n\n" +
                    $"Ürün      : {t.UrunAd} ({t.StokKodu})\n" +
                    $"Adet      : {t.Adet}\n" +
                    $"Ad Soyad  : {t.AdSoyad}\n" +
                    $"Telefon   : {t.Telefon}\n" +
                    $"E-posta   : {t.Eposta}\n" +
                    $"Firma     : {t.Firma}\n" +
                    $"Mesaj     : {t.Mesaj}\n" +
                    $"Tarih     : {t.Tarih:dd.MM.yyyy HH:mm}\n\n" +
                    "Yönetim paneli → Teklif Talepleri";

                Task.Run(() =>
                {
                    try { MailHelper.SendMail(_mailLog, $"{baslik} — {t.UrunAd}", govde, alicilar); }
                    catch { /* mail gitmese de talep veritabanında duruyor */ }
                });
            }
            catch { /* alıcı listesi okunamadıysa da talep kaybolmasın */ }
        }
    }
}
