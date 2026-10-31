using GioWeb.Data;
using GioWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GioWeb.Services;

public record SeoScoreResult(int Score, List<SeoCheckItem> Checks);
public record SeoCheckItem(string Key, string Label, bool Passed, string Hint);
public record SeoListItem(
    int? SeoId,
    string SayfaTipi,
    int KayitId,
    string KayitAdi,
    string Slug,
    string? SeoBaslik,
    string? MetaAciklama,
    string? OgGorsel,
    bool Noindex,
    int Score,
    DateTime? Guncelleme);

public class SeoService
{
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;
    private readonly NavigationManagerUri _uri;

    public SeoService(IDbContextFactory<GioWebDbContext> dbFactory, Microsoft.AspNetCore.Components.NavigationManager nav)
    {
        _dbFactory = dbFactory;
        _uri = new NavigationManagerUri(nav.BaseUri.TrimEnd('/'));
    }

    private sealed class NavigationManagerUri(string baseUri)
    {
        public string Base => baseUri;
    }

    public string SiteBaseUrl => _uri.Base;

    public static SeoScoreResult CalculateScore(SeoSayfa? seo)
    {
        var checks = new List<SeoCheckItem>();
        if (seo == null)
        {
            return new SeoScoreResult(0, new List<SeoCheckItem>
            {
                new("missing", "SEO kaydı yok", false, "Bu kayıt için henüz SEO bilgisi girilmemiş.")
            });
        }

        var title = seo.SeoBaslik?.Trim() ?? "";
        var desc = seo.MetaAciklama?.Trim() ?? "";
        var slug = seo.Slug?.Trim() ?? "";

        checks.Add(new("title", "SEO başlığı dolu", !string.IsNullOrWhiteSpace(title),
            "Google sonuçlarında görünen mavi başlık. Marka + anahtar kelime ekleyin."));
        checks.Add(new("title_len", "Başlık uzunluğu 30–60 karakter", title.Length is >= 30 and <= 60,
            $"Şu an {title.Length} karakter. İdeal aralık 50–60; üst sınır 70."));
        checks.Add(new("desc", "Meta açıklama dolu", !string.IsNullOrWhiteSpace(desc),
            "Arama sonucunda başlığın altında çıkan gri metin. CTA ve anahtar kelime ekleyin."));
        checks.Add(new("desc_len", "Meta açıklama 120–160 karakter", desc.Length is >= 120 and <= 160,
            $"Şu an {desc.Length} karakter. İdeal 140–155; üst sınır 170."));
        checks.Add(new("slug", "URL slug dolu", !string.IsNullOrWhiteSpace(slug),
            "Kısa, okunabilir, Türkçe karakter içermeyen slug kullanın."));
        checks.Add(new("og", "Open Graph görseli", !string.IsNullOrWhiteSpace(seo.OgGorsel),
            "Sosyal paylaşım ve zengin sonuçlar için 1200×630 önerilir."));
        checks.Add(new("canonical", "Canonical URL", !string.IsNullOrWhiteSpace(seo.CanonicalUrl),
            "Yinelenen içerik riskini azaltır; genelde sayfanın kendi tam URL’si."));
        checks.Add(new("index", "İndekse açık (noindex kapalı)", !seo.Noindex,
            "noindex açıksa Google bu sayfayı sıralamaz."));

        var passed = checks.Count(c => c.Passed);
        var score = (int)Math.Round(100.0 * passed / checks.Count);
        return new SeoScoreResult(score, checks);
    }

    public string BuildPublicPath(string sayfaTipi, string slug, int kayitId) => sayfaTipi switch
    {
        SeoSayfa.TipUrun => $"/urunler/{slug}",
        SeoSayfa.TipKategori => $"/urunler?Cat={kayitId}",
        SeoSayfa.TipSayfa => $"/{slug}",
        _ => $"/{slug}"
    };

    public string BuildAbsoluteUrl(string sayfaTipi, string slug, int kayitId)
    {
        var path = BuildPublicPath(sayfaTipi, slug, kayitId);
        return $"{SiteBaseUrl}{path}";
    }

    public async Task<SeoSayfa?> GetAsync(string sayfaTipi, int kayitId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.SeoSayfalar.AsNoTracking()
            .FirstOrDefaultAsync(x => x.SayfaTipi == sayfaTipi && x.KayitId == kayitId);
    }

