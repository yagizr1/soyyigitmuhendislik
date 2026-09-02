using GioNextB2C.Web.Authorize;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 10 — Modern admin paneli (GioWeb stili). Mevcut /manager/* legacy korunur.
    /// Tüm action'lar AdminAuthorize ile korunur.
    /// </summary>
    [AdminAuthorize]
    public class AdminPanelController : Controller
    {
        [Route("admin")]
        [Route("admin/index")]
        public IActionResult Index() => View();

        [Route("admin/products")] public IActionResult Products() => View();
        [Route("admin/categories")] public IActionResult Categories() => View();
        [Route("admin/brands")] public IActionResult Brands() => View();
        [Route("admin/colors")] public IActionResult Colors() => View();
        [Route("admin/collections")] public IActionResult Collections() => View();
        [Route("admin/variants")] public IActionResult Variants() => View();
        [Route("admin/blog")] public IActionResult Blog() => View();
        [Route("admin/sliders")] public IActionResult Sliders() => View();
        [Route("admin/heroes")] public IActionResult Heroes() => View();
        [Route("admin/announcements")] public IActionResult Announcements() => View();
        [Route("admin/pages")] public IActionResult Pages() => View();
        [Route("admin/menu")] public IActionResult Menu() => View();
        [Route("admin/coupons")] public IActionResult Coupons() => View();
        [Route("admin/reviews")] public IActionResult Reviews() => View();
        [Route("admin/orders")] public IActionResult Orders() => View();
        [Route("admin/themes")] public IActionResult Themes() => View();

        // Hızlı tema uygulama — admin login durumda tek tıkla Settings.Theme değiştirir
        [Route("admin/themes/apply/{code}")]
        public IActionResult ApplyTheme(string code)
        {
            using var db = new GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork.NatraDbContext();
            var settings = db.Settings.FirstOrDefault();
            if (settings == null) return Content("Settings kaydı yok.");
            var profile = db.ThemeProfile.FirstOrDefault(t => t.Code == code);
            if (profile == null) return Content($"Tema bulunamadı: {code}");
            settings.Theme = code;
            settings.ActiveThemeProfileId = profile.ThemeProfileId;
            db.SaveChanges();
            Helpers.ThemeHelper.InvalidateCache();
            return Redirect("/");
        }
        [Route("admin/support")] public IActionResult Support() => View();
        [Route("admin/settings")] public IActionResult Settings() => View();

        // Faz 11 — Mevcut Manager modüllerinin yeni layout altında host'lanması
        [Route("admin/models")] public IActionResult Models() => View();
        [Route("admin/wishlist")] public IActionResult Wishlist() => View();
        [Route("admin/stock")] public IActionResult Stock() => View();
        [Route("admin/users")] public IActionResult Users() => View();
        [Route("admin/banners")] public IActionResult Banners() => View();
        [Route("admin/banks")] public IActionResult Banks() => View();
        [Route("admin/shipping")] public IActionResult Shipping() => View();
        [Route("admin/mail-addresses")] public IActionResult MailAddresses() => View();
        [Route("admin/search-keywords")] public IActionResult SearchKeywords() => View();
        [Route("admin/notifications")] public IActionResult Notifications() => View();
        [Route("admin/audit")] public IActionResult Audit() => View();
        [Route("admin/bulk")] public IActionResult Bulk() => View();

        // Faz 13 — Sanal POS Yönetimi
        [Route("admin/sanalpos")] public IActionResult SanalPos() => View();

        // Faz D — Konum bazlı kargo tarifeleri
        [Route("admin/shipping/rates")] public IActionResult ShippingRates() => View();

        // Faz D — Ürün × il kargo yasakları
        [Route("admin/shipping/exclusions")] public IActionResult ShippingExclusions() => View();

        // Puan (sadakat) yönetimi
        [Route("admin/rewards")] public IActionResult Rewards() => View();
        [Route("admin/teklifler")] public IActionResult Teklifler() => View();
    }
}
