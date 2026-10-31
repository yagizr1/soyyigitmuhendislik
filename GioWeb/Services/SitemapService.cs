using System.Globalization;
using System.Text;
using System.Xml.Linq;
using GioWeb.Data;
using GioWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GioWeb.Services;

/// <summary>
/// Dinamik sitemap.xml / robots.txt — Google'ın sayfaları keşfetmesi için.
/// Sıralama 1. garantisi vermez; tarama ve indeks keşfini kolaylaştırır.
/// </summary>
public class SitemapService
{
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;

    public SitemapService(IDbContextFactory<GioWebDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<string> BuildSitemapXmlAsync(string baseUrl, CancellationToken ct = default)
    {
        baseUrl = baseUrl.TrimEnd('/');
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var noindex = await db.SeoSayfalar.AsNoTracking()
            .Where(s => s.Noindex)
            .Select(s => new { s.SayfaTipi, s.KayitId })
            .ToListAsync(ct);
        var blocked = noindex.Select(x => (x.SayfaTipi, x.KayitId)).ToHashSet();

        var urls = new List<(string Loc, DateTime? LastMod, string Freq, string Priority)>();

        void Add(string path, DateTime? lastMod, string freq, string priority)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            if (!path.StartsWith('/')) path = "/" + path;
            urls.Add((baseUrl + path, lastMod, freq, priority));
        }

        Add("/", DateTime.UtcNow, "daily", "1.0");
        Add("/urunler", DateTime.UtcNow, "daily", "0.9");
        Add("/blog", null, "weekly", "0.6");
        Add("/iletisim", null, "monthly", "0.5");
        Add("/hakkimizda", null, "monthly", "0.5");

        var products = await db.Products.AsNoTracking()
            .Where(p => p.IsActive && p.IsMaster && p.Slug != null && p.Slug != "")
            .Select(p => new { p.Id, p.Slug, p.CreatedAt })
            .ToListAsync(ct);
        foreach (var p in products)
        {
            if (blocked.Contains((SeoSayfa.TipUrun, p.Id))) continue;
            Add($"/urunler/{p.Slug}", p.CreatedAt, "weekly", "0.8");
        }

        var cats = await db.Categories.AsNoTracking()
            .Where(c => c.IsActive)
            .Select(c => new { c.Id })
            .ToListAsync(ct);
        foreach (var c in cats)
        {
            if (blocked.Contains((SeoSayfa.TipKategori, c.Id))) continue;
            Add($"/urunler?Cat={c.Id}", null, "weekly", "0.7");
        }

        var pages = await db.Pages.AsNoTracking()
            .Where(p => p.IsActive && p.Slug != null && p.Slug != "")
            .Select(p => new { p.Id, p.Slug })
            .ToListAsync(ct);
        foreach (var p in pages)
        {
            if (blocked.Contains((SeoSayfa.TipSayfa, p.Id))) continue;
            // Çakışmayı önlemek için sabit route'ları atla
            var slug = p.Slug!.Trim().ToLowerInvariant();
            if (slug is "urunler" or "blog" or "iletisim" or "admin" or "hakkimizda") continue;
            Add($"/{p.Slug}", null, "monthly", "0.6");
        }

        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var urlset = new XElement(ns + "urlset",
            urls.DistinctBy(u => u.Loc).Select(u =>
            {
                var el = new XElement(ns + "url",
                    new XElement(ns + "loc", u.Loc),
                    new XElement(ns + "changefreq", u.Freq),
                    new XElement(ns + "priority", u.Priority));
                if (u.LastMod.HasValue)
                    el.Add(new XElement(ns + "lastmod",
                        u.LastMod.Value.ToUniversalTime().ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)));
                return el;
            }));

        var doc = new XDocument(new XDeclaration("1.0", "utf-8", "yes"), urlset);
        using var sw = new StringWriter();
        doc.Save(sw);
        return sw.ToString();
    }

    public string BuildRobotsTxt(string baseUrl)
    {
        baseUrl = baseUrl.TrimEnd('/');
        var sb = new StringBuilder();
        sb.AppendLine("User-agent: *");
        sb.AppendLine("Allow: /");
        sb.AppendLine("Disallow: /admin");
        sb.AppendLine("Disallow: /admin/");
        sb.AppendLine();
        sb.AppendLine($"Sitemap: {baseUrl}/sitemap.xml");
        return sb.ToString();
    }
}
