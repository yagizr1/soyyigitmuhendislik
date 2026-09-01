using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Frues blog preview — ana sayfada 3 son blog post (Shopify Frues "From Our Blog" stili).
    /// </summary>
    public class FruesBlogPreviewViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int count = 3)
        {
            using var db = new NatraDbContext();
            List<BlogPost> posts;
            try
            {
                posts = db.BlogPost
                    .Where(b => b.IsPublished)
                    .OrderByDescending(b => b.PublishedDate ?? b.CreatedAt)
                    .Take(count)
                    .ToList();
            }
            catch { posts = new List<BlogPost>(); }
            return View(posts);
        }
    }
}
