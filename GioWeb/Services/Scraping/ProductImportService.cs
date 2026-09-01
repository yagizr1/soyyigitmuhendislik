using Microsoft.EntityFrameworkCore;
using GioWeb.Data;
using GioWeb.Models;

namespace GioWeb.Services.Scraping;

/// <summary>
/// Çekilen ürünleri kataloğa <b>taslak (IsActive=false)</b> olarak aktarır:
/// görsel indirir, mükerrer kontrolü yapar, Product satırı oluşturur.
/// </summary>
public class ProductImportService
{
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;
    private readonly IWebHostEnvironment _env;
    private readonly IHttpClientFactory _httpFactory;

    public ProductImportService(
        IDbContextFactory<GioWebDbContext> dbFactory,
        IWebHostEnvironment env,
        IHttpClientFactory httpFactory)
    {
        _dbFactory = dbFactory;
        _env = env;
        _httpFactory = httpFactory;
    }

    /// <summary>Markaya ait Brand kaydını bulur; yoksa oluşturur. Brand.Id döner.</summary>
    public async Task<int> EnsureBrandAsync(IBrandScraper scraper, CancellationToken ct = default)
    {
        using var db = await _dbFactory.CreateDbContextAsync(ct);
        var brand = await db.Brands.FirstOrDefaultAsync(b => b.Slug == scraper.BrandKey, ct);
        if (brand == null)
        {
            brand = new Brand
            {
                Name = scraper.DisplayName,
                Slug = scraper.BrandKey,
                ImageUrl = "",
                WebsiteUrl = scraper.WebsiteUrl,
                IsActive = true
            };
            db.Brands.Add(brand);
            await db.SaveChangesAsync(ct);
        }
        else if (string.IsNullOrEmpty(brand.WebsiteUrl))
        {
            brand.WebsiteUrl = scraper.WebsiteUrl;
            await db.SaveChangesAsync(ct);
        }
        return brand.Id;
    }

