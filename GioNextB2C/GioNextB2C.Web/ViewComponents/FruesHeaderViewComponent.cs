using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Sevices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Frues header — variant 1-5; Frues1Header..Frues5Header markup'larının MVC portu.
    /// </summary>
    public class FruesHeaderViewComponent : ViewComponent
    {
        private readonly IBasketSessionService _basketSession;
        private readonly IPuanService _puanService;
        private readonly Microsoft.AspNetCore.Http.IHttpContextAccessor _httpAccessor;
        public FruesHeaderViewComponent(IBasketSessionService basketSession, IPuanService puanService, Microsoft.AspNetCore.Http.IHttpContextAccessor httpAccessor)
        { _basketSession = basketSession; _puanService = puanService; _httpAccessor = httpAccessor; }

        public IViewComponentResult Invoke(int variant = 1)
        {
            using var db = new NatraDbContext();
            var settings = db.Settings.FirstOrDefault();
            var categories = db.Categories.Where(c => c.Pr_parent == 0 || c.Pr_parent == null).OrderBy(c => c.Sira).Take(8).ToList();

            // Üst menüdeki kategori paneli — listeyi eski temalarla ortak kaynaktan alır.
            var megaMenuOn = GioNextB2C.Web.Helpers.MenuCategories.IsEnabled(settings);
            var megaMenu = megaMenuOn
                ? GioNextB2C.Web.Helpers.MenuCategories.Get(db)
                : new List<GioNextB2C.Web.Helpers.MenuCategories.Node>();

            // Dinamik nav menü — admin /admin/menu üzerinden yönetilir
            var navItems = new List<NavMenuItem>();
            try
            {
                navItems = db.NavMenuItem.Where(n => n.IsVisible).OrderBy(n => n.SortOrder).ThenBy(n => n.NavMenuItemId).ToList();
            }
            catch { }
            int cartCount = 0;
            try
            {
                var sum = _basketSession.GetBasket().Basketlines?.Sum(x => (decimal)x.Quantity) ?? 0m;
                cartCount = (int)sum;
            }
            catch { }
            int wishlistCount = 0;
            decimal puanBakiye = 0m;
            try
            {
                var uidStr = _httpAccessor.HttpContext?.Session?.GetString("userid");
                if (int.TryParse(uidStr, out var uid))
                {
                    wishlistCount = db.Wishlist.Count(w => w.UserId == uid);
                    puanBakiye = _puanService.GetBakiye(uid);
                }
            }
            catch { }
            bool isAdmin = false;
            try
            {
                isAdmin = _httpAccessor.HttpContext?.Session?.GetString("role") == "1";
            }
            catch { }
            var model = new FruesHeaderModel
            {
                Variant = variant,
                Logo = settings?.Logo,
                CompanyName = string.IsNullOrWhiteSpace(settings?.CompanyName) ? settings?.Title : settings.CompanyName,
                Categories = categories,
                CartBehavior = string.IsNullOrWhiteSpace(settings?.CartBehavior) ? "Drawer" : settings.CartBehavior,
                CartItemCount = cartCount,
                WishlistCount = wishlistCount,
                PuanAktif = settings?.PuanAktif == 1,
                PuanBakiye = puanBakiye,
                SearchLiveSuggest = settings?.SearchLiveSuggest ?? true,
                CurrentCulture = (Thread.CurrentThread.CurrentUICulture?.TwoLetterISOLanguageName ?? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName ?? "tr").ToLowerInvariant(),
                NavItems = navItems,
                MegaMenu = megaMenu,
                IsAdmin = isAdmin
            };
            return View(model);
        }
    }

    public class FruesHeaderModel
    {
        public int Variant { get; set; }
        public string Logo { get; set; }
        public string CompanyName { get; set; }
        public List<Category> Categories { get; set; } = new();
        public string CartBehavior { get; set; } = "Drawer";
        public int CartItemCount { get; set; }
        public int WishlistCount { get; set; }
        public bool PuanAktif { get; set; }
        public decimal PuanBakiye { get; set; }
        public bool SearchLiveSuggest { get; set; } = true;
        public string CurrentCulture { get; set; } = "tr";
        public List<NavMenuItem> NavItems { get; set; } = new();

        /// <summary>Üst menüdeki kategori paneli; boşsa panel hiç çizilmez.</summary>
        public IReadOnlyList<GioNextB2C.Web.Helpers.MenuCategories.Node> MegaMenu { get; set; }
            = new List<GioNextB2C.Web.Helpers.MenuCategories.Node>();
        public bool IsAdmin { get; set; }
    }
}
