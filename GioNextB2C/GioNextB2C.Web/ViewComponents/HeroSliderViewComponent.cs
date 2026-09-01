using System;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Faz 5 — Anasayfa slider'ı. Aktif Slider kayıtlarını sıraya göre döner.
    /// Tema kodu opsiyonel (`themeName`); slider sadece o tema için ise filtrelenir.
    /// </summary>
    public class HeroSliderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string themeName = null)
        {
            using var db = new NatraDbContext();
            var now = DateTime.Now;
            var query = db.Slider
                .Where(s => s.IsActive
                    && (s.ValidFrom == null || s.ValidFrom <= now)
                    && (s.ValidUntil == null || s.ValidUntil >= now));
            if (!string.IsNullOrWhiteSpace(themeName))
                query = query.Where(s => s.ThemeName == null || s.ThemeName == themeName);
            var items = query.OrderBy(s => s.SortOrder).Take(8).ToList();
            return View(items);
        }
    }
}
