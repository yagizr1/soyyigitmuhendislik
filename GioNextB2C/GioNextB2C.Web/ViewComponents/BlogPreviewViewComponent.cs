using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Faz 5 — Anasayfa blog önizleme (son N yayınlanan).
    /// </summary>
    public class BlogPreviewViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int count = 3)
        {
            using var db = new NatraDbContext();
            var posts = db.BlogPost
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.PublishedDate ?? b.CreatedAt)
                .Take(count)
                .ToList();
            return View(posts);
        }
    }
}
