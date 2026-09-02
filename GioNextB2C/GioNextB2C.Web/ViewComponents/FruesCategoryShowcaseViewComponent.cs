using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Frues — Shopify pastel kategoriler showcase: 5 asimetrik kart (3 üst + 2 alt).
    /// Her kart: pastel arka plan + kategori adı + "KEŞFET" link + kategori cover görseli.
    /// </summary>
    public class FruesCategoryShowcaseViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int take = 5)
        {
            using var db = new NatraDbContext();
            // Admin Settings override — Anasayfa'da gösterilecek kategori sayısı (varsayılan 5)
            try
            {
                var s = db.Settings.FirstOrDefault();
                if (s?.CategoryShowcaseCount.HasValue == true && s.CategoryShowcaseCount.Value > 0)
                    take = s.CategoryShowcaseCount.Value;
            }
            catch { }
            var cats = new List<Category>();
            try
            {
                cats = db.Categories
                    .AsNoTracking()
                    .Where(c => c.Pr_parent == 0 || c.Pr_parent == null)
                    .OrderBy(c => c.Sira)
                    // ImageUrl da alınmalı: ImagePath = FirstUsable(BannerPath, ImageUrl) ve
                    // kategorilerin çoğunda görsel ImageUrl'de duruyor. Projeksiyondan
                    // düştüğü için vitrinde görsel yerine baş harf çıkıyordu.
                    .Select(c => new Category { ID = c.ID, Pr_name = c.Pr_name, BannerPath = c.BannerPath, ImageUrl = c.ImageUrl })
                    .Take(take)
                    .ToList();
            }
            catch { }
            return View(new FruesCategoryShowcaseModel { Categories = cats });
        }
    }

    public class FruesCategoryShowcaseModel
    {
        public List<Category> Categories { get; set; } = new();
    }
}
