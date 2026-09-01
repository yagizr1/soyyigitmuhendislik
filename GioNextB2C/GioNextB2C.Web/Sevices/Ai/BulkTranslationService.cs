using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Services.Ai;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.Sevices.Ai
{
    /// <summary>
    /// Tüm entity'ler için TR alan dolu olup diğer diller boş olan kayıtları
    /// AI ile tek seferde otomatik çevirir.
    /// </summary>
    public class BulkTranslationService : IBulkTranslationService
    {
        private readonly IAiContentService _content;

        public BulkTranslationService(IAiContentService content) { _content = content; }

        public async Task<(int total, int translated, int skipped, string log)> TranslateAllProductsAsync(int maxItems = 500)
        {
            using var db = new NatraDbContext();
            var items = db.Products
                .Where(p => p.B2C && !string.IsNullOrEmpty(p.stokAciklamasi))
                .OrderByDescending(p => p.ID).Take(maxItems).ToList();
            return await TranslateLoop(items.Count, async (sb) =>
            {
                int translated = 0, skipped = 0;
                foreach (var p in items)
                {
                    if (!string.IsNullOrEmpty(p.stokAciklamasiEn) && !string.IsNullOrEmpty(p.stokAciklamasiAr))
                    { skipped++; continue; }

                    var fields = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(p.stokAciklamasi)) fields["Name"] = p.stokAciklamasi;
                    if (!string.IsNullOrWhiteSpace(p.StokAciklamaB2C)) fields["Description"] = p.StokAciklamaB2C;
                    if (fields.Count == 0) { skipped++; continue; }

                    var trans = await _content.TranslateBulkAsync(fields, "tr", "Product", p.ID);
                    ApplyToProduct(p, trans);
                    translated++;
                    if (translated % 10 == 0) await db.SaveChangesAsync();
                }
                await db.SaveChangesAsync();
                sb.AppendLine($"Ürünler — Toplam: {items.Count}, Çevrildi: {translated}, Atlandı: {skipped}");
                return (translated, skipped);
            });
        }

        public async Task<(int total, int translated, int skipped, string log)> TranslateAllBlogPostsAsync(int maxItems = 500)
        {
            using var db = new NatraDbContext();
            var items = db.BlogPost.OrderByDescending(b => b.BlogPostId).Take(maxItems).ToList();
            return await TranslateLoop(items.Count, async (sb) =>
            {
                int translated = 0, skipped = 0;
                foreach (var b in items)
                {
                    if (!string.IsNullOrEmpty(b.TitleEn) && !string.IsNullOrEmpty(b.TitleAr)) { skipped++; continue; }
                    var fields = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(b.TitleTr)) fields["Title"] = b.TitleTr;
                    if (!string.IsNullOrWhiteSpace(b.ExcerptTr)) fields["Excerpt"] = b.ExcerptTr;
                    if (!string.IsNullOrWhiteSpace(b.BodyTr)) fields["Body"] = b.BodyTr;
                    if (fields.Count == 0) { skipped++; continue; }

                    var trans = await _content.TranslateBulkAsync(fields, "tr", "BlogPost", b.BlogPostId);
                    ApplyToBlog(b, trans);
                    translated++;
                    if (translated % 5 == 0) await db.SaveChangesAsync();
                }
                await db.SaveChangesAsync();
                sb.AppendLine($"Blog — Toplam: {items.Count}, Çevrildi: {translated}, Atlandı: {skipped}");
                return (translated, skipped);
            });
        }

        public async Task<(int total, int translated, int skipped, string log)> TranslateAllSlidersAsync(int maxItems = 500)
        {
            using var db = new NatraDbContext();
            var items = db.Slider.OrderByDescending(s => s.SliderId).Take(maxItems).ToList();
            return await TranslateLoop(items.Count, async (sb) =>
            {
                int translated = 0, skipped = 0;
                foreach (var s in items)
                {
                    if (!string.IsNullOrEmpty(s.TitleEn) && !string.IsNullOrEmpty(s.TitleAr)) { skipped++; continue; }
                    var fields = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(s.TitleTr)) fields["Title"] = s.TitleTr;
                    if (!string.IsNullOrWhiteSpace(s.SubtitleTr)) fields["Subtitle"] = s.SubtitleTr;
                    if (fields.Count == 0) { skipped++; continue; }

                    var trans = await _content.TranslateBulkAsync(fields, "tr", "Slider", s.SliderId);
                    ApplyToSlider(s, trans);
                    translated++;
                    if (translated % 10 == 0) await db.SaveChangesAsync();
                }
                await db.SaveChangesAsync();
                sb.AppendLine($"Slaytlar — Toplam: {items.Count}, Çevrildi: {translated}, Atlandı: {skipped}");
                return (translated, skipped);
            });
        }

        public async Task<(int total, int translated, int skipped, string log)> TranslateAllAnnouncementsAsync(int maxItems = 500)
        {
            using var db = new NatraDbContext();
            var items = db.Announcement.OrderByDescending(a => a.AnnouncementId).Take(maxItems).ToList();
            return await TranslateLoop(items.Count, async (sb) =>
            {
                int translated = 0, skipped = 0;
                foreach (var a in items)
                {
                    if (!string.IsNullOrEmpty(a.TitleEn) && !string.IsNullOrEmpty(a.TitleAr)) { skipped++; continue; }
                    var fields = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(a.TitleTr)) fields["Title"] = a.TitleTr;
                    if (!string.IsNullOrWhiteSpace(a.BodyTr)) fields["Body"] = a.BodyTr;
                    if (fields.Count == 0) { skipped++; continue; }

                    var trans = await _content.TranslateBulkAsync(fields, "tr", "Announcement", a.AnnouncementId);
                    ApplyToAnnouncement(a, trans);
                    translated++;
                    if (translated % 10 == 0) await db.SaveChangesAsync();
                }
                await db.SaveChangesAsync();
                sb.AppendLine($"Duyurular — Toplam: {items.Count}, Çevrildi: {translated}, Atlandı: {skipped}");
                return (translated, skipped);
            });
        }

        public async Task<(int total, int translated, int skipped, string log)> TranslateAllHeroBlocksAsync(int maxItems = 500)
        {
            using var db = new NatraDbContext();
            var items = db.HeroBlock.OrderByDescending(h => h.HeroBlockId).Take(maxItems).ToList();
            return await TranslateLoop(items.Count, async (sb) =>
            {
                int translated = 0, skipped = 0;
                foreach (var h in items)
                {
                    if (!string.IsNullOrEmpty(h.HeadlineEn) && !string.IsNullOrEmpty(h.HeadlineAr)) { skipped++; continue; }
                    var fields = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(h.HeadlineTr)) fields["Headline"] = h.HeadlineTr;
                    if (!string.IsNullOrWhiteSpace(h.SubHeadlineTr)) fields["SubHeadline"] = h.SubHeadlineTr;
                    if (fields.Count == 0) { skipped++; continue; }

                    var trans = await _content.TranslateBulkAsync(fields, "tr", "HeroBlock", h.HeroBlockId);
                    ApplyToHero(h, trans);
                    translated++;
                    if (translated % 10 == 0) await db.SaveChangesAsync();
                }
                await db.SaveChangesAsync();
                sb.AppendLine($"Hero Block — Toplam: {items.Count}, Çevrildi: {translated}, Atlandı: {skipped}");
                return (translated, skipped);
            });
        }

        public async Task<(int total, int translated, int skipped, string log)> TranslateAllCollectionsAsync(int maxItems = 500)
        {
            using var db = new NatraDbContext();
            var items = db.Collection.OrderByDescending(c => c.CollectionId).Take(maxItems).ToList();
            return await TranslateLoop(items.Count, async (sb) =>
            {
                int translated = 0, skipped = 0;
                foreach (var c in items)
                {
                    if (!string.IsNullOrEmpty(c.NameEn) && !string.IsNullOrEmpty(c.NameAr)) { skipped++; continue; }
                    var fields = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(c.NameTr)) fields["Name"] = c.NameTr;
                    if (!string.IsNullOrWhiteSpace(c.DescriptionTr)) fields["Description"] = c.DescriptionTr;
                    if (fields.Count == 0) { skipped++; continue; }

                    var trans = await _content.TranslateBulkAsync(fields, "tr", "Collection", c.CollectionId);
                    ApplyToCollection(c, trans);
                    translated++;
                    if (translated % 10 == 0) await db.SaveChangesAsync();
                }
                await db.SaveChangesAsync();
                sb.AppendLine($"Koleksiyonlar — Toplam: {items.Count}, Çevrildi: {translated}, Atlandı: {skipped}");
                return (translated, skipped);
            });
        }

        private static async Task<(int total, int translated, int skipped, string log)> TranslateLoop(int total, System.Func<StringBuilder, Task<(int, int)>> action)
        {
            var sb = new StringBuilder();
            try
            {
                var (translated, skipped) = await action(sb);
                return (total, translated, skipped, sb.ToString());
            }
            catch (System.Exception ex)
            {
                sb.AppendLine($"❌ Hata: {ex.Message}");
                return (total, 0, 0, sb.ToString());
            }
        }

        private static string Pick(Dictionary<string, Dictionary<string, string>> trans, string field, string lang)
        {
            if (trans == null || !trans.TryGetValue(field, out var map)) return null;
            return map.TryGetValue(lang, out var v) ? v : null;
        }

        private static void ApplyToProduct(GioNextB2C.Db.Entities.Concrete.Products p, Dictionary<string, Dictionary<string, string>> trans)
        {
            p.stokAciklamasiEn ??= Pick(trans, "Name", "en");
            p.stokAciklamasiAr ??= Pick(trans, "Name", "ar");
            p.stokAciklamasiDe ??= Pick(trans, "Name", "de");
            p.stokAciklamasiFr ??= Pick(trans, "Name", "fr");
            p.stokAciklamasiRu ??= Pick(trans, "Name", "ru");
            p.stokAciklamasiEs ??= Pick(trans, "Name", "es");
            p.stokAciklamasiIt ??= Pick(trans, "Name", "it");
            p.StokAciklamaB2CEn ??= Pick(trans, "Description", "en");
            p.StokAciklamaB2CAr ??= Pick(trans, "Description", "ar");
            p.StokAciklamaB2CDe ??= Pick(trans, "Description", "de");
            p.StokAciklamaB2CFr ??= Pick(trans, "Description", "fr");
            p.StokAciklamaB2CRu ??= Pick(trans, "Description", "ru");
            p.StokAciklamaB2CEs ??= Pick(trans, "Description", "es");
            p.StokAciklamaB2CIt ??= Pick(trans, "Description", "it");
        }

        private static void ApplyToBlog(GioNextB2C.Db.Entities.Concrete.BlogPost b, Dictionary<string, Dictionary<string, string>> trans)
        {
            b.TitleEn ??= Pick(trans, "Title", "en"); b.TitleAr ??= Pick(trans, "Title", "ar"); b.TitleDe ??= Pick(trans, "Title", "de");
            b.TitleFr ??= Pick(trans, "Title", "fr"); b.TitleRu ??= Pick(trans, "Title", "ru"); b.TitleEs ??= Pick(trans, "Title", "es"); b.TitleIt ??= Pick(trans, "Title", "it");
            b.ExcerptEn ??= Pick(trans, "Excerpt", "en"); b.ExcerptAr ??= Pick(trans, "Excerpt", "ar"); b.ExcerptDe ??= Pick(trans, "Excerpt", "de");
            b.ExcerptFr ??= Pick(trans, "Excerpt", "fr"); b.ExcerptRu ??= Pick(trans, "Excerpt", "ru"); b.ExcerptEs ??= Pick(trans, "Excerpt", "es"); b.ExcerptIt ??= Pick(trans, "Excerpt", "it");
            b.BodyEn ??= Pick(trans, "Body", "en"); b.BodyAr ??= Pick(trans, "Body", "ar"); b.BodyDe ??= Pick(trans, "Body", "de");
            b.BodyFr ??= Pick(trans, "Body", "fr"); b.BodyRu ??= Pick(trans, "Body", "ru"); b.BodyEs ??= Pick(trans, "Body", "es"); b.BodyIt ??= Pick(trans, "Body", "it");
        }

        private static void ApplyToSlider(GioNextB2C.Db.Entities.Concrete.Slider s, Dictionary<string, Dictionary<string, string>> trans)
        {
            s.TitleEn ??= Pick(trans, "Title", "en"); s.TitleAr ??= Pick(trans, "Title", "ar"); s.TitleDe ??= Pick(trans, "Title", "de");
            s.TitleFr ??= Pick(trans, "Title", "fr"); s.TitleRu ??= Pick(trans, "Title", "ru"); s.TitleEs ??= Pick(trans, "Title", "es"); s.TitleIt ??= Pick(trans, "Title", "it");
            s.SubtitleEn ??= Pick(trans, "Subtitle", "en"); s.SubtitleAr ??= Pick(trans, "Subtitle", "ar"); s.SubtitleDe ??= Pick(trans, "Subtitle", "de");
            s.SubtitleFr ??= Pick(trans, "Subtitle", "fr"); s.SubtitleRu ??= Pick(trans, "Subtitle", "ru"); s.SubtitleEs ??= Pick(trans, "Subtitle", "es"); s.SubtitleIt ??= Pick(trans, "Subtitle", "it");
        }

        private static void ApplyToAnnouncement(GioNextB2C.Db.Entities.Concrete.Announcement a, Dictionary<string, Dictionary<string, string>> trans)
        {
            a.TitleEn ??= Pick(trans, "Title", "en"); a.TitleAr ??= Pick(trans, "Title", "ar"); a.TitleDe ??= Pick(trans, "Title", "de");
            a.TitleFr ??= Pick(trans, "Title", "fr"); a.TitleRu ??= Pick(trans, "Title", "ru"); a.TitleEs ??= Pick(trans, "Title", "es"); a.TitleIt ??= Pick(trans, "Title", "it");
            a.BodyEn ??= Pick(trans, "Body", "en"); a.BodyAr ??= Pick(trans, "Body", "ar"); a.BodyDe ??= Pick(trans, "Body", "de");
            a.BodyFr ??= Pick(trans, "Body", "fr"); a.BodyRu ??= Pick(trans, "Body", "ru"); a.BodyEs ??= Pick(trans, "Body", "es"); a.BodyIt ??= Pick(trans, "Body", "it");
        }

        private static void ApplyToHero(GioNextB2C.Db.Entities.Concrete.HeroBlock h, Dictionary<string, Dictionary<string, string>> trans)
        {
            h.HeadlineEn ??= Pick(trans, "Headline", "en"); h.HeadlineAr ??= Pick(trans, "Headline", "ar"); h.HeadlineDe ??= Pick(trans, "Headline", "de");
            h.HeadlineFr ??= Pick(trans, "Headline", "fr"); h.HeadlineRu ??= Pick(trans, "Headline", "ru"); h.HeadlineEs ??= Pick(trans, "Headline", "es"); h.HeadlineIt ??= Pick(trans, "Headline", "it");
            h.SubHeadlineEn ??= Pick(trans, "SubHeadline", "en"); h.SubHeadlineAr ??= Pick(trans, "SubHeadline", "ar"); h.SubHeadlineDe ??= Pick(trans, "SubHeadline", "de");
            h.SubHeadlineFr ??= Pick(trans, "SubHeadline", "fr"); h.SubHeadlineRu ??= Pick(trans, "SubHeadline", "ru"); h.SubHeadlineEs ??= Pick(trans, "SubHeadline", "es"); h.SubHeadlineIt ??= Pick(trans, "SubHeadline", "it");
        }

        private static void ApplyToCollection(GioNextB2C.Db.Entities.Concrete.Collection c, Dictionary<string, Dictionary<string, string>> trans)
        {
            c.NameEn ??= Pick(trans, "Name", "en"); c.NameAr ??= Pick(trans, "Name", "ar"); c.NameDe ??= Pick(trans, "Name", "de");
            c.NameFr ??= Pick(trans, "Name", "fr"); c.NameRu ??= Pick(trans, "Name", "ru"); c.NameEs ??= Pick(trans, "Name", "es"); c.NameIt ??= Pick(trans, "Name", "it");
            c.DescriptionEn ??= Pick(trans, "Description", "en"); c.DescriptionAr ??= Pick(trans, "Description", "ar"); c.DescriptionDe ??= Pick(trans, "Description", "de");
            c.DescriptionFr ??= Pick(trans, "Description", "fr"); c.DescriptionRu ??= Pick(trans, "Description", "ru"); c.DescriptionEs ??= Pick(trans, "Description", "es"); c.DescriptionIt ??= Pick(trans, "Description", "it");
        }

        public async Task<(int total, int translated, int skipped, string log)> TranslateAllCategoriesAsync(int maxItems = 1000)
        {
            using var db = new NatraDbContext();
            var items = db.Categories.OrderBy(c => c.ID).Take(maxItems).ToList();
            return await TranslateLoop(items.Count, async (sb) =>
            {
                int translated = 0, skipped = 0;
                foreach (var c in items)
                {
                    if (!string.IsNullOrEmpty(c.Pr_nameEn) && !string.IsNullOrEmpty(c.Pr_nameAr)) { skipped++; continue; }
                    var fields = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(c.Pr_name)) fields["Name"] = c.Pr_name;
                    if (fields.Count == 0) { skipped++; continue; }

                    var trans = await _content.TranslateBulkAsync(fields, "tr", "Category", c.ID);
                    c.Pr_nameEn ??= Pick(trans, "Name", "en"); c.Pr_nameAr ??= Pick(trans, "Name", "ar"); c.Pr_nameDe ??= Pick(trans, "Name", "de");
                    c.Pr_nameFr ??= Pick(trans, "Name", "fr"); c.Pr_nameRu ??= Pick(trans, "Name", "ru"); c.Pr_nameEs ??= Pick(trans, "Name", "es"); c.Pr_nameIt ??= Pick(trans, "Name", "it");
                    translated++;
                    if (translated % 10 == 0) await db.SaveChangesAsync();
                }
                await db.SaveChangesAsync();
                sb.AppendLine($"Kategoriler — Toplam: {items.Count}, Çevrildi: {translated}, Atlandı: {skipped}");
                return (translated, skipped);
            });
        }

        public async Task<(int total, int translated, int skipped, string log)> TranslateAllPagesAsync(int maxItems = 200)
        {
            using var db = new NatraDbContext();
            // Page entity'sini Raw ADO.NET ile yükle (NULL int crash bypass)
            var items = new List<GioNextB2C.Db.Entities.Concrete.Page>();
            var conn = db.Database.GetDbConnection();
            if (conn.State != System.Data.ConnectionState.Open) await conn.OpenAsync();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT `PageID`,`PageName`,`PageContent`,`PageNameEn`,`PageNameAr` FROM `Page` ORDER BY `PageID` LIMIT " + maxItems + ";";
                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    items.Add(new GioNextB2C.Db.Entities.Concrete.Page
                    {
                        PageID = r.IsDBNull(0) ? 0 : Convert.ToInt32(r.GetValue(0)),
                        PageName = r.IsDBNull(1) ? null : r.GetString(1),
                        PageContent = r.IsDBNull(2) ? null : r.GetString(2),
                        PageNameEn = r.IsDBNull(3) ? null : r.GetString(3),
                        PageNameAr = r.IsDBNull(4) ? null : r.GetString(4),
                    });
                }
            }
            return await TranslateLoop(items.Count, async (sb) =>
            {
                int translated = 0, skipped = 0;
                foreach (var p in items)
                {
                    if (!string.IsNullOrEmpty(p.PageNameEn) && !string.IsNullOrEmpty(p.PageNameAr)) { skipped++; continue; }
                    var fields = new Dictionary<string, string>();
                    if (!string.IsNullOrWhiteSpace(p.PageName)) fields["PageName"] = p.PageName;
                    if (!string.IsNullOrWhiteSpace(p.PageContent)) fields["PageContent"] = p.PageContent;
                    if (fields.Count == 0) { skipped++; continue; }

                    var trans = await _content.TranslateBulkAsync(fields, "tr", "Page", p.PageID);
                    using var upd = conn.CreateCommand();
                    upd.CommandText = @"UPDATE `Page` SET
                        `PageNameEn`=COALESCE(`PageNameEn`,@nEn),`PageContentEn`=COALESCE(`PageContentEn`,@cEn),
                        `PageNameAr`=COALESCE(`PageNameAr`,@nAr),`PageContentAr`=COALESCE(`PageContentAr`,@cAr),
                        `PageNameDe`=COALESCE(`PageNameDe`,@nDe),`PageContentDe`=COALESCE(`PageContentDe`,@cDe),
                        `PageNameFr`=COALESCE(`PageNameFr`,@nFr),`PageContentFr`=COALESCE(`PageContentFr`,@cFr),
                        `PageNameRu`=COALESCE(`PageNameRu`,@nRu),`PageContentRu`=COALESCE(`PageContentRu`,@cRu),
                        `PageNameEs`=COALESCE(`PageNameEs`,@nEs),`PageContentEs`=COALESCE(`PageContentEs`,@cEs),
                        `PageNameIt`=COALESCE(`PageNameIt`,@nIt),`PageContentIt`=COALESCE(`PageContentIt`,@cIt)
                        WHERE `PageID`=@id;";
                    void addStr(string name, string val)
                    {
                        var pp = upd.CreateParameter(); pp.ParameterName = name; pp.DbType = System.Data.DbType.String; pp.Value = (object)val ?? ""; upd.Parameters.Add(pp);
                    }
                    addStr("@nEn", Pick(trans, "PageName", "en")); addStr("@cEn", Pick(trans, "PageContent", "en"));
                    addStr("@nAr", Pick(trans, "PageName", "ar")); addStr("@cAr", Pick(trans, "PageContent", "ar"));
                    addStr("@nDe", Pick(trans, "PageName", "de")); addStr("@cDe", Pick(trans, "PageContent", "de"));
                    addStr("@nFr", Pick(trans, "PageName", "fr")); addStr("@cFr", Pick(trans, "PageContent", "fr"));
                    addStr("@nRu", Pick(trans, "PageName", "ru")); addStr("@cRu", Pick(trans, "PageContent", "ru"));
                    addStr("@nEs", Pick(trans, "PageName", "es")); addStr("@cEs", Pick(trans, "PageContent", "es"));
                    addStr("@nIt", Pick(trans, "PageName", "it")); addStr("@cIt", Pick(trans, "PageContent", "it"));
                    var pid = upd.CreateParameter(); pid.ParameterName = "@id"; pid.DbType = System.Data.DbType.Int32; pid.Value = p.PageID; upd.Parameters.Add(pid);
                    await upd.ExecuteNonQueryAsync();
                    translated++;
                }
                sb.AppendLine($"Sayfalar — Toplam: {items.Count}, Çevrildi: {translated}, Atlandı: {skipped}");
                return (translated, skipped);
            });
        }
    }
}