    /// <summary>
    /// Seçilen ürünleri verilen iç kategoriye taslak olarak aktarır.
    /// Mükerrerler (aynı BrandId + ExternalUrl/ProductCode) atlanır.
    /// </summary>
    public async Task<ImportResult> ImportAsync(
        int brandId,
        int categoryId,
        IReadOnlyList<ScrapedProduct> products,
        IProgress<ImportProgress>? progress,
        CancellationToken ct,
        bool importAsActive = false,
        IBrandScraper? scraper = null,
        string nameTemplate = "asis",
        string? sourceCategoryName = null)
    {
        var result = new ImportResult();
        var prog = new ImportProgress { Total = products.Count };

        using var db = await _dbFactory.CreateDbContextAsync(ct);

        // Ad şablonu için kategori adı.
        // Öncelik MARKANIN kategori adı (örn. Topçu Kardeşler → "Ara Parçalar");
        // verilmediyse iç kategoriye düş (örn. "Ferforje").
        string? categoryName = null;
        if (nameTemplate != "asis")
        {
            categoryName = !string.IsNullOrWhiteSpace(sourceCategoryName)
                ? sourceCategoryName.Trim()
                : await db.Categories.IgnoreQueryFilters().Where(c => c.Id == categoryId)
                    .Select(c => c.NameTr ?? c.NameEn ?? "")
                    .FirstOrDefaultAsync(ct);
        }

        // Markanın mevcut ürün URL'leri — alt ürün ilişkilendirmede kullanılır.
        var existingUrls = new HashSet<string>(
            await db.Products.IgnoreQueryFilters()
                .Where(p => p.BrandId == brandId && p.ExternalUrl != null)
                .Select(p => p.ExternalUrl!)
                .ToListAsync(ct),
            StringComparer.OrdinalIgnoreCase);
        // Mükerrer ana ürün = aynı marka + aynı İÇ kategori + aynı ad.
        // Aynı ürün farklı bir iç kategoriye eşlenirse yeni ürün olarak eklenir.
        var existingInCategory = new HashSet<string>(
            await db.Products.IgnoreQueryFilters()
                .Where(p => p.BrandId == brandId && p.CategoryId == categoryId && p.NameTr != null)
                .Select(p => p.NameTr!)
                .ToListAsync(ct),
            StringComparer.OrdinalIgnoreCase);
        var existingSlugs = new HashSet<string>(
            await db.Products.IgnoreQueryFilters().Where(p => p.Slug != null).Select(p => p.Slug!).ToListAsync(ct),
            StringComparer.OrdinalIgnoreCase);

        foreach (var sp in products)
        {
            ct.ThrowIfCancellationRequested();

            // Şablona göre ürün adını dönüştür (örn. "TK 206" → "TK 206 — Yapraklı Kare Motifler").
            // Orijinal sp.Name asis modunda olduğu gibi kalır.
            var originalName = sp.Name;
            sp.Name = ApplyNameTemplate(originalName, categoryName, nameTemplate);
            prog.CurrentItem = sp.Name;
            prog.Done++;

            try
            {
                // Aynı marka + aynı iç kategori + aynı ad varsa atla.
                if (!string.IsNullOrEmpty(sp.Name) && existingInCategory.Contains(sp.Name))
                {
                    result.Skipped++;
                    prog.Skipped++;
                    continue;
                }

                // ---- Ana ürün ----
                var master = BuildProduct(sp, categoryId, brandId, importAsActive, true, existingSlugs);

                // Galeri görselleri (kullanıcının seçtikleri); seçim yoksa listeleme görseli.
                // Ana görsel önce gelir; ImageUrl ilk öğeden atanır.
                var selectedImages = sp.Images.Where(i => i.Selected)
                    .OrderByDescending(i => i.IsMain)
                    .Select(i => i.Url).ToList();
                if (selectedImages.Count == 0 && !string.IsNullOrEmpty(sp.ImageUrl))
                    selectedImages.Add(sp.ImageUrl!);

                var galleryUrls = new List<string>();
                foreach (var src in selectedImages)
                {
                    var local = await DownloadImageAsync(src, ct, scraper);
                    if (local != null) galleryUrls.Add(local);
                }
                master.ImageUrl = galleryUrls.FirstOrDefault();
                // Galeri = ana görsel HARİÇ ek görseller (tekrar olmasın).
                var sortOrder = 1;
                foreach (var g in galleryUrls.Skip(1))
                    master.Images.Add(new ProductImage { ImageUrl = g, SortOrder = sortOrder++ });

                db.Products.Add(master);
                await db.SaveChangesAsync(ct);
                if (!string.IsNullOrEmpty(sp.ProductUrl)) existingUrls.Add(sp.ProductUrl);
                if (!string.IsNullOrEmpty(sp.Name)) existingInCategory.Add(sp.Name);
                result.Created++;
                prog.Created++;

                // ---- Koleksiyon ürünleri → alt ürün (IsMaster=false) ----
                // Alt ürünler ana ürünün seçenekleridir; her zaman aktif eklenir ki
                // ana ürün sayfasında "Seçenekler ve Modeller"de görünebilsinler.
                var familyIds = new List<int> { master.Id };
                foreach (var ci in sp.CollectionItems.Where(c => c.Selected))
                {
                    ct.ThrowIfCancellationRequested();
                    if (!string.IsNullOrEmpty(ci.ProductUrl) && existingUrls.Contains(ci.ProductUrl))
                    {
                        var existingSub = await db.Products.IgnoreQueryFilters()
                            .FirstOrDefaultAsync(p => p.BrandId == brandId && p.ExternalUrl == ci.ProductUrl, ct);
                        if (existingSub != null) familyIds.Add(existingSub.Id);
                        continue;
                    }
                    var sub = BuildProduct(ci, categoryId, brandId, true, false, existingSlugs);
                    sub.ImageUrl = await DownloadImageAsync(ci.ImageUrl, ct, scraper);
                    db.Products.Add(sub);
                    await db.SaveChangesAsync(ct);
                    familyIds.Add(sub.Id);
                    if (!string.IsNullOrEmpty(ci.ProductUrl)) existingUrls.Add(ci.ProductUrl);
                    result.Created++;
                }

                // Aile üyelerini karşılıklı ilişkilendir (her üye diğerlerini görsün).
                if (familyIds.Count > 1)
                {
                    var existingLinks = await db.ProductAlternatives
                        .Where(x => familyIds.Contains(x.ProductId))
                        .Select(x => new { x.ProductId, x.AlternativeProductId })
                        .ToListAsync(ct);
                    var linkSet = new HashSet<(int, int)>(existingLinks.Select(l => (l.ProductId, l.AlternativeProductId)));
                    foreach (var a in familyIds)
                        foreach (var b in familyIds)
                        {
                            if (a == b || linkSet.Contains((a, b))) continue;
                            db.ProductAlternatives.Add(new ProductAlternative { ProductId = a, AlternativeProductId = b });
                            linkSet.Add((a, b));
                        }
                    await db.SaveChangesAsync(ct);
                }
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex)
            {
                db.ChangeTracker.Clear();
                result.Failed++;
                prog.Failed++;
                result.Errors.Add($"{sp.Name}: {ex.Message}");
            }
            finally
            {
                progress?.Report(prog);
            }
        }

        return result;
    }

