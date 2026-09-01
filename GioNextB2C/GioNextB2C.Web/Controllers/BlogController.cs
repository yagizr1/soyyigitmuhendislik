using System.Globalization;
using System.Linq;
using System.Threading;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 5 — Blog yayın listesi ve detayı (multi-lang LocalizedString.Get(culture)).
    /// </summary>
    public class BlogController : Controller
    {
        private readonly NatraDbContext _db;
        public BlogController(NatraDbContext db) { _db = db; }

        [Route("blog")]
        [Route("blog/sayfa/{page:int}")]
        public IActionResult Index(int page = 1)
        {
            const int pageSize = 12;
            var posts = _db.BlogPost
                .Where(b => b.IsPublished)
                .OrderByDescending(b => b.PublishedDate ?? b.CreatedAt)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .ToList();
            ViewBag.Page = page;
            ViewBag.TotalCount = _db.BlogPost.Count(b => b.IsPublished);
            ViewBag.Culture = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            return View(posts);
        }

        [Route("blog/{slug}")]
        public IActionResult Detail(string slug)
        {
            var post = _db.BlogPost.FirstOrDefault(b => b.Slug == slug && b.IsPublished);
            if (post == null) return NotFound();
            // ViewCount artır (best-effort)
            try { post.ViewCount += 1; _db.SaveChanges(); } catch { }
            ViewBag.Culture = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            ViewBag.Related = _db.BlogPost.Where(b => b.IsPublished && b.BlogPostId != post.BlogPostId).OrderByDescending(b => b.CreatedAt).Take(3).ToList();
            return View(post);
        }
    }
}
