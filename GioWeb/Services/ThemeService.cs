using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using GioWeb.Data;
using GioWeb.Models;

namespace GioWeb.Services;

/// <summary>
/// Bir temayı "aktif" olarak işaretler ve tüm site_settings renk / font
/// anahtarlarını tema değerlerine yazar. Site public layout'u zaten site_settings'ten
/// okuduğu için bu sayfa yenilendiğinde yeni tema görünür.
/// </summary>
public class ThemeService
{
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;
    private readonly SiteSettingsService _settingsSvc;

    public ThemeService(IDbContextFactory<GioWebDbContext> dbFactory, SiteSettingsService settingsSvc)
    {
        _dbFactory = dbFactory;
        _settingsSvc = settingsSvc;
    }

    public async Task<SiteTheme?> GetByIdAsync(int id)
    {
        using var db = await _dbFactory.CreateDbContextAsync();
        return await db.SiteThemes.FindAsync(id);
    }

    public async Task<List<SiteTheme>> GetAllAsync()
    {
        using var db = await _dbFactory.CreateDbContextAsync();
        return await db.SiteThemes
            .OrderByDescending(t => t.IsActive)
            .ThenByDescending(t => t.IsBuiltIn)
            .ThenBy(t => t.Name)
            .ToListAsync();
    }

    public async Task<SiteTheme?> GetActiveAsync()
    {
        using var db = await _dbFactory.CreateDbContextAsync();
        return await db.SiteThemes.FirstOrDefaultAsync(t => t.IsActive);
    }

    /// <summary>
    /// Ziyaretçiye gösterilecek temayı döner.
    /// Öncelik: Bugün bir seasonal temanın aralığındaysa o, yoksa admin'in manuel seçtiği IsActive tema.
    /// </summary>
    public async Task<SiteTheme?> GetEffectiveAsync()
    {
        using var db = await _dbFactory.CreateDbContextAsync();
        var today = DateTime.Now;

        // 1. Bayram kontrolü: IsSeasonal + IsEnabled + 4 tarih alanı da > 0 + bugünü kapsıyor
        var seasonalCandidates = await db.SiteThemes
            .Where(t => t.IsSeasonal && t.IsEnabled
                     && t.StartMonth > 0 && t.StartDay > 0
                     && t.EndMonth > 0   && t.EndDay > 0)
            .ToListAsync();

        var activeSeasonal = seasonalCandidates.FirstOrDefault(t => IsInSeasonalRange(today, t));
        if (activeSeasonal != null) return activeSeasonal;

        // 2. Fallback: manuel seçim
        return await db.SiteThemes.FirstOrDefaultAsync(t => t.IsActive);
    }

    /// <summary>
    /// Bugün temanın tarih aralığında mı? Yıl geçişli (Start > End) durumu da handle eder.
    /// Örn. 12/20 - 1/7: 28 Aralık → true, 3 Ocak → true, 9 Ocak → false.
    /// </summary>
    public static bool IsInSeasonalRange(DateTime today, SiteTheme t)
    {
        if (t.StartMonth <= 0 || t.StartDay <= 0 || t.EndMonth <= 0 || t.EndDay <= 0)
            return false;

        int m = today.Month, d = today.Day;

        bool wraps = t.StartMonth > t.EndMonth
                  || (t.StartMonth == t.EndMonth && t.StartDay > t.EndDay);

        bool afterStart = m > t.StartMonth || (m == t.StartMonth && d >= t.StartDay);
        bool beforeEnd  = m < t.EndMonth   || (m == t.EndMonth   && d <= t.EndDay);

        return wraps ? (afterStart || beforeEnd) : (afterStart && beforeEnd);
    }

    /// <summary>
    /// MP3/OGG/M4A dosyasını wwwroot/uploads/music/ altına kaydeder ve public URL'yi döner.
    /// Diğer upload'lardaki pattern ile aynı — Guid isimlendirme, try/catch çağıran tarafta.
    /// </summary>
    public async Task<string> UploadMusicAsync(IBrowserFile file, string webRootPath, long maxSizeBytes = 15 * 1024 * 1024)
    {
        var ext = Path.GetExtension(file.Name);
        if (string.IsNullOrWhiteSpace(ext)) ext = ".mp3";

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var uploadDir = Path.Combine(webRootPath, "uploads", "music");
        if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

        var fullPath = Path.Combine(uploadDir, fileName);

        using var stream = file.OpenReadStream(maxSizeBytes);
        using var fs = File.Create(fullPath);
        await stream.CopyToAsync(fs);

        return $"/uploads/music/{fileName}";
    }