    public async Task<SeoSayfa?> GetBySlugAsync(string sayfaTipi, string slug)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.SeoSayfalar.AsNoTracking()
            .FirstOrDefaultAsync(x => x.SayfaTipi == sayfaTipi && x.Slug == slug);
    }

    public async Task<SeoSayfa?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.SeoSayfalar.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(string Name, string? Slug, string? Image, string? Desc)> ResolveKayitAsync(string tip, int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        if (tip == SeoSayfa.TipUrun)
        {
            var p = await db.Products.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            return (p?.NameTr ?? $"Ürün #{id}", p?.Slug, p?.ImageUrl, StripHtml(p?.DescTr));
        }
        if (tip == SeoSayfa.TipKategori)
        {
            var c = await db.Categories.IgnoreQueryFilters().AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
            return (c?.NameTr ?? $"Kategori #{id}", c?.Slug, c?.ImageUrl, null);
        }
        var page = await db.Pages.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return (page?.TitleTr ?? $"Sayfa #{id}", page?.Slug, null, StripHtml(page?.ContentTr));
    }

    public async Task<List<SeoListItem>> GetInventoryAsync(string? tipFilter = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var seoRows = await db.SeoSayfalar.AsNoTracking().ToListAsync();
        var seoMap = seoRows.ToDictionary(x => (x.SayfaTipi, x.KayitId));

        var items = new List<SeoListItem>();

        if (tipFilter is null or SeoSayfa.TipUrun)
        {
            var products = await db.Products.IgnoreQueryFilters().AsNoTracking()
                .Where(p => p.IsActive && p.IsMaster)
                .OrderBy(p => p.NameTr)
                .Select(p => new { p.Id, p.NameTr, p.Slug, p.ImageUrl })
                .ToListAsync();
            foreach (var p in products)
            {
                seoMap.TryGetValue((SeoSayfa.TipUrun, p.Id), out var seo);
                var score = CalculateScore(seo).Score;
                items.Add(new SeoListItem(seo?.Id, SeoSayfa.TipUrun, p.Id, p.NameTr ?? $"#{p.Id}",
                    seo?.Slug ?? p.Slug ?? "", seo?.SeoBaslik, seo?.MetaAciklama,
                    seo?.OgGorsel ?? p.ImageUrl, seo?.Noindex ?? false, score, seo?.Guncelleme));
            }
        }

        if (tipFilter is null or SeoSayfa.TipKategori)
        {
            var cats = await db.Categories.IgnoreQueryFilters().AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.SortOrder)
                .Select(c => new { c.Id, c.NameTr, c.Slug, c.ImageUrl })
                .ToListAsync();
            foreach (var c in cats)
            {
                seoMap.TryGetValue((SeoSayfa.TipKategori, c.Id), out var seo);
                var score = CalculateScore(seo).Score;
                items.Add(new SeoListItem(seo?.Id, SeoSayfa.TipKategori, c.Id, c.NameTr ?? $"#{c.Id}",
                    seo?.Slug ?? c.Slug ?? "", seo?.SeoBaslik, seo?.MetaAciklama,
                    seo?.OgGorsel ?? c.ImageUrl, seo?.Noindex ?? false, score, seo?.Guncelleme));
            }
        }

        if (tipFilter is null or SeoSayfa.TipSayfa)
        {
            var pages = await db.Pages.AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Id)
                .Select(p => new { p.Id, p.TitleTr, p.Slug })
                .ToListAsync();
            foreach (var p in pages)
            {
                seoMap.TryGetValue((SeoSayfa.TipSayfa, p.Id), out var seo);
                var score = CalculateScore(seo).Score;
                items.Add(new SeoListItem(seo?.Id, SeoSayfa.TipSayfa, p.Id, p.TitleTr ?? $"#{p.Id}",
                    seo?.Slug ?? p.Slug ?? "", seo?.SeoBaslik, seo?.MetaAciklama,
                    seo?.OgGorsel, seo?.Noindex ?? false, score, seo?.Guncelleme));
            }
        }

        return items;
    }

    public async Task<int> SyncMissingAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var existing = await db.SeoSayfalar
            .Select(x => new { x.SayfaTipi, x.KayitId })
            .ToListAsync();
        var set = existing.Select(x => (x.SayfaTipi, x.KayitId)).ToHashSet();
        var added = 0;
        var now = DateTime.UtcNow;

        void AddRow(string tip, int kayitId, string? slug, string? title, string? image)
        {
            if (set.Contains((tip, kayitId))) return;
            var safeSlug = string.IsNullOrWhiteSpace(slug) ? $"{tip}-{kayitId}" : slug.Trim();
            // Aynı tip içinde batch'te çakışan slug'ları id ile ayır
            var takenInBatch = db.SeoSayfalar.Local
                .Any(x => x.SayfaTipi == tip && string.Equals(x.Slug, safeSlug, StringComparison.OrdinalIgnoreCase));
            if (takenInBatch)
                safeSlug = Truncate($"{safeSlug}-{kayitId}", 200) ?? $"{tip}-{kayitId}";

            db.SeoSayfalar.Add(new SeoSayfa
            {
                SayfaTipi = tip,
                KayitId = kayitId,
                Slug = Truncate(safeSlug, 200) ?? $"{tip}-{kayitId}",
                SeoBaslik = Truncate(title, 70),
                OgGorsel = Truncate(image, 500),
                Guncelleme = now
            });
            set.Add((tip, kayitId));
            added++;
        }

        var products = await db.Products.IgnoreQueryFilters()
            .Where(p => p.IsActive && p.IsMaster && p.Slug != null && p.Slug != "")
            .Select(p => new { p.Id, p.Slug, p.NameTr, p.ImageUrl })
            .ToListAsync();
        foreach (var p in products)
            AddRow(SeoSayfa.TipUrun, p.Id, p.Slug, p.NameTr, p.ImageUrl);

        var cats = await db.Categories.IgnoreQueryFilters()
            .Where(c => c.IsActive && c.Slug != null && c.Slug != "")
            .Select(c => new { c.Id, c.Slug, c.NameTr, c.ImageUrl })
            .ToListAsync();
        foreach (var c in cats)
            AddRow(SeoSayfa.TipKategori, c.Id, c.Slug, c.NameTr, c.ImageUrl);

        var pages = await db.Pages
            .Where(p => p.IsActive && p.Slug != null && p.Slug != "")
            .Select(p => new { p.Id, p.Slug, p.TitleTr })
            .ToListAsync();
        foreach (var p in pages)
            AddRow(SeoSayfa.TipSayfa, p.Id, p.Slug, p.TitleTr, null);

        if (added > 0) await db.SaveChangesAsync();
        return added;
    }

    public async Task<SeoSayfa> SaveAsync(SeoSayfa model)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        model.SayfaTipi = model.SayfaTipi.Trim().ToLowerInvariant();
        model.Slug = (model.Slug ?? "").Trim().Trim('/');
        model.SeoBaslik = Truncate(model.SeoBaslik, 70);
        model.MetaAciklama = Truncate(model.MetaAciklama, 170);
        model.CanonicalUrl = Truncate(model.CanonicalUrl, 300);
        model.OgGorsel = Truncate(model.OgGorsel, 500);
        model.Guncelleme = DateTime.UtcNow;

        if (string.IsNullOrWhiteSpace(model.CanonicalUrl))
            model.CanonicalUrl = BuildAbsoluteUrl(model.SayfaTipi, model.Slug, model.KayitId);

        SeoSayfa entity;
        if (model.Id > 0)
        {
            entity = await db.SeoSayfalar.FindAsync(model.Id)
                ?? throw new InvalidOperationException("SEO kaydı bulunamadı.");
            db.Entry(entity).CurrentValues.SetValues(model);
        }
        else
        {
            var found = await db.SeoSayfalar
                .FirstOrDefaultAsync(x => x.SayfaTipi == model.SayfaTipi && x.KayitId == model.KayitId);
            if (found != null)
            {
                model.Id = found.Id;
                db.Entry(found).CurrentValues.SetValues(model);
                entity = found;
            }
            else
            {
                entity = model;
                db.SeoSayfalar.Add(entity);
            }
        }

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var e = await db.SeoSayfalar.FindAsync(id);
        if (e == null) return;
        db.SeoSayfalar.Remove(e);
        await db.SaveChangesAsync();
    }

    public static string SuggestSlug(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        var s = text.Trim().ToLowerInvariant()
            .Replace("ı", "i").Replace("ğ", "g").Replace("ü", "u")
            .Replace("ş", "s").Replace("ö", "o").Replace("ç", "c");
        var chars = s.Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray();
        var slug = new string(chars);
        while (slug.Contains("--")) slug = slug.Replace("--", "-");
        return slug.Trim('-');
    }

    private static string? Truncate(string? value, int max)
    {
        if (string.IsNullOrWhiteSpace(value)) return value;
        var t = value.Trim();
        return t.Length <= max ? t : t[..max];
    }

    private static string? StripHtml(string? html)
    {
        if (string.IsNullOrWhiteSpace(html)) return null;
        var text = System.Text.RegularExpressions.Regex.Replace(html, "<[^>]+>", " ");
        text = System.Net.WebUtility.HtmlDecode(text);
        return System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ").Trim();
    }
}
