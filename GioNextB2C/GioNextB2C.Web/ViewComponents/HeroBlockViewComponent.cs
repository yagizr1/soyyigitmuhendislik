using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Faz 5 — Anasayfa hero alanı (büyük görsel + başlık + CTA).
    /// </summary>
    public class HeroBlockViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(string themeName = null)
        {
            using var db = new NatraDbContext();
            var query = db.HeroBlock.Where(h => h.IsActive);
            if (!string.IsNullOrWhiteSpace(themeName))
                query = query.Where(h => h.ThemeName == null || h.ThemeName == themeName);
            var hero = query.OrderBy(h => h.SortOrder).FirstOrDefault();
            return View(hero);
        }
    }
}
