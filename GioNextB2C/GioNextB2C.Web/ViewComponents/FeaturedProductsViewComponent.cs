using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Faz 5 — Anasayfa "Öne çıkan" ürünleri (Products.IsFeatured = true).
    /// </summary>
    public class FeaturedProductsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int count = 8)
        {
            using var db = new NatraDbContext();
            var items = db.Products
                .Where(p => p.B2C && p.IsFeatured)
                .OrderByDescending(p => p.ID)
                .Take(count)
                .ToList();
            return View(items);
        }
    }
}