    public async Task ApplyAsync(int themeId)
    {
        using var db = await _dbFactory.CreateDbContextAsync();
        var theme = await db.SiteThemes.FindAsync(themeId)
                    ?? throw new InvalidOperationException($"Theme {themeId} not found.");

        // Tüm temalardaki IsActive bayrağını sıfırla
        await db.SiteThemes
            .Where(t => t.IsActive && t.Id != theme.Id)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.IsActive, false));

        theme.IsActive = true;
        await db.SaveChangesAsync();

        // site_settings'e tema değerlerini yaz (renk + font + layout varyantları)
        var mapping = new Dictionary<string, string>
        {
            ["site_accent_color"]    = theme.AccentColor,
            ["site_secondary_color"] = theme.SecondaryColor,
            ["site_text_color"]      = theme.TextColor,
            ["site_heading_color"]   = theme.HeadingColor,
            ["PageHeaderBgColor"]    = theme.HeaderBgColor,
            ["site_font_family"]     = theme.FontFamily,
            ["site_font_size"]       = theme.FontSize.ToString(),
            // Tema preset'i layout/hero/footer kompozisyonunu da paketler.
            ["site_layout_variant"]   = theme.LayoutVariant.ToString(),
            ["site_hero_variant"]     = theme.HeroVariant.ToString(),
            ["site_products_variant"] = theme.ProductsVariant.ToString(),
            ["site_footer_variant"]   = theme.FooterVariant.ToString()
        };

        foreach (var (key, value) in mapping)
        {
            var existing = await db.SiteSettings.FirstOrDefaultAsync(s => s.Key == key);
            if (existing != null) existing.Value = value;
            else db.SiteSettings.Add(new SiteSetting { Key = key, Value = value });
        }
        await db.SaveChangesAsync();

        // Cache'i yenile ki public layout anında yeni değerleri okusun
        await _settingsSvc.RefreshCacheAsync();
    }

    public async Task<SiteTheme> SaveAsync(SiteTheme theme)
    {
        using var db = await _dbFactory.CreateDbContextAsync();

        if (string.IsNullOrWhiteSpace(theme.Slug))
        {
            theme.Slug = Slugify(theme.Name);
        }

        if (theme.Id == 0)
        {
            // Slug çakışma koruması
            var baseSlug = theme.Slug;
            var i = 1;
            while (await db.SiteThemes.AnyAsync(t => t.Slug == theme.Slug))
            {
                theme.Slug = $"{baseSlug}-{++i}";
            }
            theme.IsBuiltIn = false; // kullanıcı tarafından eklenen silinebilir
            theme.CreatedAt = DateTime.UtcNow;
            db.SiteThemes.Add(theme);
        }
        else
        {
            var existing = await db.SiteThemes.FindAsync(theme.Id);
            if (existing == null) throw new InvalidOperationException($"Theme {theme.Id} not found.");

            existing.Name           = theme.Name;
            existing.IconEmoji      = theme.IconEmoji;
            existing.AccentColor    = theme.AccentColor;
            existing.SecondaryColor = theme.SecondaryColor;
            existing.TextColor      = theme.TextColor;
            existing.HeadingColor   = theme.HeadingColor;
            existing.HeaderBgColor  = theme.HeaderBgColor;
            existing.FontFamily     = theme.FontFamily;
            existing.FontSize       = theme.FontSize;

            // Seasonal alanlar
            existing.IsSeasonal = theme.IsSeasonal;
            existing.IsEnabled  = theme.IsEnabled;
            existing.StartMonth = theme.StartMonth;
            existing.StartDay   = theme.StartDay;
            existing.EndMonth   = theme.EndMonth;
            existing.EndDay     = theme.EndDay;

            // Müzik alanları
            existing.BackgroundMusicUrl = theme.BackgroundMusicUrl;
            existing.IsMusicEnabled     = theme.IsMusicEnabled;

            // Layout/Hero/Products/Footer varyantları (tema preset'i parçaları)
            existing.LayoutVariant   = theme.LayoutVariant;
            existing.HeroVariant     = theme.HeroVariant;
            existing.ProductsVariant = theme.ProductsVariant;
            existing.FooterVariant   = theme.FooterVariant;

            // Slug ve IsBuiltIn / IsActive güncellenmez (managed by ApplyAsync / seed)
            theme = existing;
        }

        await db.SaveChangesAsync();
        return theme;
    }

    public async Task DeleteAsync(int themeId)
    {
        using var db = await _dbFactory.CreateDbContextAsync();
        var theme = await db.SiteThemes.FindAsync(themeId);
        if (theme == null) return;
        if (theme.IsBuiltIn) throw new InvalidOperationException("Built-in themes cannot be deleted.");
        if (theme.IsActive)  throw new InvalidOperationException("Active theme cannot be deleted. Apply another theme first.");
        db.SiteThemes.Remove(theme);
        await db.SaveChangesAsync();
    }

    private static string Slugify(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return Guid.NewGuid().ToString("N")[..8];
        return input.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("ı", "i").Replace("ö", "o").Replace("ü", "u")
            .Replace("ç", "c").Replace("ş", "s").Replace("ğ", "g")
            .Replace("İ", "i");
    }
}