    /// <summary>
    /// Aktarım ad şablonunu uygular. <c>asis</c>: olduğu gibi. <c>name-cat</c>: "Ad — Kategori".
    /// <c>cat-name</c>: "Kategori — Ad". Ad zaten kategori adını içeriyorsa tekrar eklenmez.
    /// </summary>
    private static string ApplyNameTemplate(string? name, string? categoryName, string template)
    {
        name = (name ?? "").Trim();
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(categoryName) || template == "asis")
            return name;
        if (name.Contains(categoryName, StringComparison.OrdinalIgnoreCase))
            return name;
        return template switch
        {
            "name-cat" => $"{name} — {categoryName}",
            "cat-name" => $"{categoryName} — {name}",
            _ => name
        };
    }

    private Product BuildProduct(ScrapedProduct sp, int categoryId, int brandId,
        bool active, bool isMaster, HashSet<string> slugs)
    {
        return new Product
        {
            NameTr = sp.Name,
            NameEn = sp.Name,
            DescTr = sp.Description ?? "",
            DescEn = "", DescDe = "", DescFr = "",
            DescEs = "", DescIt = "", DescPt = "", DescAr = "",
            Slug = UniqueSlug(sp.Name, sp.ExternalId, slugs),
            CategoryId = categoryId,
            BrandId = brandId,
            ProductCode = sp.Code,
            ExternalUrl = sp.ProductUrl,
            IsActive = active,
            IsMaster = isMaster,
            // Kanal: içe aktarma kurumsal sitenin işi, ürün mağazaya çıkmaz.
            // `products` tablosu paylaşıldığı için bunu açıkça yazıyoruz — mağaza
            // bayrağı `B2C` bu entity'de yok, kolonun DB varsayılanı (0) geçerli olur.
            ShowOnWeb = true,
            CreatedAt = DateTime.UtcNow
        };
    }

    private string UniqueSlug(string name, string externalId, HashSet<string> taken)
    {
        var baseSlug = BrandScraperBase.Slugify(name);
        if (string.IsNullOrEmpty(baseSlug)) baseSlug = BrandScraperBase.Slugify(externalId);
        if (string.IsNullOrEmpty(baseSlug)) baseSlug = "urun";

        var slug = baseSlug;
        var n = 2;
        while (!taken.Add(slug))
            slug = $"{baseSlug}-{n++}";
        return slug;
    }

    /// <summary>
    /// Görseli indirip wwwroot/uploads/products altına kaydeder; yerel URL döner.
    /// Scraper kendi <see cref="IBrandScraper.DownloadImageAsync"/>'inden byte döndürürse
    /// (login arkasındaki B2B portallar için) onu kullanırız; aksi halde "scraper" HttpClient.
    /// </summary>
    private async Task<string?> DownloadImageAsync(string? url, CancellationToken ct, IBrandScraper? scraper = null)
    {
        if (string.IsNullOrWhiteSpace(url) || !url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
            return null;
        try
        {
            byte[]? bytes = null;
            string contentType = "";
            if (scraper != null)
            {
                bytes = await scraper.DownloadImageAsync(url, ct);
                // Scraper byte döndürdüyse Content-Type bilmiyoruz; URL uzantısına bakacağız.
            }
            if (bytes == null)
            {
                var client = _httpFactory.CreateClient("scraper");
                using var resp = await client.GetAsync(url, ct);
                if (!resp.IsSuccessStatusCode) return null;
                contentType = resp.Content.Headers.ContentType?.MediaType ?? "";
                if (!contentType.StartsWith("image", StringComparison.OrdinalIgnoreCase)) return null;
                bytes = await resp.Content.ReadAsByteArrayAsync(ct);
            }
            if (bytes.Length == 0 || bytes.Length > 10 * 1024 * 1024) return null;

            // Uzantı: HTTP header'ı varsa onu, yoksa URL'in uzantısını kullan.
            var ext = contentType.ToLowerInvariant() switch
            {
                "image/png" => ".png",
                "image/webp" => ".webp",
                "image/gif" => ".gif",
                "image/jpeg" or "image/jpg" => ".jpg",
                _ => GuessExtFromUrl(url)
            };
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var dir = Path.Combine(_env.WebRootPath, "uploads", "products");
            Directory.CreateDirectory(dir);
            await File.WriteAllBytesAsync(Path.Combine(dir, fileName), bytes, ct);
            return $"/uploads/products/{fileName}";
        }
        catch (OperationCanceledException) { throw; }
        catch
        {
            return null; // görsel indirilemese de ürün yine de oluşturulur
        }
    }

    private static string GuessExtFromUrl(string url)
    {
        var path = url.Split('?')[0].ToLowerInvariant();
        if (path.EndsWith(".png")) return ".png";
        if (path.EndsWith(".webp")) return ".webp";
        if (path.EndsWith(".gif")) return ".gif";
        return ".jpg";
    }
}
