using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Text.Json;
using System.Threading.Tasks;
using LinqKit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using GioNextB2C.Web.Authorize;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Helpers;
using GioNextB2C.Web.Models;
using GioNextB2C.Web.Sevices;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace GioNextB2C.Web.Controllers
{
    public class HomeController : Controller
    {
        NatraDbContext db = new NatraDbContext();
        private IProductService _productService;
        private IBasketSessionService _basketSessionService;
        private IBasketService _basketService;
        private IBasketLineService _basketLineService;
        private ISearchKeywordService _searchKeywordService;
        private ISearchKeywordMapService _searchKeywordMapService;
        private IProductImagesService _productImagesService;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly int ItemsPerPageCount = 16;

        public HomeController(IBasketSessionService basketSessionService,
                              IBasketService basketService,
                              IProductService productService,
                              IHttpClientFactory httpClientFactory,
                              IBasketLineService basketLineService,
                              ISearchKeywordService searchKeywordService,
                              ISearchKeywordMapService searchKeywordMapService,
                              IProductImagesService productImagesService)
        {
            _productService = productService;
            _basketService = basketService;
            _basketSessionService = basketSessionService;
            _basketLineService = basketLineService;
            _searchKeywordService = searchKeywordService;
            _searchKeywordMapService = searchKeywordMapService;
            _productImagesService = productImagesService;
            _httpClientFactory = httpClientFactory;
        }

        string ReplaceName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
            return name;
            }

            return name
                .Replace(" - ", "-")
                .Replace(" ? ", "-")
                .Replace(" ? -", "-")
                .Replace(" ?", "")
                .Replace(" ", "-")
                .Replace("?", "")
                .Replace(":", "-")
                .ToLower()
                .Replace("ç", "c")
                .Replace("ı", "i")
                .Replace("ş", "s")
                .Replace("ö", "o")
                .Replace("ü", "u")
                .Replace("ğ", "g")
                .Replace(",", "-")
                .Replace("'", "-")
                .Replace(".", "-")
                .Replace("#", "sharp");
        }

        static string Mac()
        {
            ManagementClass manager = new ManagementClass("Win32_NetworkAdapterConfiguration");
            foreach (ManagementObject obj in manager.GetInstances())
            {
                if ((bool)obj["IPEnabled"])
                {
                    return obj["MacAddress"].ToString();
                }
            }

            return String.Empty;
        }

        // Yeni 5 modern tema (Faz 2) — marketv1 paternini takip eder, sadece view adı farklı.
        // İçerik blokları aynı; tema kodu _view.cshtml'de Settings.ActiveThemeProfileId'den okunup CSS uygulanır.
        // / ana sayfa — Settings.Theme'e göre uygun view
        [Route("/")]
        public ActionResult Index()
        {
            var settings = (from i in db.Settings select i).FirstOrDefault();
            var theme = settings?.Theme;
            if (string.IsNullOrWhiteSpace(theme)) theme = "marketv1";
            var allowed = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { "modern-fashion", "marketplace-grid", "dark-luxury", "mobile-first", "bento-modern",
              "marketv1", "marketv2", "otov1", "natrav1",
              "frues1-classic", "frues2-discount", "frues3-dual", "frues4-drama", "frues5-showcase" };
            if (!allowed.Contains(theme)) theme = "marketv1";

            ProductAddViewsModel mv = new ProductAddViewsModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.Google = seo.GgUID;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                string wp = "9" + seo.Mobile?.Replace(" ", "");
                ViewBag.Mobil = wp;
                ViewBag.facebookDomainVerification = seo.FacebookDomainVerification;
                ViewBag.FacebooxPixelScript = seo.FacebooxPixelScript;
                ViewBag.FacebooxPixelNonScript = seo.FacebooxPixelNonScript;
            }
            try
            {
                mv.BrandingList = db.Branding.AsNoTracking().Select(x => new GioNextB2C.Db.Entities.Concrete.Branding {
                    ID = x.ID, MarkaID = x.MarkaID, MarkaKodu = x.MarkaKodu, MarkaTipi = x.MarkaTipi, MarkaLogo = x.MarkaLogo, Aktif = x.Aktif
                }).ToList();
            }
            catch { mv.BrandingList = new List<GioNextB2C.Db.Entities.Concrete.Branding>(); }
            mv.ModelList = (from z in db.Modeller select z).ToList();
            mv.ProductsList = (from x in db.Products.BrandActive(db).OrderByDescending(x => x.ID) where x.B2C == true && x.Vitrinurun == 1 select x).ToList();
            foreach (var item in mv.ProductsList)
            {
                item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);
                ViewBag.stok = item.stokKodu;
            }
            try
            {
                mv.BannerList = db.Banner.AsNoTracking().Select(b => new GioNextB2C.Db.Entities.Concrete.Banner {
                    BannerID = b.BannerID, BannerTitle = b.BannerTitle, BannerUrl = b.BannerUrl, BannerType = b.BannerType,
                    BannerPath = b.BannerPath, MobileImagePath = b.MobileImagePath, ButtonText = b.ButtonText, IsActive = b.IsActive,
                    StartDate = b.StartDate, EndDate = b.EndDate, ThemeName = b.ThemeName, Position = b.Position
                }).ToList();
            }
            catch { mv.BannerList = new List<GioNextB2C.Db.Entities.Concrete.Banner>(); }
            mv.Categories = (from c in db.Categories select c).Distinct().ToList();
            return View(theme, mv);
        }

        [Route("modern-fashion")]
        public ActionResult ModernFashion() => RenderTheme("modern-fashion");
        [Route("marketplace-grid")]
        public ActionResult MarketplaceGrid() => RenderTheme("marketplace-grid");
        [Route("dark-luxury")]
        public ActionResult DarkLuxury() => RenderTheme("dark-luxury");
        [Route("mobile-first")]
        public ActionResult MobileFirst() => RenderTheme("mobile-first");
        [Route("bento-modern")]
        public ActionResult BentoModern() => RenderTheme("bento-modern");

        [Route("frues1-classic")] public ActionResult Frues1Classic() => RenderTheme("frues1-classic");
        [Route("frues2-discount")] public ActionResult Frues2Discount() => RenderTheme("frues2-discount");
        [Route("frues3-dual")] public ActionResult Frues3Dual() => RenderTheme("frues3-dual");
        [Route("frues4-drama")] public ActionResult Frues4Drama() => RenderTheme("frues4-drama");
        [Route("frues5-showcase")] public ActionResult Frues5Showcase() => RenderTheme("frues5-showcase");

        // Generic theme-by-code fallback: ThemeProfile DB'de var ama Views/Home/<code>.cshtml yoksa
        // marketv1 view'ını o tema profilinin renkleriyle render eder. /Home/{code} URL deseni.
        [Route("Home/{themeCode:regex(^[[a-zA-Z0-9_-]]+$)}")]
        public ActionResult ByThemeCode(string themeCode)
        {
            if (string.IsNullOrWhiteSpace(themeCode) || themeCode.Length > 64) return NotFound();

            var profile = db.ThemeProfile.FirstOrDefault(t => t.Code == themeCode);
            if (profile == null) return NotFound();

            // View dosyası varsa onu render. Yoksa Frues-style modern generic fallback'e yönlendir.
            // _view.cshtml'in (marketv1, vb. eski view'lar) palet override'u Settings.ActiveThemeProfileId / Theme'den okuyor.
            // ViewBag.PreviewThemeProfile ile DB'deki Settings'i değiştirmeden geçici palet override veriyoruz.
            ViewBag.PreviewThemeProfile = profile;

            var viewEngine = HttpContext.RequestServices.GetService<ICompositeViewEngine>();
            bool hasView = false;
            if (viewEngine != null)
            {
                var find = viewEngine.FindView(ControllerContext, themeCode, isMainPage: false);
                hasView = find.Success;
            }

            if (hasView)
            {
                return RenderTheme(themeCode);
            }

            // Modern generic fallback — Frues layout + ThemeProfile palet
            ViewBag.GenericThemeCode = themeCode;
            return RenderTheme("_modern-generic");
        }

        private ActionResult RenderTheme(string themeCode)
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.Google = seo.GgUID;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                string wp = "9" + seo.Mobile?.Replace(" ", "");
                ViewBag.Mobil = wp;
                ViewBag.facebookDomainVerification = seo.FacebookDomainVerification;
                ViewBag.FacebooxPixelScript = seo.FacebooxPixelScript;
                ViewBag.FacebooxPixelNonScript = seo.FacebooxPixelNonScript;
            }
            try
            {
                mv.BrandingList = db.Branding.AsNoTracking().Select(x => new GioNextB2C.Db.Entities.Concrete.Branding {
                    ID = x.ID, MarkaID = x.MarkaID, MarkaKodu = x.MarkaKodu, MarkaTipi = x.MarkaTipi, MarkaLogo = x.MarkaLogo, Aktif = x.Aktif
                }).ToList();
            }
            catch { mv.BrandingList = new List<GioNextB2C.Db.Entities.Concrete.Branding>(); }
            mv.ModelList = (from z in db.Modeller select z).ToList();
            mv.ProductsList = (from x in db.Products.BrandActive(db).OrderByDescending(x => x.ID) where x.B2C == true && x.Vitrinurun == 1 select x).ToList();
            foreach (var item in mv.ProductsList)
            {
                item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);
                ViewBag.stok = item.stokKodu;
            }
            try
            {
                mv.BannerList = db.Banner.AsNoTracking().Select(b => new GioNextB2C.Db.Entities.Concrete.Banner {
                    BannerID = b.BannerID, BannerTitle = b.BannerTitle, BannerUrl = b.BannerUrl, BannerType = b.BannerType,
                    BannerPath = b.BannerPath, MobileImagePath = b.MobileImagePath, ButtonText = b.ButtonText, IsActive = b.IsActive,
                    StartDate = b.StartDate, EndDate = b.EndDate, ThemeName = b.ThemeName, Position = b.Position
                }).ToList();
            }
            catch { mv.BannerList = new List<GioNextB2C.Db.Entities.Concrete.Banner>(); }
            mv.Categories = (from c in db.Categories select c).Distinct().ToList();
            ViewBag.ThemeCssCode = themeCode;
            return View(themeCode, mv);
        }

        public ActionResult marketv1()
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.Google = seo.GgUID;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                string wp = "9" + seo.Mobile?.Replace(" ", "");
                ViewBag.Mobil = wp;
                ViewBag.facebookDomainVerification = seo.FacebookDomainVerification;
                ViewBag.FacebooxPixelScript = seo.FacebooxPixelScript;
                ViewBag.FacebooxPixelNonScript = seo.FacebooxPixelNonScript;
            }
            try
            {
                mv.BrandingList = db.Branding.AsNoTracking().Select(x => new GioNextB2C.Db.Entities.Concrete.Branding {
                    ID = x.ID, MarkaID = x.MarkaID, MarkaKodu = x.MarkaKodu, MarkaTipi = x.MarkaTipi, MarkaLogo = x.MarkaLogo, Aktif = x.Aktif
                }).ToList();
            }
            catch { mv.BrandingList = new List<GioNextB2C.Db.Entities.Concrete.Branding>(); }
            mv.ModelList = (from z in db.Modeller select z).ToList();
            mv.ProductsList = (from x in db.Products.BrandActive(db).OrderByDescending(x => x.ID) where x.B2C == true && x.Vitrinurun == 1 select x).ToList();
            foreach (var item in mv.ProductsList)
            {
                item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);
                ViewBag.stok = item.stokKodu;
            }
            try
            {
                mv.BannerList = db.Banner.AsNoTracking().Select(b => new GioNextB2C.Db.Entities.Concrete.Banner {
                    BannerID = b.BannerID, BannerTitle = b.BannerTitle, BannerUrl = b.BannerUrl, BannerType = b.BannerType,
                    BannerPath = b.BannerPath, MobileImagePath = b.MobileImagePath, ButtonText = b.ButtonText, IsActive = b.IsActive,
                    StartDate = b.StartDate, EndDate = b.EndDate, ThemeName = b.ThemeName, Position = b.Position
                }).ToList();
            }
            catch { mv.BannerList = new List<GioNextB2C.Db.Entities.Concrete.Banner>(); }
            mv.Categories = (from c in db.Categories select c).Distinct().ToList();

            return View(mv);
        }

        public ActionResult marketv2()
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.Google = seo.GgUID;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                string wp = "9" + @seo.Mobile?.Replace(" ", "");
                ViewBag.Mobil = wp;
            }
            try
            {
                mv.BrandingList = db.Branding.AsNoTracking().Select(x => new GioNextB2C.Db.Entities.Concrete.Branding {
                    ID = x.ID, MarkaID = x.MarkaID, MarkaKodu = x.MarkaKodu, MarkaTipi = x.MarkaTipi, MarkaLogo = x.MarkaLogo, Aktif = x.Aktif
                }).ToList();
            }
            catch { mv.BrandingList = new List<GioNextB2C.Db.Entities.Concrete.Branding>(); }
            mv.ModelList = (from z in db.Modeller select z).ToList();
            mv.ProductsList = (from x in db.Products.BrandActive(db).OrderByDescending(x => x.ID) where x.B2C == true select x).ToList();
            foreach (var item in mv.ProductsList)
            {
                item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);
                ViewBag.stok = item.stokKodu;
            }
            try
            {
                mv.BannerList = db.Banner.AsNoTracking().Select(b => new GioNextB2C.Db.Entities.Concrete.Banner {
                    BannerID = b.BannerID, BannerTitle = b.BannerTitle, BannerUrl = b.BannerUrl, BannerType = b.BannerType,
                    BannerPath = b.BannerPath, MobileImagePath = b.MobileImagePath, ButtonText = b.ButtonText, IsActive = b.IsActive,
                    StartDate = b.StartDate, EndDate = b.EndDate, ThemeName = b.ThemeName, Position = b.Position
                }).ToList();
            }
            catch { mv.BannerList = new List<GioNextB2C.Db.Entities.Concrete.Banner>(); }
            mv.Categories = (from c in db.Categories select c).Distinct().ToList();
            return View(mv);
        }

        public ActionResult otov1()
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                string wp = "9" + @seo.Mobile?.Replace(" ", "");
                ViewBag.wp = wp;
            }

            try
            {
                mv.BrandingList = db.Branding.AsNoTracking().Select(x => new GioNextB2C.Db.Entities.Concrete.Branding {
                    ID = x.ID, MarkaID = x.MarkaID, MarkaKodu = x.MarkaKodu, MarkaTipi = x.MarkaTipi, MarkaLogo = x.MarkaLogo, Aktif = x.Aktif
                }).ToList();
            }
            catch { mv.BrandingList = new List<GioNextB2C.Db.Entities.Concrete.Branding>(); }
            mv.ModelList = (from z in db.Modeller select z).ToList();
            mv.ProductsList = (from x in db.Products.BrandActive(db).OrderByDescending(x => x.ID) where x.B2C == true && x.Vitrinurun == 1 select x).ToList();

            try
            {
                mv.BannerList = db.Banner.AsNoTracking().Select(b => new GioNextB2C.Db.Entities.Concrete.Banner {
                    BannerID = b.BannerID, BannerTitle = b.BannerTitle, BannerUrl = b.BannerUrl, BannerType = b.BannerType,
                    BannerPath = b.BannerPath, MobileImagePath = b.MobileImagePath, ButtonText = b.ButtonText, IsActive = b.IsActive,
                    StartDate = b.StartDate, EndDate = b.EndDate, ThemeName = b.ThemeName, Position = b.Position
                }).ToList();
            }
            catch { mv.BannerList = new List<GioNextB2C.Db.Entities.Concrete.Banner>(); }
            mv.Categories = (from c in db.Categories select c).Distinct().ToList();
            return View(mv);
        }

        // Frues cart drawer partial — AJAX ile sadece drawer HTML'i döner (reload'sız qty update)
        [Route("frues-cart-drawer-html")]
        public IActionResult FruesCartDrawerHtml()
        {
            return ViewComponent("FruesCartDrawer");
        }

        // Frues Quickview — ürün özet JSON (modal popup için)
        [Route("quickview/{id}")]
        public JsonResult QuickView(int id)
        {
            var p = db.Products.FirstOrDefault(x => x.ID == id);
            // Görünürlük kontrolü: burada HİÇ kontrol yoktu, yani pasif bir ürünün
            // fiyatı ve sepete ekleme verisi hızlı bakıştan dönüyordu.
            if (p == null || !ProductVisibility.IsVisible(p, db)) return Json(new { success = false });
            var images = _productImagesService.GetByStockCode(p.stokKodu);
            p.ProductImages = images?.ToList();
            string slug(string s) { if (string.IsNullOrEmpty(s)) return ""; return s.Replace(" ","-").Replace("ç","c").Replace("ı","i").Replace("ş","s").Replace("ö","o").Replace("ü","u").Replace("ğ","g").ToLower(); }

            // Yıldız rating — yalnız onaylı yorumlar
            var reviews = db.ProductReview.Where(r => r.ProductId == id && r.IsApproved).ToList();
            int reviewCount = reviews.Count;
            double avgRating = reviewCount > 0 ? reviews.Average(r => r.Rating) : 0;

            return Json(new
            {
                success = true,
                id = p.ID,
                name = string.IsNullOrEmpty(p.StokAciklamaB2C) ? p.stokAciklamasi : p.StokAciklamaB2C,
                // Teklif penceresi ürün kodunu da gösteriyor.
                code = p.stokKodu,
                price = p.B2Csatisfiyati,
                oldPrice = p.satisFiyati1,
                // Fiyatı girilmemiş ürün: modal "₺0" yerine "Fiyat Alınız" göstersin.
                priceOnRequest = p.IsPriceOnRequest(),
                priceText = p.Text(),
                contactUrl = PriceDisplay.ContactUrl(string.IsNullOrEmpty(p.StokAciklamaB2C) ? p.stokAciklamasi : p.StokAciklamaB2C),
                hasDiscount = p.HasDiscount(),
                discountPct = p.DiscountPercent(),
                image = ProductMedia.Find(p),
                description = p.Aciklama ?? "",
                stock = p.StokBakiye,
                detailUrl = "/urun/" + slug(p.stokAciklamasi ?? "") + "/" + p.ID,
                avgRating,
                reviewCount
            });
        }

        // Frues canlı arama önerisi — search bar input event ile çağrılır, kart dropdown render edilir
        [Route("frues-search-suggest")]
        public JsonResult FruesSearchSuggest(string q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Trim().Length < 2)
                return Json(new { items = new object[0] });

            var settings = db.Settings.FirstOrDefault();
            if (settings != null && settings.SearchLiveSuggest == false)
                return Json(new { items = new object[0], disabled = true });

            int limit = settings?.SearchSuggestLimit ?? 8;
            if (limit < 1) limit = 8;
            if (limit > 30) limit = 30;

            var normalized = Helpers.StringHelper.NormalizeForSearch(q).Trim();
            string slug(string s) { if (string.IsNullOrEmpty(s)) return ""; return s.Replace(" ", "-").Replace("ç", "c").Replace("ı", "i").Replace("ş", "s").Replace("ö", "o").Replace("ü", "u").Replace("ğ", "g").ToLower(); }

            var rows = (from p in db.Products.BrandActive(db)
                        where p.B2C &&
                              (p.stokKodu.Contains(normalized) ||
                               p.stokAciklamasi.Contains(normalized) ||
                               p.StokAciklamaB2C.Contains(normalized) ||
                               p.marka.Contains(normalized) ||
                               p.KategoriAdi.Contains(normalized) ||
                               p.KategoriAdi2.Contains(normalized) ||
                               p.KategoriAdi3.Contains(normalized))
                        orderby (p.Vitrinurun ?? 0) descending, p.recdate descending
                        select p).Take(limit).ToList();

            var items = rows.Select(p =>
            {
                p.ProductImages = _productImagesService.GetByStockCode(p.stokKodu)?.ToList();
                var img = ProductMedia.Find(p);
                var name = string.IsNullOrWhiteSpace(p.StokAciklamaB2C) ? p.stokAciklamasi : p.StokAciklamaB2C;
                var category = p.KategoriAdi ?? p.KategoriAdi2 ?? p.KategoriAdi3 ?? "";
                return new
                {
                    id = p.ID,
                    name = name ?? "",
                    code = p.stokKodu ?? "",
                    category = category,
                    brand = p.marka ?? "",
                    image = img,
                    price = p.B2Csatisfiyati,
                    oldPrice = p.satisFiyati1,
                    priceOnRequest = p.IsPriceOnRequest(),
                    priceText = p.Text(),
                    hasDiscount = p.HasDiscount(),
                    url = "/urun/" + slug(name ?? "") + "/" + p.ID
                };
            }).ToList();

            return Json(new { items, query = q });
        }

        // Aktif temayı değiştirir. YALNIZCA admin — daha önce auth'suz ve GET'ti,
        // tarayıcı prefetch'i bile canlı temayı değiştirebiliyordu.
        [AdminAuthorize]
        [HttpPost]
        [Route("set-theme/{code}")]
        public ActionResult SetTheme(string code)
        {
            var s = db.Settings.FirstOrDefault();
            if (s == null) return Content("Settings yok.");
            var p = db.ThemeProfile.FirstOrDefault(t => t.Code == code);
            if (p == null) return Content($"Tema bulunamadı: {code}. Mevcut: " + string.Join(", ", db.ThemeProfile.Select(t => t.Code).Take(20).ToList()));
            s.Theme = code;
            s.ActiveThemeProfileId = p.ThemeProfileId;
            db.SaveChanges();
            Helpers.ThemeHelper.InvalidateCache();
            return Redirect("/");
        }

        // Teşhis ucu — aktif tema bilgisini döner. Admin dışına kapalı.
        [AdminAuthorize]
        [Route("check-theme")]
        public JsonResult CheckTheme()
        {
            try
            {
                var settings = (from i in db.Settings select i).FirstOrDefault();
                if (settings != null)
                {
                    return Json(new { success = true, theme = settings.Theme ?? "null", message = $"Aktif tema: {settings.Theme ?? "null (varsayılan: marketv1)"}" });
                }
                return Json(new { success = false, message = "Settings bulunamadı" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult natrav1()
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.Google = seo.GgUID;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                string wp = "9" + seo.Mobile?.Replace(" ", "");
                ViewBag.Mobil = wp;
                ViewBag.facebookDomainVerification = seo.FacebookDomainVerification;
                ViewBag.FacebooxPixelScript = seo.FacebooxPixelScript;
                ViewBag.FacebooxPixelNonScript = seo.FacebooxPixelNonScript;
            }
            try
            {
                mv.BrandingList = db.Branding.AsNoTracking().Select(x => new GioNextB2C.Db.Entities.Concrete.Branding {
                    ID = x.ID, MarkaID = x.MarkaID, MarkaKodu = x.MarkaKodu, MarkaTipi = x.MarkaTipi, MarkaLogo = x.MarkaLogo, Aktif = x.Aktif
                }).ToList();
            }
            catch { mv.BrandingList = new List<GioNextB2C.Db.Entities.Concrete.Branding>(); }
            mv.ModelList = (from z in db.Modeller select z).ToList();
            mv.ProductsList = (from x in db.Products.BrandActive(db).OrderByDescending(x => x.ID) where x.B2C == true && x.Vitrinurun == 1 select x).ToList();
            foreach (var item in mv.ProductsList)
            {
                item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);
                ViewBag.stok = item.stokKodu;
            }
            try
            {
                mv.BannerList = db.Banner.AsNoTracking().Select(b => new GioNextB2C.Db.Entities.Concrete.Banner {
                    BannerID = b.BannerID, BannerTitle = b.BannerTitle, BannerUrl = b.BannerUrl, BannerType = b.BannerType,
                    BannerPath = b.BannerPath, MobileImagePath = b.MobileImagePath, ButtonText = b.ButtonText, IsActive = b.IsActive,
                    StartDate = b.StartDate, EndDate = b.EndDate, ThemeName = b.ThemeName, Position = b.Position
                }).ToList();
            }
            catch { mv.BannerList = new List<GioNextB2C.Db.Entities.Concrete.Banner>(); }
            mv.Categories = (from c in db.Categories select c).Distinct().ToList();

            return View(mv);
        }

        [Route("moedeller")]
        public JsonResult Modeller(string markaid)
        {
            // seçilen ulkenin id sine eşit olan şehirler seciliyor.
            ProductAddViewsModel mv = new ProductAddViewsModel();
            List<Model> sehirler = db.Modeller.Where(x => x.MarkaKodu == markaid).ToList();

            // şehirler listesini Json olarak gönderiyoruz.
            return Json(sehirler, new JsonSerializerSettings());
        }

        [Route("home/ilceler")]
        public JsonResult Ilceler(int cityId)
        {
            // seçilen ulkenin id sine eşit olan şehirler seciliyor.
            DistrictViewModel mv = new DistrictViewModel();
            List<District> sehirler = db.District.Where(x => x.CityId == cityId).ToList();

            // şehirler listesini Json olarak gönderiyoruz.
            return new JsonResult(sehirler, null);
        }

        [Route("kasalar")]
        public JsonResult Kasalar(string modelId)
        {
            // seçilen ulkenin id sine eşit olan şehirler seciliyor.
            ProductAddViewsModel mv = new ProductAddViewsModel();
            var bas = db.TeknikTip.Where(x => x.ModelKodu == modelId).GroupBy(r => r.KasaTipi).ToList();

            // şehirler listesini Json olarak gönderiyoruz.
            return Json(bas, new JsonSerializerSettings());
        }

        [Route("yil")]
        public JsonResult Yil(string model2id, string kasaid)
        {
            // seçilen ulkenin id sine eşit olan şehirler seciliyor.
            ProductAddViewsModel mv = new ProductAddViewsModel();
            var bas = db.TeknikTip.Where(x => x.ModelKodu == model2id & x.KasaTipi == kasaid).OrderByDescending(c => c.IlkYil).GroupBy(c => c.IlkYil).ToList();
            var bas2 = db.TeknikTip.Where(x => x.ModelKodu == model2id & x.KasaTipi == kasaid).OrderByDescending(c => c.IlkYil).GroupBy(c => c.SonYil).ToList();

            // şehirler listesini Json olarak gönderiyoruz.
            return Json(bas, new JsonSerializerSettings());
        }

        [Route("motor")]
        public JsonResult Motor(string model2id2, string kasaid2, int yilid1)
        {
            // seçilen ulkenin id sine eşit olan şehirler seciliyor.
            ProductAddViewsModel mv = new ProductAddViewsModel();
            var kasa = db.TeknikTip
                .Where(x =>
                    x.ModelKodu == model2id2 &&
                    x.KasaTipi == kasaid2 &&
                    (x.IlkYil >= yilid1 || x.SonYil <= yilid1))
                .GroupBy(r => r.MotorHacmi)
                .ToList();

            // şehirler listesini Json olarak gönderiyoruz.
            return Json(kasa, new JsonSerializerSettings());
        }

        [Route("vites")]
        public JsonResult Vites(string model2id2, string kasaid2, int yilid1, string motorid)
        {
            // seçilen ulkenin id sine eşit olan şehirler seciliyor.
            ProductAddViewsModel mv = new ProductAddViewsModel();
            var kasa = db.TeknikTip
                .Where(x =>
                    x.ModelKodu == model2id2 &&
                    x.KasaTipi == kasaid2 &&
                    x.IlkYil == yilid1 &&
                    x.MotorHacmi == motorid)
                .GroupBy(r => r.Vites)
                .ToList();
            return Json(kasa, new JsonSerializerSettings());
        }

        [Route("yakit")]
        public JsonResult Yakit(string model2id2, string kasaid2, int yilid1, string motorid, string vitesid)
        {
            // seçilen ulkenin id sine eşit olan şehirler seciliyor.
            ProductAddViewsModel mv = new ProductAddViewsModel();
            var kasa = db.TeknikTip
                .Where(x =>
                    x.ModelKodu == model2id2 &&
                    x.KasaTipi == kasaid2 &&
                    x.IlkYil == yilid1 &&
                    x.MotorHacmi == motorid &&
                    x.Vites == vitesid)
                .GroupBy(r => r.Yakit)
                .ToList();
            return Json(kasa, new JsonSerializerSettings());
        }

        [Route("beygir")]
        public JsonResult Beygir(string model2id2, string kasaid2, int yilid1, string motorid, string vitesid, string yakitid)
        {
            // seçilen ulkenin id sine eşit olan şehirler seciliyor.
            ProductAddViewsModel mv = new ProductAddViewsModel();
            var kasa = db.TeknikTip
                .Where(x =>
                    x.ModelKodu == model2id2 &&
                    x.KasaTipi == kasaid2 &&
                    x.IlkYil == yilid1 &&
                    x.MotorHacmi == motorid &&
                    x.Vites == vitesid &&
                    x.Yakit == yakitid)
                .GroupBy(r => r.BeygirGucu)
                .ToList();
            return Json(kasa, new JsonSerializerSettings());
        }

        [Route("home/AdresAjaxPost")]
        [Route("AdresAjaxPost")]
        public ActionResult AdresAjaxPost(int id, string UserName, string UserAddress, string UserEmail, string UserPhone, string UserAddressAciklama)
        {
            UserViewModel vm = new UserViewModel();

            if (id >= 1)
            {
                vm.User = (from i in db.User where i.ID == id select i).FirstOrDefault();

                if (UserName != null) { vm.User.UserName = UserName; }
                if (UserAddress != null) { vm.User.UserAddress = UserAddress; }
                if (UserAddressAciklama != null) { vm.User.UserAddressAciklama = UserAddressAciklama; }
                if (UserEmail != null) { vm.User.UserEmail = UserEmail; }
                if (UserPhone != null) { vm.User.UserPhone = UserPhone; }
                db.SaveChanges();
            }
            return Ok("ok");
        }

        [Route("home/urun/{title=title}/{id}")]
        [Route("urun/{title=title}/{id}")]
        public ActionResult ProductDetail(int id, string title)
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            mv.ProductsList = (from x in db.Products where x.ID == id select x).ToList();

            // Olmayan ürün: aşağıdaki sorgular boş listenin ilk elemanını okuduğu için
            // ArgumentOutOfRangeException atıyor ve sayfa 500 dönüyordu (canlıda
            // /urun/olmayan-urun/999999 → 500, gövde yok). Doğru yanıt 404; markalı
            // hata sayfasını status-code middleware'i basıyor.
            //
            // GÖRÜNMEYEN ürün de 404: kanal bayrağı kapalı ya da markası pasif olan bir
            // ürünün sayfası bugüne kadar sorunsuz açılıyor ve satın alınabiliyordu —
            // listelerde görünmemesi tek başına koruma değil.
            if (mv.ProductsList.Count == 0 || !ProductVisibility.IsVisible(mv.ProductsList[0], db))
            {
                return NotFound();
            }

            // Settings ViewBag — view'larda ihtiyaç var (UcretsizKargo, SEO, vb.)
            var _pdSet = db.Settings.FirstOrDefault();
            ViewBag.UcretsizKargo = _pdSet?.UcretsizKargo ?? 0m;
            ViewBag.seotitle = _pdSet?.Title;
            ViewBag.seoDescription = _pdSet?.Description;
            ViewBag.seoKeyword = _pdSet?.Keyword;
            ViewBag.Mobil = "9" + (_pdSet?.Mobile ?? "").Replace(" ", "");
            ViewBag.calisma = _pdSet?.WorkTime;
            ViewBag.siteadres = _pdSet?.SiteAddress ?? "";
            ViewBag.url = title ?? "";
            ViewBag.Grup = "";
            mv.SettingsList = db.Settings.ToList();

            foreach (var item in mv.ProductsList)
            {
                item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);

                string aciklama = item.StokAciklamaB2C ?? "";
                if (aciklama.Length >= 2)
                {
                    ViewBag.Ad = item.StokAciklamaB2C;
                }
                if (aciklama.Length <= 0)
                {
                    ViewBag.Ad = item.stokAciklamasi;
                }

                ViewBag.pid = item.ID;
                ViewBag.kod = item.stokKodu;
                ViewBag.fiyat = item.B2Csatisfiyati;
                ViewBag.barkod = item.barkod1;
                if (item.KategoriAdi != null)
                {
                    ViewBag.grup = item.KategoriAdi;
                }
                if (item.KategoriAdi == null)
                {
                    ViewBag.grup = "null";
                }
                ViewBag.id = item.ID;
                ViewBag.katid = item.KategoriID;
                ViewBag.resim = _productImagesService.GetByStockCode(item.stokKodu)?.FirstOrDefault()?.ImageUrl;
                ViewBag.urunResmi = ViewBag.resim; // Faz E AI vision butonları için
                ViewBag.urunAdi = ViewBag.Ad;
                ViewBag.marka = item.marka;
                ViewBag.genelaciklama = item.Aciklama;
                ViewBag.satisyap = item.satisYap;
                ViewBag.olcu = item.olcuBirimi1;
                ViewBag.stok = item.StokBakiye;
                ViewBag.B2CMaxMiktar = item.B2CMaxMiktar;
            }

            // Faz C — Varyantları yükle (apparel size / shoe size / furniture)
            ViewBag.Variants = db.ProductVariant
                .Where(v => v.ProductId == id && v.IsActive)
                .OrderBy(v => v.SortOrder)
                .ToList();

            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = (ViewBag.Ad ?? "") as object;
                ViewBag.seoDescription = (ViewBag.genelaciklama ?? "") as object;
                ViewBag.seoKeyword = seo.Keyword ?? "";
                ViewBag.Logo = seo.Logo ?? "";
                ViewBag.Telefon = seo.Phone ?? "";
                ViewBag.Mobil = seo.Mobile ?? "";
                ViewBag.Adres = seo.Address ?? "";
                ViewBag.calisma = seo.WorkTime ?? "";
                ViewBag.mail = seo.Email ?? "";
                ViewBag.Facebook = seo.Facebook ?? "";
                ViewBag.Twitter = seo.Twitter ?? "";
                ViewBag.Instagram = seo.Instagram ?? "";
                ViewBag.Google = seo.GgUID ?? "";
                ViewBag.siteadres = seo.SiteAddress ?? "";
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                string wp = "9" + (seo.Mobile ?? "").Replace(" ", "");
                ViewBag.wp = wp;
            }

            mv.ProductsList2 = (from x in db.Products where x.KategoriID == mv.ProductsList[0].KategoriID && x.ID != mv.ProductsList[0].ID select x).Take(5).ToList();
            foreach (var item in mv.ProductsList2)
            {
                item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);
            }
            string kod = Convert.ToString(ViewBag.kod);

            ViewBag.katurl = "/kategori/" + ReplaceName((string)(ViewBag.grup ?? "")) + "/" + (ViewBag.katid ?? "");
            ViewBag.url = "/urun/" + (title ?? "") + "/" + id;
            ViewBag.WhatsappUrl = "https://api.whatsapp.com/send?phone=" + (ViewBag.Mobil ?? "") + "&text=" + (ViewBag.siteadres ?? "") + (ViewBag.url ?? "");
            return View(mv);
        }

        [HttpPost]
        [Route("urun/{title=title}/{id}")]
        public ActionResult ProductDetail(int id, string title, string model, string marka)
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            mv.ProductsList = (from x in db.Products where x.ID == id select x).ToList();

            // GET karşılığıyla aynı: olmayan ya da görünmeyen ürün 404, 500 değil.
            if (mv.ProductsList.Count == 0 || !ProductVisibility.IsVisible(mv.ProductsList[0], db))
            {
                return NotFound();
            }

            foreach (var item in mv.ProductsList)
            {
                item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);

                string aciklama = item.StokAciklamaB2C;
                if (aciklama != null)
                {
                    ViewBag.Ad = item.StokAciklamaB2C;
                }
                if (aciklama == null)
                {
                    ViewBag.Ad = item.stokAciklamasi;
                }
                ViewBag.pid = item.ID;
                ViewBag.kod = item.stokKodu;
                ViewBag.fiyat = item.B2Csatisfiyati;
                ViewBag.barkod = item.barkod1;
                if (item.KategoriAdi != null)
                {
                    ViewBag.grup = item.KategoriAdi;
                }
                if (item.KategoriAdi == null)
                {
                    ViewBag.grup = "null";
                }
                ViewBag.id = item.ID;
                ViewBag.katid = item.KategoriID;
                ViewBag.resim = _productImagesService.GetByStockCode(item.stokKodu)?.FirstOrDefault()?.ImageUrl;
                ViewBag.marka = item.marka;
                ViewBag.genelaciklama = item.Aciklama;
                ViewBag.satisyap = item.satisYap;
                ViewBag.olcu = item.olcuBirimi1;
                ViewBag.stok = item.StokBakiye;

            }
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = ViewBag.Ad;
                ViewBag.seoDescription = ViewBag.genelaciklama;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.Logo = seo.Logo;
                ViewBag.Telefon = seo.Phone;
                ViewBag.Mobil = seo.Mobile;
                ViewBag.Adres = seo.Address;
                ViewBag.calisma = seo.WorkTime;
                ViewBag.mail = seo.Email;
                ViewBag.Facebook = seo.Facebook;
                ViewBag.Twitter = seo.Twitter;
                ViewBag.Instagram = seo.Instagram;
                ViewBag.Google = seo.GgUID;
                ViewBag.siteadres = seo.SiteAddress;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                string wp = "9" + @seo.Mobile?.Replace(" ", "");
                ViewBag.wp = wp;
            }

            string kod = Convert.ToString(ViewBag.kod);
            ViewBag.katurl = "/kategori/" + ReplaceName(ViewBag.grup) + "/" + ViewBag.katid;
            ViewBag.url = "urun/" + title + "/" + id;
            return View(mv);
        }

        // Frues arama — header search formundan POST gelir; Frues filter sidebar ile CategoryFrues view'ı döner
        [HttpGet]
        [Route("search")]
        public IActionResult FruesSearch(string aranan, int page = 1, string sort = null,
            decimal? priceMin = null, decimal? priceMax = null, string[] brands = null, string[] tags = null, string[] colors = null, int? subcat = null)
        {
            return AllProducts(page, sort, priceMin, priceMax, brands, tags, colors, subcat, searchKeyword: aranan);
        }

        // Tüm Ürünler — kategori filtresiz, Frues filter sidebar ile aynı view (CategoryFrues)
        [HttpGet]
        [Route("urunler")]
        [Route("tum-urunler")]
        public IActionResult AllProducts(int page = 1, string sort = null,
            decimal? priceMin = null, decimal? priceMax = null, string[] brands = null, string[] tags = null, string[] colors = null, int? subcat = null, string searchKeyword = null)
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            var settingsFirst = mv.SettingsList.FirstOrDefault();
            int take = settingsFirst?.SayfadaGoster ?? 24;
            if (take < 1) take = 24;
            if (page <= 0) page = 1;

            // Vitrin görünürlüğü tek yerden: kanal bayrağı + markası pasif olmayan
            // (Helpers/ProductVisibility.cs). /urunler, /search ve marka listeleme
            // hepsi bu sorgudan besleniyor.
            var query = db.Products.Visible(db);
            if (!string.IsNullOrWhiteSpace(searchKeyword))
            {
                var k = Helpers.StringHelper.NormalizeForSearch(searchKeyword).Trim();
                query = query.Where(x =>
                    x.stokKodu.Contains(k) ||
                    x.stokAciklamasi.Contains(k) ||
                    x.StokAciklamaB2C.Contains(k) ||
                    x.marka.Contains(k) ||
                    x.KategoriAdi.Contains(k) ||
                    x.KategoriAdi2.Contains(k) ||
                    x.KategoriAdi3.Contains(k));
            }
            if (subcat.HasValue && subcat.Value > 0)
                query = query.Where(x => x.AnaID == subcat.Value || x.AnaID2 == subcat.Value || x.AnaID3 == subcat.Value || x.AnaID4 == subcat.Value);
            if (priceMin.HasValue) query = query.Where(x => x.B2Csatisfiyati >= priceMin.Value);
            if (priceMax.HasValue && priceMax.Value > 0) query = query.Where(x => x.B2Csatisfiyati <= priceMax.Value);
            if (brands != null && brands.Length > 0) query = query.Where(x => brands.Contains(x.marka));

            switch (sort)
            {
                case "0":
                case "price_asc": query = query.OrderBy(x => x.B2Csatisfiyati); break;
                case "1":
                case "price_desc": query = query.OrderByDescending(x => x.B2Csatisfiyati); break;
                case "newest": query = query.OrderByDescending(x => x.recdate); break;
                default: query = query.OrderByDescending(x => x.Vitrinurun ?? 0).ThenByDescending(x => x.recdate); break;
            }

            int totalItemCount = query.Count();
            mv.ProductsList = query.Skip((page - 1) * take).Take(take).ToList();
            foreach (var item in mv.ProductsList) item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);

            mv.PaginationModel.TotalItemCount = totalItemCount;
            mv.PaginationModel.TotalPageCount = (totalItemCount + take - 1) / take;
            mv.PaginationModel.CurrentPage = page;
            mv.PaginationModel.Sort = sort;
            mv.PaginationModel.CategoryId = "0";
            mv.PaginationModel.CategoryTitle = "Tüm Ürünler";

            mv.Categories = (from c in db.Categories where c.Pr_parent == 0 select c).ToList();
            mv.Categories2 = mv.Categories;
            mv.Categories3 = mv.Categories;
            mv.Categories4 = mv.Categories;
            mv.Categories5 = (from c in db.Categories select c).ToList();
            mv.Categories6 = mv.Categories5;

            // ViewBag — CategoryFrues view'ı bunları okur
            bool isSearch = !string.IsNullOrWhiteSpace(searchKeyword);
            ViewBag.url = isSearch ? "/search?aranan=" + Uri.EscapeDataString(searchKeyword) : "/urunler";
            ViewBag.breaddcumb = isSearch ? ("\"" + searchKeyword + "\" için sonuçlar") : "Tüm Ürünler";
            ViewBag.idc = 0;
            ViewBag.SearchKeyword = searchKeyword;
            ViewBag.seotitle = (isSearch ? "Arama: " + searchKeyword : "Tüm Ürünler") + " — " + (settingsFirst?.Title ?? "");
            ViewBag.CurrentSort = string.IsNullOrWhiteSpace(sort) ? "featured" : sort;
            ViewBag.CurrentPriceMin = priceMin;
            ViewBag.CurrentPriceMax = priceMax;
            ViewBag.CurrentBrands = brands ?? new string[0];
            ViewBag.CurrentTags = tags ?? new string[0];
            ViewBag.CurrentColors = colors ?? new string[0];
            ViewBag.CurrentSubcat = subcat;
            ViewBag.FilterMode = string.IsNullOrWhiteSpace(settingsFirst?.FilterMode) ? "Toggle" : settingsFirst.FilterMode;
            ViewBag.FilterShowCategories = settingsFirst?.FilterShowCategories ?? true;
            ViewBag.FilterShowPrice = settingsFirst?.FilterShowPrice ?? true;
            ViewBag.FilterShowColor = settingsFirst?.FilterShowColor ?? false;
            ViewBag.FilterShowTag = settingsFirst?.FilterShowTag ?? false;
            ViewBag.FilterShowBrand = settingsFirst?.FilterShowBrand ?? true;
            ViewBag.FilterColorCategoryIds = settingsFirst?.FilterColorCategoryIds ?? "";
            ViewBag.FilterSortOptions = string.IsNullOrWhiteSpace(settingsFirst?.FilterSortOptions) ? "featured,price_asc,price_desc,newest" : settingsFirst.FilterSortOptions;

            var baseAll = db.Products.Visible(db);
            ViewBag.AvailableBrands = baseAll.Where(x => !string.IsNullOrEmpty(x.marka)).Select(x => x.marka).Distinct().OrderBy(b => b).Take(50).ToList();
            decimal priceFloor = 0, priceCeil = 0;
            if (baseAll.Any())
            {
                priceFloor = baseAll.Min(x => x.B2Csatisfiyati);
                priceCeil = baseAll.Max(x => x.B2Csatisfiyati);
            }
            ViewBag.PriceFloor = priceFloor;
            ViewBag.PriceCeil = priceCeil;
            // Kenar çubuğu kategori listesi: ana kategoriler + altları.
            // Global sorgu filtresi (Category.ShowOnB2C) zaten mağazada görünmeyenleri eliyor.
            var tumKategoriler = db.Categories.ToList();
            ViewBag.SubCategories = tumKategoriler
                .Where(c => (c.Pr_parent ?? 0) == 0)
                .OrderBy(c => c.Sira ?? 999).ThenBy(c => c.Pr_name)
                .ToList();
            // Alt kategoriler ana kategori kimliğine göre gruplu; liste iki seviyeli çizilecek.
            ViewBag.ChildCategories = tumKategoriler
                .Where(c => (c.Pr_parent ?? 0) != 0)
                .GroupBy(c => c.Pr_parent.Value)
                .ToDictionary(g => g.Key, g => g.OrderBy(c => c.Sira ?? 999).ThenBy(c => c.Pr_name).ToList());
            ViewBag.ColorVisible = false; // tüm ürünler kapsamında renk filtresi kategori bağlamı yok

            return View("CategoryFrues", mv);
        }

        // Slug-only kısayol: /kategori/{slug} → DB'den slug eşleşmesi ile id bulup /kategori/{slug}/{id} adresine 301 yönlendir
        [HttpGet]
        [Route("kategori/{title}")]
        public IActionResult CategoryBySlug(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) return Redirect("/kategoriler");
            string Slugify(string s)
            {
                if (string.IsNullOrEmpty(s)) return "";
                return s.Replace(" ", "-").ToLower()
                    .Replace("ç", "c").Replace("ı", "i").Replace("ş", "s")
                    .Replace("ö", "o").Replace("ü", "u").Replace("ğ", "g")
                    .Replace(",", "-").Replace("'", "-").Replace(".", "-")
                    .Replace("(", "").Replace(")", "").Replace(":", "-").Replace("?", "");
            }
            var slug = title.ToLower();
            var match = db.Categories.AsEnumerable().FirstOrDefault(c => Slugify(c.Pr_name) == slug || (c.Pr_name ?? "").Equals(title, StringComparison.OrdinalIgnoreCase));
            if (match == null)
            {
                ViewBag.NotFoundSlug = title;
                return Redirect("/kategoriler?notfound=" + Uri.EscapeDataString(title));
            }
            return Redirect("/kategori/" + Slugify(match.Pr_name) + "/" + (match.Pr_id ?? match.ID));
        }

        [HttpGet]
        [Route("home/kategori/{title=title}/{id}")]
        // Kategori ürünleri Frues ürün listesinde gösteriliyor. Eski Category
        // görünümü legacy markup'tı ve AllProducts'ın subcat filtresini
        // tekrarlıyordu; ayrıca bu rota NULL int kayıtlarında çöküyordu.
        [Route("kategori/{title=title}/{id}")]
        public IActionResult Category(int id, string title, int page, string marka, string[] model, string sort,
            decimal? priceMin = null, decimal? priceMax = null, string[] brands = null, string[] tags = null, string[] colors = null, int? subcat = null)
        {
            return Redirect("/urunler?subcat=" + id);
        }

        [Route("home/kategori/{title=title}/sirala/{id}")]
        [Route("kategori/{title=title}/sirala/{id}")]
        public IActionResult CategoryGet(int id, string title, int page, string marka, string[] model, string sort)
        {
            return Redirect("/urunler?subcat=" + id + (string.IsNullOrWhiteSpace(sort) ? "" : "&sort=" + Uri.EscapeDataString(sort)));
        }

        // Eski arama rotasının sayfalı biçimi. Gövdesi 85 satır sorgu kuruyor ve sonunda
        // `View(mv)` çağırıyordu — ama `Views/Home/Search.cshtml` hiç yazılmamış, yani bu
        // uç yalnızca HTTP 500 üretebiliyordu (ölçüldü: /ara/1?arama=koltuk → 500).
        // Eski tema layout'u (_view.cshtml) ve MobileHeader hâlâ bu adrese form
        // gönderiyor, o yüzden silmek yerine çalışan aramaya yönlendiriliyor —
        // aşağıdaki /ara aşırı yüklemesinde zaten aynı desen var.
        [Route("ara/{page=1}")]
        [Route("ara2/{page=1}")]
        public ActionResult Search(string stokKodu, string marka, string model, string yakit, string vites, string kasa, string yil, string beygir, string ad, string arama, int page)
        {
            var terim = !string.IsNullOrWhiteSpace(arama) ? arama
                      : !string.IsNullOrWhiteSpace(ad) ? ad
                      : stokKodu;
            var q = string.IsNullOrWhiteSpace(terim) ? "" : "?aranan=" + Uri.EscapeDataString(terim);
            return Redirect("/search" + q);
        }

        [HttpGet]
        [Route("home/ara")]
        // Eski arama rotası. Frues teması aramayı /search (AllProducts) üzerinden
        // yapıyor; buradaki 474 satırlık legacy görünüm hiçbir yerden linklenmiyordu.
        // Eski bağlantılardan gelen trafik Frues aramasına yönlendirilir.
        [Route("ara")]
        public ActionResult Search(string arama, int page, string katid, string markas)
        {
            var q = string.IsNullOrWhiteSpace(arama) ? "" : "?aranan=" + Uri.EscapeDataString(arama);
            return Redirect("/search" + q);
        }

        [Route("kategoriler")]
        public ActionResult Categories()
        {
            CategoryViewsModel mv = new CategoryViewsModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = "Kategoriler -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
            }
            mv.Categories = (from i in db.Categories.OrderByDescending(x => x.ID) select i).ToList();
            return View(mv);
        }

        [Route("markalar")]
        public ActionResult Branding(int page)
        {
            BrandingViewModel mv = new BrandingViewModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = "Markalar -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
            }

            int take = Convert.ToInt32(ViewBag.SayfadaGoster);
            int page1 = page;
            if (page1 <= 0) { page = 1; }
            else { page = page1; }
            int pageSize = Convert.ToInt32(ViewBag.SayfadaGoster);

            // Toplam marka sayısını al
            var totalBrands = db.Branding.Count();
            
            // Sayfalama ile markaları alfabetik sıraya göre çek
            mv.BrandingList = (from x in db.Branding.OrderBy(c => c.MarkaKodu) select x).Skip((page - 1) * pageSize).Take(take).ToList();

            // Toplam sayfa sayısını hesapla
            int PageCount2 = (int)Math.Ceiling(totalBrands / (double)pageSize);
            if (PageCount2 < 1) PageCount2 = 1;

            ViewBag.pagecount = PageCount2;
            ViewBag.page = page;
            ViewBag.saydi = totalBrands;
            return View(mv);

        }

        [Route("marka/{title}/{id}")]
        public ActionResult BrandingList(string title, int id)
        {
            // Marka ürünleri artık Frues ürün listesinde gösteriliyor.
            // Eski BrandingList görünümü 404 satırlık legacy markup'tı ve
            // AllProducts'ın zaten desteklediği brands filtresini tekrarlıyordu.
            var marka = db.Branding.Where(x => x.ID == id).Select(x => x.MarkaKodu).FirstOrDefault();
            if (string.IsNullOrWhiteSpace(marka)) return Redirect("/markalar");
            return Redirect("/urunler?brands=" + Uri.EscapeDataString(marka));
        }

        [HttpPost]
        [Route("marka/load-more")]
        public JsonResult LoadMoreBrandingProducts(int page, string brandName)
        {
            try
            {
                // Settings'ten mobil numarayı al (ViewBag.Mobil formatında)
                var settings = (from i in db.Settings select i).FirstOrDefault();
                var mobilNumber = settings?.Mobile != null ? "9" + settings.Mobile.Replace(" ", "") : "";
                
                int pageSize = ItemsPerPageCount;
                // Vitrin kuralı: bu uçta hiçbir kanal filtresi yoktu, yani pasif ürünler
                // "daha fazla göster" ile listeye giriyordu.
                var query = (from v in db.Products.Visible(db) where v.marka == brandName select v).Skip(page * pageSize).Take(pageSize).ToList();
                
                // Ürün resimlerini yükle
                foreach (var item in query)
                {
                    item.ProductImages = _productImagesService.GetByStockCode(item.stokKodu);
                }
                
                var totalCount = (from v in db.Products.Visible(db) where v.marka == brandName select v).Count();
                var hasMore = (page + 1) * pageSize < totalCount;
                
                // ReplaceName helper fonksiyonu
                string ReplaceName(string name)
                {
                    if (string.IsNullOrEmpty(name)) return "";
                    return name
                        .Replace(" - ", "-")
                        .Replace(" ? ", "-")
                        .Replace(" ? -", "-")
                        .Replace(" ?", "")
                        .Replace(" ", "-")
                        .Replace("?", "")
                        .Replace(":", "-")
                        .ToLower()
                        .Replace("ç", "c")
                        .Replace("ı", "i")
                        .Replace("ş", "s")
                        .Replace("ö", "o")
                        .Replace("ü", "u")
                        .Replace("ğ", "g")
                        .Replace(",", "-")
                        .Replace("'", "-")
                        .Replace(".", "-")
                        .Replace("#", "sharp")
                        .Replace("+", "-")
                        .Replace("(", "")
                        .Replace(")", "")
                        .Replace("/", "%2F");
                }
                
                // Ürünleri HTML formatına çevir
                var productsHtml = new List<string>();
                foreach (var product in query)
                {
                    var imageSrc = ProductMedia.ImageOf(product);

                    var productName = !string.IsNullOrWhiteSpace(product.StokAciklamaB2C) 
                        ? product.StokAciklamaB2C 
                        : product.stokAciklamasi;

                    // B2Csatisfiyati non-nullable decimal — eski "!= null" kontrolü her zaman
                    // true idi ve fiyatsız ürün "₺0" olarak basılıyordu.
                    var price = product.Text();

                    var productUrl = $"/urun/{ReplaceName(product.stokAciklamasi ?? "")}/{product.ID}";

                    // Fiyatı yoksa sepet butonu yerine teklif penceresi — stok tükendiğindeki
                    // desenin aynısı. href korunuyor: JS kapalıysa eski davranışa düşer.
                    var contactUrl = PriceDisplay.ContactUrl(productName);
                    var quoteAttrs =
                        $@" data-quote-open data-mode=""fiyat"" data-product-id=""{product.ID}"" " +
                        $@"data-product-name=""{System.Net.WebUtility.HtmlEncode(productName ?? "")}"" " +
                        $@"data-product-code=""{System.Net.WebUtility.HtmlEncode(product.stokKodu ?? "")}"" " +
                        $@"data-product-image=""{System.Net.WebUtility.HtmlEncode(imageSrc ?? "")}""";
                    var priceRequestButton = $@"<a href=""{contactUrl}""{quoteAttrs} class=""product-card__addtocart-icon stock-out-tooltip"" style=""display: inline-flex; align-items: center; justify-content: center; width: 40px; height: 40px; border-radius: 50%; background-color: #28a745; color: white; text-decoration: none; margin: 0 auto;"" title=""{PriceDisplay.RequestLabel}"" aria-label=""{PriceDisplay.RequestLabel}""><i class=""fa-solid fa-tag"" style=""font-size: 1.2em;""></i></a>";

                    var stockButton = product.IsPriceOnRequest()
                        ? priceRequestButton
                        : product.StokBakiye >= 1
                        ? $@"<button class=""product-card__addtocart-icon"" type=""submit"" aria-label=""Sepete Ekle"">
                                <svg width=""20"" height=""20"">
                                    <circle cx=""7"" cy=""17"" r=""2"" />
                                    <circle cx=""15"" cy=""17"" r=""2"" />
                                    <path d=""M20,4.4V5l-1.8,6.3c-0.1,0.4-0.5,0.7-1,0.7H6.7c-0.4,0-0.8-0.3-1-0.7L3.3,3.9C3.1,3.3,2.6,3,2.1,3H0.4C0.2,3,0,2.8,0,2.6V1.4C0,1.2,0.2,1,0.4,1h2.5c1,0,1.8,0.6,2.1,1.6L5.1,3l2.3,6.8c0,0.1,0.2,0.2,0.3,0.2h8.6c0.1,0,0.3-0.1,0.3-0.2l1.3-4.4C17.9,5.2,17.7,5,17.5,5H9.4C9.2,5,9,4.8,9,4.6V3.4C9,3.2,9.2,3,9.4,3h9.2C19.4,3,20,3.6,20,4.4z"" />
                                </svg>
                            </button>
                            <button class=""product-card__addtocart-full"" type=""submit"">Sepete Ekle</button>"
                        : $@"<a href=""https://api.whatsapp.com/send?phone={mobilNumber}"" target=""_blank"" class=""product-card__addtocart-icon stock-out-tooltip""{quoteAttrs.Replace(@"data-mode=""fiyat""", @"data-mode=""stok""")} style=""display: inline-flex; align-items: center; justify-content: center; width: 40px; height: 40px; border-radius: 50%; background-color: #28a745; color: white; text-decoration: none; transition: background-color 0.3s; margin: 0 auto;"" onmouseover=""this.style.backgroundColor='#000';"" onmouseout=""this.style.backgroundColor='#28a745';"" data-toggle=""tooltip"" data-placement=""top"" data-trigger=""hover"" data-html=""true"" title=""<div style='text-align:center;'><i class='fas fa-exclamation-circle' style='color:#dc3545; margin-right:5px;'></i><strong>Stok Tükendi</strong><br/><small style='color:#6c757d;'>İletişime geçmek için tıklayın</small></div>"" aria-label=""Stok Tükendi - İletişime Geç""><i class=""fab fa-whatsapp"" style=""font-size: 1.4em;""></i></a>";
                    
                    productsHtml.Add($@"
                        <div class=""products-list__item"">
                            <div class=""product-card"">
                                <div class=""product-card__actions-list""></div>
                                <div class=""product-card__image"">
                                    <a href=""{productUrl}"">
                                        <img src=""{imageSrc}"" alt=""{productName}"" onerror=""this.src='/Content/assets-frontend/images/image-not-available.png'"">
                                    </a>
                                    <div class=""status-badge status-badge--style--success product-card__fit status-badge--has-icon status-badge--has-text"">
                                        <div class=""status-badge__body"">
                                            <div class=""status-badge__icon"">
                                                <svg width=""13"" height=""13"">
                                                    <path d=""M12,4.4L5.5,11L1,6.5l1.4-1.4l3.1,3.1L10.6,3L12,4.4z"" />
                                                </svg>
                                            </div>
                                            <div class=""status-badge__text"">Model:</div>
                                        </div>
                                    </div>
                                </div>
                                <div class=""product-card__info"">
                                    <div class=""product-card__meta""><span class=""product-card__meta-title"">SKU:</span> {product.stokKodu}</div>
                                    <div class=""product-card__name"">
                                        <div>
                                            <div class=""product-card__badges"">
                                                {(product.Vitrinurun == 1 ? "<div class=\"tag-badge tag-badge--hot\">Öne Çıkan</div>" : "")}
                                            </div>
                                            <a href=""{productUrl}"">{productName}</a>
                                        </div>
                                    </div>
                                    <div class=""product-card__features"">
                                        <ul>
                                            <li>Marka:{product.marka}</li>
                                            <li>Kategori:{product.grup}</li>
                                        </ul>
                                    </div>
                                </div>
                                <div class=""product-card__footer"">
                                    <div class=""product-card__prices"">
                                        <div class=""product-card__price product-card__price--current"">{price}</div>
                                    </div>
                                    <form asp-action=""Add"" method=""post"" action=""/BasketAdd"">
                                        <input type=""hidden"" name=""productId"" value=""{product.ID}"" />
                                        <input type=""hidden"" name=""Quantity"" value=""1"" />
                                        {stockButton}
                                    </form>
                                </div>
                            </div>
                        </div>");
                }
                
                return Json(new { 
                    success = true, 
                    html = string.Join("", productsHtml), 
                    hasMore = hasMore,
                    totalCount = totalCount
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [Route("hakkimizda")]
        public ActionResult About()
        {
            SettingsViewModel vm = new SettingsViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Hakkımızda -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
            }
            vm.PageList = (from i in db.Page where i.PageID == 1 select i).ToList();
            return View(vm);
        }

        [Route("iletisim")]
        public ActionResult Contact()
        {
            SettingsViewModel vm = new SettingsViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "İletişim -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
                ViewBag.Telefon = seo.Phone;
                ViewBag.Mobil = seo.Mobile;
                ViewBag.mail = seo.Email;
            }
            return View(vm);
        }

        /// <summary>
        /// İletişim formu. Form'un action/method'u hiç yoktu, bu yüzden mesaj
        /// gönderimi çalışmıyordu; mevcut SupportMessage altyapısına bağlandı.
        /// </summary>
        [HttpPost]
        [Route("iletisim")]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(string ContactName, string ContactEmail, string ContactSubject, string ContactBody)
        {
            if (string.IsNullOrWhiteSpace(ContactName) || string.IsNullOrWhiteSpace(ContactBody))
            {
                TempData["ContactError"] = "Lütfen adınızı ve mesajınızı yazın.";
                return RedirectToAction("Contact");
            }

            try
            {
                var meta = System.Text.Json.JsonSerializer.Serialize(new
                {
                    name = ContactName,
                    email = ContactEmail,
                    subject = ContactSubject
                });
                int? userId = null;
                if (int.TryParse(HttpContext.Session.GetString("userid"), out var uid)) userId = uid;

                db.SupportMessage.Add(new GioNextB2C.Db.Entities.Concrete.SupportMessage
                {
                    ThreadId = Guid.NewGuid().ToString("N"),
                    CustomerUserId = userId,
                    Sender = "customer",
                    Body = ContactBody,
                    IsRead = false,
                    CreatedAt = DateTime.Now,
                    MetaJson = meta
                });
                db.SaveChanges();
                TempData["ContactOk"] = "Mesajınız bize ulaştı. En kısa sürede dönüş yapacağız.";
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Contact] " + ex.Message);
                TempData["ContactError"] = "Mesaj gönderilemedi, lütfen daha sonra tekrar deneyin.";
            }

            return RedirectToAction("Contact");
        }

        [Route("home/tesekkurler")]
        public ActionResult ThankYou()
        {
            SettingsViewModel vm = new SettingsViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Teşekkürler -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
            }

            return View(vm);
        }

        [Route("home/paymentsuccess/{userId}/{orderNumber}")]
        public ActionResult PaymentSuccess(int userId, string orderNumber)
        {
            Basket basket = new Basket();
            basket.Basketlines = _basketLineService.GetAll(x => x.OrderNumber == orderNumber && x.UserId == userId);
            foreach (var item in basket.Basketlines)
            {
                item.ProductsBasket = _productService.GetByID(item.ProductId);
            }

            var controlid = userId;

            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            {
                Basket = basket
            };
            _basketSessionService.SetBasket(basket);

            string apikey = null;
            string secretkey = null; ;
            Random rand4 = new Random();
            int number4 = rand4.Next(0, 1000);
            Random rand5 = new Random();
            int number5 = rand5.Next(1001, 50000);
            Random rand6 = new Random();
            int number6 = rand6.Next(500, 100000);
            var dnid = number4 + number5;
            var ay = DateTime.Now.Month;
            int ay2 = ay;
            int cikar = Convert.ToInt32(DateTime.Now.Day) - 1;
            var tarih2 = DateTime.Now.Day + "-" + ay2 + "-" + DateTime.Now.Year;
            var tarih = Convert.ToString(tarih2);
            DateTime dt = DateTime.Now;
            var tarih3 = dt.ToString("yyyy-MM-dd HH:mm:ss");
            var ip = HttpContext.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress?.ToString();

            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                ViewBag.seotitle = "Ödeme -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                apikey = seo.ApiKey;
                secretkey = seo.SecretKey;
                ViewBag.SiteAdi = seo.SiteAddress;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
                ViewBag.AltLimit = seo.AALimit;
            }

            OrderViewModel vm = new OrderViewModel();

            cartSummary.UserList = (from users in db.User where users.ID == controlid select users).ToList();
            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            cartSummary.UserList = (from users in db.User where users.ID == controlid select users).ToList();
            foreach (var cek in cartSummary.UserList)
            {
                ViewBag.name = cek.UserName;
                ViewBag.email = cek.UserEmail;
                ViewBag.phone = cek.UserPhone;
                ViewBag.ordernumber = cek.ID + "NS" + number6;
                ViewBag.il = cek.UserILId;
                ViewBag.postcode = cek.UserPostCode;
                ViewBag.tc = cek.TC;
                ViewBag.adress = cek.UserAddress;
                ViewBag.usid = cek.ID;

            }
            var sepeid = ViewBag.usid;
            cartSummary.UserList = (from users in db.User where users.ID == controlid select users).ToList();
            foreach (var cek in cartSummary.UserList)
            {
                ViewBag.ordernumber = cek.ID + "NS" + number6;
                ViewBag.usid = cek.ID;
            }
            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            foreach (var kargo in cartSummary.KargoLsit)
            {
                ViewBag.KargoFiyat = kargo.KargoFiyat;
            }

            decimal ucretsizkargo = Convert.ToDecimal(ViewBag.UcretsizKargo);
            decimal kargogoster = decimal.Zero;
            if (ucretsizkargo <= cartSummary.Basket.Total)
            {
                kargogoster = decimal.Zero;
            }
            if (Convert.ToDecimal(ucretsizkargo) > cartSummary.Basket.Total)
            {
                kargogoster = Convert.ToDecimal(ViewBag.KargoFiyat);
            }
            decimal kargofiyat = kargogoster;
            cartSummary.UserList = (from u in db.User where u.ID == controlid select u).ToList();
            cartSummary.DistrictList = (from d in db.District select d).ToList();
            var fiyatc2 = cartSummary.Basket.Total + kargofiyat;

            OrderH orderH = new OrderH();
            orderH.BelgeNo = "0";
            orderH.RecDate = DateTime.Now;
            orderH.EvrakNo = "0";
            orderH.BelgeTuru = "0";
            orderH.Total = fiyatc2;
            orderH.KargoBedel = kargofiyat;
            orderH.KapidaOdemeBedel = decimal.Zero;
            orderH.OrderNumber = ViewBag.ordernumber;
            orderH.Status = 1;
            orderH.NatraStatus = 0;
            db.OrderH.Add(orderH);
            db.SaveChanges();

            string controlnumber = Convert.ToString(ViewBag.ordernumber);
            var ceks = (from carts in cartSummary.Basket.Basketlines select carts).ToList();
            int count = 0;
            foreach (var item2 in cartSummary.Basket.Basketlines)
            {
                count++;
                var dfiyat = item2.ProductsBasket.B2Csatisfiyati;

                Order order = new Order();
                order.ProductID = item2.ProductsBasket.ID;
                order.Quantiy = item2.Quantity;
                order.Price = dfiyat;
                order.UserID = controlid;
                order.AddedDate = DateTime.Now;
                order.OrderNumber = ViewBag.ordernumber;
                order.PaymentType = 1;
                order.Kargo = kargofiyat;
                order.Status = 1;
                order.OrderHId = orderH.Id;
                order.EkBedel = decimal.Zero;
                order.Ip = ip;
                order.ProductVariantId = item2.ProductVariantId;
                order.VariantSummary = item2.VariantSummary;

                db.Order.Add(order);
                db.SaveChanges();
            }

            var basket2 = _basketSessionService.GetBasket();
            _basketService.BosaltToBasket(basket2);
            _basketSessionService.SetBasket(basket2);
            return RedirectToAction("Tesekkurler", "");
        }

        [Route("gizlilik-politikasi")]
        public ActionResult Gizlilik()
        {
            SettingsViewModel vm = new SettingsViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Gizlilik Politikası -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
            }
            vm.PageList = (from i in db.Page where i.PageID == 2 select i).ToList();
            return View(vm);
        }

        [Route("satis-sözlesmesi")]
        public ActionResult Satis()
        {
            SettingsViewModel vm = new SettingsViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Mesafeli SAtış Sözleşmesi -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
            }
            vm.PageList = (from i in db.Page where i.PageID == 3 select i).ToList();
            return View(vm);
        }

        [Route("teslimat-iade")]
        public ActionResult Teslimat()
        {
            SettingsViewModel vm = new SettingsViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Teslimat ve İade -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
            }

            vm.PageList = (from i in db.Page where i.PageID == 4 select i).ToList();
            return View(vm);
        }

        [Route("misyon-vizyon")]
        public ActionResult MisyonVizyon()
        {
            SettingsViewModel vm = new SettingsViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Misyon ve Vizyon-" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
            }

            vm.PageList = (from i in db.Page where i.PageID == 5 select i).ToList();
            return View(vm);
        }

        [Route("home/arama")]
        public JsonResult SearchAjax(string arama, string brand)
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            List<Products> urunler = new List<Products>();
            IQueryable<Alternatif> oemAlternatives = new List<Alternatif>().AsQueryable();
            IQueryable<Alternatif> alternatives = new List<Alternatif>().AsQueryable();

            if (arama == null)
            {
                arama = string.Empty;
            }
            if (brand == null)
            {
                brand = string.Empty;
            }

            arama = Helpers.StringHelper.ReplaceTrToEn(arama);
            List<string> keys = arama.Split(" ").ToList();

            var query = db.Products.AsQueryable();

            var predicate = PredicateBuilder.New<Products>(x => true);
            foreach (string key in keys)
            {
                var searchKeywordMapItems = _searchKeywordMapService.GetAll(x => x.SearchKeywordValue == key).GroupBy(x => x.SearchKeywordKey).Select(x => x.Key);
                if (searchKeywordMapItems.Any())
                {
                    foreach (var keyItem in searchKeywordMapItems)
                    {
                        string keyItemReplaceTrToEn = Helpers.StringHelper.ReplaceTrToEn(keyItem);
                        predicate = predicate.And(x => x.StokAciklamaB2CEn.Contains(keyItemReplaceTrToEn) || x.stokKodu.Contains(keyItemReplaceTrToEn));
                    }
                }
                else
                {
                    predicate = predicate.And(x => x.StokAciklamaB2CEn.Contains(key) || x.stokKodu.Contains(key));
                }
            }

            query = query.Where(predicate);

            if (string.IsNullOrEmpty(brand) == false)
            {
                query = query.Where(x => db.Alternatif.Where(y => y.Marka == brand).Any(y => y.StokKodu == x.stokKodu));
            }

            //TODO açılacak
            //if (keys.Count() == 1)
            //{
            //    oemAlternatives = db.Alternatif.Where(x => x.OEMNo.Contains(keys[0]));
            //}
            //TODO açılacak

            var items = query.Take(40).ToList();

            //TODO açılacak
            //alternatives = db.Alternatif.Where(x => items.Any(y => y.stokKodu == x.StokKodu));

            //var xx = from asd in db.Products
            //         join asd2 in alternatives on asd.stokKodu equals asd2.AlternatifStokKodu
            //         select asd;

            //items.AddRange(xx.ToList());
            //  items.AddRange(db.Products.Where(x => oemAlternatives.Any(y => y.AlternatifStokKodu == x.stokKodu)));
            //TODO açılacak

            return Json(items.Select(x =>
            {
                x.ProductImages = _productImagesService.GetByStockCode(x.stokKodu)?.ToList();
                return new
                {
                    x.Aciklama,
                    x.B2Csatisfiyati,
                    x.stokKodu,
                    x.marka,
                    StokAciklamaB2C = x.StokAciklamaB2C.Replace("/", "%2F"),
                    ImageUrl = ProductMedia.Find(x),
                    PriceOnRequest = x.IsPriceOnRequest(),
                    PriceText = x.Text(),
                    x.ID
                };
            }), new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = null });
        }

        [Route("home/arama2")]
        public JsonResult SearchAjax2(string arama)
        {
            ProductAddViewsModel mv = new ProductAddViewsModel();
            List<Products> urunler = new List<Products>();

            if (arama != null & arama.Length >= 2)
            {
                var normalizedArama = Helpers.StringHelper.NormalizeForSearch(arama);
                arama = normalizedArama;

                if (arama == null)
                {
                    urunler = (from z in db.Products where z.StokAciklamaB2C == "Arama İstedeğiniz Ürün Adınız Giriniz" select z).ToList();
                }
                var aramakontrol = arama.Trim();
                ViewBag.arama = arama;

                string[] parcala = aramakontrol.Split(' ');

                if (parcala.Count() == 2)
                {
                    ViewBag.arama = arama;

                    if (parcala.Count() == 2)
                    {
                        ViewBag.arama = arama;
                        string bas = parcala[0];
                        string bas2 = parcala[1];
                        string bascevir = bas;
                        string bascevir2 = bas2;
                        urunler = (from z in db.Products
                                   where z.stokKodu.Contains(arama) ||
                                   z.stokAciklamasi.Contains(arama) ||
                                   z.StokAciklamaB2C.Contains(bas) && z.StokAciklamaB2C.Contains(bas2) ||
                                   z.marka.Contains(arama) ||
                                   z.KategoriAdi.Contains(arama) ||
                                   z.KategoriAdi.Contains(arama) ||
                                   z.KategoriAdi2.Contains(arama) ||
                                   z.KategoriAdi2.Contains(arama) ||
                                   z.KategoriAdi3.Contains(arama) ||
                                   z.KategoriAdi3.Contains(arama)
                                   select z).Take(15).OrderBy(z => z.stokAciklamasi).ThenBy(z => z.StokAciklamaB2C).ToList();
                    }

                    if (parcala.Count() > 2)
                    {
                        ViewBag.arama = arama;

                        string bas = parcala[0];
                        string bas2 = parcala[1];
                        string bas3 = parcala[2];
                        string bascevir = bas;
                        string bascevir2 = bas2;
                        string bascevir3 = bas3;
                        urunler = (from z in db.Products
                                   where z.stokKodu.Contains(arama) ||
                                   z.stokAciklamasi.Contains(arama) ||
                                   z.StokAciklamaB2C.Contains(bas) && z.StokAciklamaB2C.Contains(bas2) ||
                                   z.StokAciklamaB2C.Contains(bas3) ||
                                   z.marka.Contains(arama) ||
                                   z.KategoriAdi.Contains(arama) ||
                                   z.KategoriAdi2.Contains(arama) ||
                                   z.KategoriAdi2.Contains(bas2) ||
                                   z.KategoriAdi3.Contains(arama)
                                   select z).Take(15).OrderBy(z => z.stokAciklamasi).ThenBy(z => z.StokAciklamaB2C).ToList();
                    }
                }

                if (parcala.Count() <= 1)
                {
                    ViewBag.arama = arama;
                    urunler = (from z in db.Products
                               where z.stokKodu.Contains(arama) ||
                               z.stokAciklamasi.Contains(arama) ||
                               z.marka.Contains(arama) ||
                               z.KategoriAdi.Contains(arama) ||
                               z.KategoriAdi2.Contains(arama) ||
                               z.KategoriAdi3.Contains(arama) ||
                               z.KategoriAdi.Contains(arama) ||
                               z.KategoriAdi2.Contains(arama) ||
                               z.KategoriAdi3.Contains(arama) ||
                               z.StokAciklamaB2C.Contains(arama) ||
                               z.StokAciklamaB2C.Contains(arama)
                               select z).Take(15).OrderBy(z => z.stokAciklamasi).ThenBy(z => z.StokAciklamaB2C).ToList();
                }
            }
            return Json(urunler, new JsonSerializerSettings());
        }

        [Route("home/kategoriara")]
        public JsonResult KategoriAra(string arama)
        {
            var bul = arama.Contains("I");
            var bul4 = arama.Contains("İ");
            var bul2 = arama.Contains("ğ");
            var bul5 = arama.Contains("Ğ");
            var bul3 = arama.Contains("i");
            var bulg = arama.Contains("g");
            var bulG = arama.Contains("G");
            var buls = arama.Contains("s");
            var bulS = arama.Contains("S");
            var buls1 = arama.Contains("ş");
            var bulS1 = arama.Contains("Ş");
            var bulu1 = arama.Contains("ü");
            var bulU1 = arama.Contains("Ü");
            var bulU = arama.Contains("U");
            var bulu = arama.Contains("u");
            var bulC1 = arama.Contains("Ç");
            var bulc1 = arama.Contains("ç");
            var bulC = arama.Contains("C");
            var bulc = arama.Contains("c");

            string kontrol = arama;
            string kontrol2 = arama;
            string kontrol3 = arama;
            string kontrol5 = arama;
            string kontrol51 = arama;
            string kontrol7 = arama;
            string kontrol8 = arama;
            string kontrol6 = arama;
            string kontrols = arama;
            string kontrolS = arama;
            string kontrols1 = arama;
            string kontrolS1 = arama;
            string kontrolu = arama;
            string kontrolU = arama;
            string kontrolu1 = arama;
            string kontrolU1 = arama;
            string kontrolc = arama;
            string kontrolC = arama;
            string kontrolc1 = arama;
            string kontrolC1 = arama;
            string kontrolg = arama;
            string kontrolG = arama;
            string kontrolIG = arama;
            string kontrolIS = arama;
            string kontrolIS1 = arama;
            string kontrolIU = arama;
            string kontrolIU1 = arama;
            string kontrolIC = arama;
            string kontrolIC1 = arama;
            string kontrolIGS = arama;
            string kontrolIGS1 = arama;
            string kontrolIGU = arama;
            string kontrolIGU1 = arama;
            string kontrolIGC = arama;
            string kontrolSU = arama;
            string kontrolSU1 = arama;
            string kontrolSC = arama;
            string kontrolSC1 = arama;
            string kontrolSG = arama;
            string kontrolSG1 = arama;
            string kontrolS1U = arama;
            string kontrolS1U1 = arama;
            string kontrolS1C = arama;
            string kontrolS1C1 = arama;
            string kontrolS1G = arama;
            string kontrolS1G1 = arama;
            string kontrolCG = arama;
            string kontrolCG1 = arama;
            string kontrolC1G1 = arama;

            if (bul == true)
            {
                kontrol = arama.Replace("I", "İ");
            }
            if (bul == false)
            {
                kontrol = arama;
            }
            if (bul2 == true)
            {
                kontrol2 = arama.Replace("ğ", "g");
            }
            if (bul2 == false)
            {
                kontrol2 = arama;
            }
            if (bul3 == true)
            {
                kontrol3 = arama.Replace("ğ", "g");
            }
            if (bul3 == false)
            {
                kontrol3 = arama;
            }
            if (bul4 == true)
            {
                kontrol7 = arama.Replace("İ", "I");
            }
            if (bul4 == false)
            {
                kontrol7 = arama;
            }
            if (bul5 == true)
            {
                kontrol8 = arama.Replace("Ğ", "G");
            }
            if (bulg == true)
            {
                kontrolg = arama.Replace("g", "ğ");
            }
            if (bulG == true)
            {
                kontrolG = arama.Replace("G", "Ğ");
            }
            if (buls == true)
            {
                kontrols = arama.Replace("s", "ş");
            }
            if (buls1 == true)
            {
                kontrols1 = arama.Replace("ş", "s");
            }
            if (bulS == true)
            {
                kontrolS = arama.Replace("S", "Ş");
            }
            if (bulS1 == true)
            {
                kontrolS1 = arama.Replace("Ş", "S");
            }
            if (bulU == true)
            {
                kontrolU = arama.Replace("U", "Ü");
            }
            if (bulU1 == true)
            {
                kontrolU1 = arama.Replace("Ü", "U");
            }
            if (bulu == true)
            {
                kontrolu = arama.Replace("U", "ü");
            }
            if (bulu1 == true)
            {
                kontrolu1 = arama.Replace("ü", "u");
            }
            if (bulc == true)
            {
                kontrolc = arama.Replace("c", "ç");
            }
            if (bulc1 == true)
            {
                kontrolc1 = arama.Replace("ç", "c");
            }
            if (bulC == true)
            {
                kontrolC = arama.Replace("C", "Ç");
            }
            if (bulC1 == true)
            {
                kontrolC1 = arama.Replace("Ç", "C");
            }
            if (bul2 == true & bul3 == true)
            {
                kontrol6 = arama.Replace("ğ", "g").Replace("i", "ı");
            }
            if (bul2 == true & bul3 == true)
            {
                kontrol6 = arama.Replace("ğ", "g").Replace("i", "ı");
            }
            if (bul == true & bulG == true)
            {
                kontrolIG = arama.Replace("I", "İ").Replace("G", "Ğ");
            }
            if (bul == true & bulS == true)
            {
                kontrolIS = arama.Replace("I", "İ").Replace("S", "Ş");
            }
            if (bul == true & bulS1 == true)
            {
                kontrolIS1 = arama.Replace("I", "İ").Replace("Ş", "S");
            }
            if (bul == true & bulU == true)
            {
                kontrolIU = arama.Replace("I", "İ").Replace("U", "Ü");
            }
            if (bul == true & bulU1 == true)
            {
                kontrolIU1 = arama.Replace("I", "İ").Replace("Ü", "U");
            }
            if (bul == true & bulC == true)
            {
                kontrolIC = arama.Replace("I", "İ").Replace("C", "Ç");
            }
            if (bul == true & bulC1 == true)
            {
                kontrolIC1 = arama.Replace("I", "İ").Replace("Ç", "C");
            }
            if (bulS1 == true & bulG == true)
            {
                kontrolS1G = arama.Replace("S", "Ş").Replace("G", "Ğ");
            }
            if (bulS1 == true & bulG == true)
            {
                kontrolS1G1 = arama.Replace("Ş", "S").Replace("Ğ", "Ğ");
            }
            if (bulS1 == true & bulC == true)
            {
                kontrolS1C = arama.Replace("Ş", "S").Replace("C", "Ç");
            }
            if (bulS1 == true & bulC1 == true)
            {
                kontrolS1C1 = arama.Replace("Ş", "S").Replace("Ç", "C");
            }
            if (bulS1 == true & bulU == true)
            {
                kontrolS1U = arama.Replace("Ş", "S").Replace("U", "Ü");
            }
            if (bulS1 == true & bulU1 == true)
            {
                kontrolS1U1 = arama.Replace("Ş", "S").Replace("Ü", "U");
            }
            if (bulS == true & bulG == true)
            {
                kontrolSG1 = arama.Replace("S", "Ş").Replace("Ğ", "Ğ");
            }
            if (bulS == true & bulC == true)
            {
                kontrolSC = arama.Replace("S", "Ş").Replace("C", "Ç");
            }
            if (bulS == true & bulC1 == true)
            {
                kontrolSC1 = arama.Replace("S", "Ş").Replace("Ç", "C");
            }
            if (bulS == true & bulU == true)
            {
                kontrolSU = arama.Replace("S", "Ş").Replace("U", "Ü");
            }
            if (bulS == true & bulU1 == true)
            {
                kontrolSU1 = arama.Replace("S", "Ş").Replace("Ü", "U");
            }
            if (bulC == true & bul5 == true)
            {
                kontrolCG = arama.Replace("C", "Ç").Replace("G", "Ğ");
            }
            if (bulC == true & bul5 == true)
            {
                kontrolCG1 = arama.Replace("C", "Ç").Replace("Ğ", "G");
            }
            if (bulC1 == true & bul5 == true)
            {
                kontrolC1G1 = arama.Replace("Ç", "C").Replace("Ğ", "G");
            }
            if (bulU == true & bulG == true)
            {
                kontrolSG = arama.Replace("U", "Ü").Replace("G", "Ğ");
            }
            if (bulU1 == true & bulG == true)
            {
                kontrolSG = arama.Replace("Ü", "U").Replace("G", "Ğ");
            }
            if (bul == true & bul5 == true & bulS == true)
            {
                kontrolIGS = arama.Replace("C", "Ç").Replace("G", "Ğ").Replace("S", "Ş");
            }
            if (bul == true & bul5 == true & bulS1 == true)
            {
                kontrolIGS1 = arama.Replace("C", "Ç").Replace("G", "Ğ").Replace("Ş", "S");
            }
            if (bul == true & bul5 == true & bulU == true)
            {
                kontrolIGU = arama.Replace("C", "Ç").Replace("G", "Ğ").Replace("U", "Ü");
            }
            if (bul == true & bul5 == true & bulU1 == true)
            {
                kontrolIGU1 = arama.Replace("C", "Ç").Replace("G", "Ğ").Replace("Ü", "U");
            }
            if (bul == true & bul5 == true & bulC == true)
            {
                kontrolIGC = arama.Replace("C", "Ç").Replace("G", "Ğ").Replace("C", "Ç");
            }
            if (bul == true & bul5 == true & bulC1 == true)
            {
                kontrolIGC = arama.Replace("C", "Ç").Replace("G", "Ğ").Replace("Ç", "C");
            }

            // seçilen ulkenin id sine eşit olan şehirler seciliyor.
            CategoryViewsModel mv = new CategoryViewsModel();
            // şehirler listesini Json olarak gönderiyoruz.
            List<Category> kategoriler = (from i in db.Categories
                                          where i.Pr_name.Contains(arama) ||
                                          i.Pr_name.Contains(kontrol) ||
                                          i.Pr_name.Contains(kontrol2) ||
                                          i.Pr_name.Contains(kontrol3) ||
                                          i.Pr_name.Contains(kontrol5) ||
                                          i.Pr_name.Contains(kontrol7) ||
                                          i.Pr_name.Contains(kontrol8) ||
                                          i.Pr_name.Contains(kontrol6) ||
                                          i.Pr_name.Contains(kontrols) ||
                                          i.Pr_name.Contains(kontrolS) ||
                                          i.Pr_name.Contains(kontrols1) ||
                                          i.Pr_name.Contains(kontrolS1) ||
                                          i.Pr_name.Contains(kontrolu) ||
                                          i.Pr_name.Contains(kontrolU) ||
                                          i.Pr_name.Contains(kontrolu1) ||
                                          i.Pr_name.Contains(kontrolU1) ||
                                          i.Pr_name.Contains(kontrolc) ||
                                          i.Pr_name.Contains(kontrolC) ||
                                          i.Pr_name.Contains(kontrolc1) ||
                                          i.Pr_name.Contains(kontrolC1) ||
                                          i.Pr_name.Contains(kontrolg) ||
                                          i.Pr_name.Contains(kontrolG) ||
                                          i.Pr_name.Contains(kontrolIG) ||
                                          i.Pr_name.Contains(kontrolIS) ||
                                          i.Pr_name.Contains(kontrolIS1) ||
                                          i.Pr_name.Contains(kontrolIU) ||
                                          i.Pr_name.Contains(kontrolIU1) ||
                                          i.Pr_name.Contains(kontrolIC) ||
                                          i.Pr_name.Contains(kontrolIC1) ||
                                          i.Pr_name.Contains(kontrolIGS) ||
                                          i.Pr_name.Contains(kontrolIGS1) ||
                                          i.Pr_name.Contains(kontrolIGU) ||
                                          i.Pr_name.Contains(kontrolIGU1) ||
                                          i.Pr_name.Contains(kontrolIGC) ||
                                          i.Pr_name.Contains(kontrolSU) ||
                                          i.Pr_name.Contains(kontrolSU1) ||
                                          i.Pr_name.Contains(kontrolSC) ||
                                          i.Pr_name.Contains(kontrolSC1) ||
                                          i.Pr_name.Contains(kontrolSG) ||
                                          i.Pr_name.Contains(kontrolSG1) ||
                                          i.Pr_name.Contains(kontrolS1U) ||
                                          i.Pr_name.Contains(kontrolS1U1) |
                                          i.Pr_name.Contains(kontrolS1C) ||
                                          i.Pr_name.Contains(kontrolS1C1) ||
                                          i.Pr_name.Contains(kontrolS1G) ||
                                          i.Pr_name.Contains(kontrolS1G1) ||
                                          i.Pr_name.Contains(kontrolCG) ||
                                          i.Pr_name.Contains(kontrolCG1) ||
                                          i.Pr_name.Contains(kontrolC1G1)
                                          select i).ToList();

            return new JsonResult(kategoriler);
        }

        /// <summary>
        /// Hata / bulunamadı sayfası.
        ///
        /// Startup <c>UseExceptionHandler("/Home/Error")</c> diyordu ama bu action ve
        /// view hiç yazılmamıştı; üstüne <c>UseStatusCodePagesWithReExecute</c> da
        /// yoktu. Olmayan bir ürün adresi bu yüzden HTTP 500 ve sıfır bayt gövde
        /// döndürüyordu (canlıda ölçüldü) — header'sız, footer'sız boş bir sayfa.
        ///
        /// Durum kodu iki yoldan gelir: status-code middleware'i sorgu dizesiyle
        /// (<c>?code=404</c>), yakalanan istisnalar ise kodsuz — o durumda 500.
        /// </summary>
        [Route("hata")]
        [Route("home/error")]
        public ActionResult Error(int? code)
        {
            var status = code ?? 500;
            // Yalnız bilinen HTTP kodlarını yansıt; anlamsız değer gelirse 500'e düş.
            if (status < 400 || status > 599) status = 500;

            ViewBag.StatusCode = status;
            Response.StatusCode = status;

            try
            {
                var seo = ThemeHelper.GetSettings();
                ViewBag.seoDescription = seo?.Description;
                ViewBag.UcretsizKargo = seo?.UcretsizKargo;
                ViewBag.MenuLimit = seo?.MenuLimit;
                ViewBag.KatLimit = seo?.AnsayfaKatLimit;
            }
            catch
            {
                // Ayarlar okunamıyorsa hata sayfası yine de çıksın — burada patlamak
                // kullanıcıyı tekrar boş sayfaya düşürür.
            }

            return View("Error");
        }

        [Route("home/markalar")]
        public List<string> Markalar()
        {
            List<string> response = new List<string>();
            response = db.Alternatif
                .Where(x => x.Marka != null)
                .Where(x => x.Marka != "")
                .GroupBy(x => x.Marka)
                .Select(x => x.Key)
                .ToList();

            return response;
        }
    }
}


