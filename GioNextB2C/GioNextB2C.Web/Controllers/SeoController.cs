using System;
using System.Linq;
using System.Text;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;

using GioNextB2C.Web.Helpers;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 4 — Dinamik sitemap.xml ve robots.txt.
    /// </summary>
    public class SeoController : Controller
    {
        [HttpGet]
        [Route("sitemap.xml")]
        public IActionResult Sitemap()
        {
            using var db = new NatraDbContext();
            var host = Request.Scheme + "://" + Request.Host;
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">");

            // Anasayfa
            sb.AppendLine($"  <url><loc>{host}/</loc><changefreq>daily</changefreq><priority>1.0</priority></url>");

            // Ürünler
            try
            {
                // Site haritası da vitrin kuralına uyuyor: markası pasife alınmış ürünün
                // adresi arama motorlarına verilmemeli (sayfası zaten 404 dönüyor).
                var products = db.Products.Visible(db).Select(p => new { p.ID, p.stokKodu, p.Slug, p.mrecdate }).Take(5000).ToList();
                foreach (var p in products)
                {
                    var slug = !string.IsNullOrWhiteSpace(p.Slug) ? p.Slug : p.stokKodu;
                    var lastMod = p.mrecdate?.ToString("yyyy-MM-dd") ?? DateTime.Today.ToString("yyyy-MM-dd");
                    sb.AppendLine($"  <url><loc>{host}/Home/ProductDetail/{p.ID}/{System.Net.WebUtility.UrlEncode(slug ?? "")}</loc><lastmod>{lastMod}</lastmod><changefreq>weekly</changefreq><priority>0.7</priority></url>");
                }
            }
            catch { }

            // Kategoriler
            try
            {
                var cats = db.Categories.Where(c => c.Pr_view == 1 || c.Pr_view == null).Take(500).ToList();
                foreach (var c in cats)
                    sb.AppendLine($"  <url><loc>{host}/Home/Category/{c.ID}</loc><changefreq>weekly</changefreq><priority>0.6</priority></url>");
            }
            catch { }

            // Blog
            try
            {
                var posts = db.BlogPost.Where(b => b.IsPublished).Select(b => new { b.Slug, b.PublishedDate }).ToList();
                foreach (var p in posts)
                {
                    var lastMod = p.PublishedDate?.ToString("yyyy-MM-dd") ?? DateTime.Today.ToString("yyyy-MM-dd");
                    sb.AppendLine($"  <url><loc>{host}/blog/{p.Slug}</loc><lastmod>{lastMod}</lastmod><changefreq>monthly</changefreq><priority>0.5</priority></url>");
                }
            }
            catch { }

            // Sayfalar
            try
            {
                var pages = db.Page.Where(p => p.IsPublished).Select(p => new { p.Slug, p.PageName }).ToList();
                foreach (var p in pages)
                {
                    var path = !string.IsNullOrWhiteSpace(p.Slug) ? p.Slug : System.Net.WebUtility.UrlEncode(p.PageName ?? "");
                    sb.AppendLine($"  <url><loc>{host}/Home/Page/{path}</loc><changefreq>monthly</changefreq><priority>0.4</priority></url>");
                }
            }
            catch { }

            sb.AppendLine("</urlset>");
            return Content(sb.ToString(), "application/xml", Encoding.UTF8);
        }

        [HttpGet]
        [Route("robots.txt")]
        public IActionResult Robots()
        {
            using var db = new NatraDbContext();
            var host = Request.Scheme + "://" + Request.Host;
            // Settings içinde özel robots.txt varsa onu kullan; aksi halde default
            var defaultRobots =
                "User-agent: *\n" +
                "Allow: /\n" +
                "Disallow: /manager\n" +
                "Disallow: /account/login\n" +
                "Disallow: /admin\n" +
                $"Sitemap: {host}/sitemap.xml\n";
            return Content(defaultRobots, "text/plain", Encoding.UTF8);
        }
    }
}
