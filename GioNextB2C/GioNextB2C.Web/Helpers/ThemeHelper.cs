using System;
using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Tema (ThemeProfile) çözümleme ve CSS değişkeni üretimi — hem `_view.cshtml`
    /// hem `_view-frues.cshtml` bu tek kaynağı kullanır.
    ///
    /// Daha önce renk hesapları `_view-frues.cshtml`'in `@functions` bloğundaydı ve
    /// profil yalnızca `ViewBag.PreviewThemeProfile` (önizleme) doluysa çözülüyordu;
    /// bu yüzden normal trafikte hiçbir tema rengi uygulanmıyordu.
    /// </summary>
    public static class ThemeHelper
    {
        // ---------------------------------------------------------------- renk yardımcıları

        /// <summary>Hex → YIQ parlaklık. Açık zemin (>=150) ise koyu metin, koyu zemin ise açık metin.</summary>
        public static string Contrast(string hex, string lightText = "#ffffff", string darkText = "#1a1a1a")
        {
            var rgb = ToRgb(hex);
            if (rgb == null) return lightText;
            double yiq = (rgb[0] * 299 + rgb[1] * 587 + rgb[2] * 114) / 1000.0;
            return yiq >= 150 ? darkText : lightText;
        }

        /// <summary>İki rengin Euclidean RGB uzaklığı (0-441). Düşük = birbirine yakın.</summary>
        public static double RgbDistance(string a, string b)
        {
            var x = ToRgb(a); var y = ToRgb(b);
            if (x == null || y == null) return 999;
            return Math.Sqrt(Math.Pow(x[0] - y[0], 2) + Math.Pow(x[1] - y[1], 2) + Math.Pow(x[2] - y[2], 2));
        }

        /// <summary>Rengi beyaza doğru karıştırır (0..1). Koyu markaları koyu zeminde okunur yapmak için.</summary>
        public static string Lighten(string hex, double amount)
        {
            var rgb = ToRgb(hex);
            if (rgb == null) return hex;
            amount = Math.Clamp(amount, 0, 1);
            return string.Format("#{0:x2}{1:x2}{2:x2}",
                (int)Math.Round(rgb[0] + (255 - rgb[0]) * amount),
                (int)Math.Round(rgb[1] + (255 - rgb[1]) * amount),
                (int)Math.Round(rgb[2] + (255 - rgb[2]) * amount));
        }

        /// <summary>Rengin YIQ parlaklığı (0-255). Koyu zeminde soluk kalan markaları bulmak için.</summary>
        public static double Luminance(string hex)
        {
            var rgb = ToRgb(hex);
            if (rgb == null) return 255;
            return (rgb[0] * 299 + rgb[1] * 587 + rgb[2] * 114) / 1000.0;
        }

        private static int[] ToRgb(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return null;
            var h = hex.Trim().TrimStart('#');
            if (h.Length == 3) h = string.Concat(h[0], h[0], h[1], h[1], h[2], h[2]);
            if (h.Length != 6) return null;
            try
            {
                return new[]
                {
                    Convert.ToInt32(h.Substring(0, 2), 16),
                    Convert.ToInt32(h.Substring(2, 2), 16),
                    Convert.ToInt32(h.Substring(4, 2), 16)
                };
            }
            catch { return null; }
        }

        // ---------------------------------------------------------------- profil çözümleme

        // Aktif profil her istekte iki layout tarafından ayrı ayrı sorgulanıyordu.
        // Uzak MySQL'e gereksiz bağlantı baskısı yapmamak için kısa ömürlü önbellek.
        private static ThemeProfile _cachedProfile;
        private static string _cacheKey;
        private static DateTime _cacheUntil = DateTime.MinValue;
        private static readonly object _cacheLock = new object();
        private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

        // Settings her istekte _ViewStart + layout tarafından ayrı ayrı okunuyordu.
        private static Settings _cachedSettings;
        private static DateTime _settingsCacheUntil = DateTime.MinValue;

        /// <summary>Admin temayı değiştirdiğinde önbelleği düşürür.</summary>
        public static void InvalidateCache()
        {
            lock (_cacheLock)
            {
                _cacheUntil = DateTime.MinValue; _cachedProfile = null; _cacheKey = null;
                _settingsCacheUntil = DateTime.MinValue; _cachedSettings = null;
            }
        }

        /// <summary>
        /// Settings satırını kısa süreli önbellekle döner. Tema kararı her istekte
        /// birden fazla kez gerektiği için uzak MySQL'e tekrar tekrar gidilmez.
        /// </summary>
        public static Settings GetSettingsCached(NatraDbContext db)
        {
            lock (_cacheLock)
            {
                if (_cachedSettings != null && DateTime.UtcNow < _settingsCacheUntil) return _cachedSettings;
            }
            try
            {
                var s = db.Settings.AsNoTracking().FirstOrDefault();
                if (s != null)
                {
                    lock (_cacheLock) { _cachedSettings = s; _settingsCacheUntil = DateTime.UtcNow.Add(CacheTtl); }
                }
                return s;
            }
            catch
            {
                lock (_cacheLock) { return _cachedSettings; }
            }
        }

        /// <summary>
        /// Settings'i önbellekten döner; gerekirse kendi kısa ömürlü context'ini açıp kapatır.
        /// Layout'lar bu sürümü kullanır — daha önce her istekte dispose edilmeyen bir
        /// NatraDbContext açılıyor ve bağlantı havuzu tükeniyordu.
        /// </summary>
        public static Settings GetSettings()
        {
            lock (_cacheLock)
            {
                if (_cachedSettings != null && DateTime.UtcNow < _settingsCacheUntil) return _cachedSettings;
            }
            try
            {
                using var db = new NatraDbContext();
                return GetSettingsCached(db);
            }
            catch
            {
                lock (_cacheLock) { return _cachedSettings; }
            }
        }

        /// <summary>Aktif profili önbellekten döner; gerekirse kendi context'ini açar.</summary>
        public static ThemeProfile ResolveActiveProfile(object previewProfile = null)
        {
            if (previewProfile is ThemeProfile preview) return preview;
            lock (_cacheLock)
            {
                if (_cachedProfile != null && DateTime.UtcNow < _cacheUntil) return _cachedProfile;
            }
            try
            {
                using var db = new NatraDbContext();
                return ResolveActiveProfile(db, GetSettingsCached(db), null);
            }
            catch
            {
                lock (_cacheLock) { return _cachedProfile; }
            }
        }

        /// <summary>
        /// Tema koduna göre storefront layout'unu seçer (Frues mi legacy mi).
        /// `_ViewStart` bunu kullanır; sonuç önbellekli olduğu için istek başına sorgu yapmaz.
        /// </summary>
        public static string ResolveLayout()
        {
            try
            {
                var settings = GetSettings();
                var code = settings?.Theme;
                if (string.IsNullOrWhiteSpace(code) && settings?.ActiveThemeProfileId != null)
                {
                    code = ResolveActiveProfile()?.Code;
                }
                if (!string.IsNullOrWhiteSpace(code) && code.StartsWith("frues", StringComparison.OrdinalIgnoreCase))
                    return "~/Views/_view-frues.cshtml";
            }
            catch { /* varsayılan layout */ }
            return "~/Views/_view.cshtml";
        }

        /// <summary>
        /// Aktif tema profilini çözer. Öncelik: önizleme override → Settings.ActiveThemeProfileId
        /// → Settings.Theme == ThemeProfile.Code. Hiçbiri tutmazsa null.
        /// </summary>
        public static ThemeProfile ResolveActiveProfile(NatraDbContext db, Settings settings, object previewProfile = null)
        {
            if (previewProfile is ThemeProfile preview) return preview;
            if (db == null || settings == null) return null;

            var key = (settings.ActiveThemeProfileId?.ToString() ?? "-") + "|" + (settings.Theme ?? "-");
            lock (_cacheLock)
            {
                if (_cachedProfile != null && _cacheKey == key && DateTime.UtcNow < _cacheUntil)
                    return _cachedProfile;
            }

            try
            {
                ThemeProfile found = null;
                if (settings.ActiveThemeProfileId.HasValue)
                {
                    found = db.ThemeProfile.AsNoTracking()
                              .FirstOrDefault(t => t.ThemeProfileId == settings.ActiveThemeProfileId.Value);
                }
                if (found == null && !string.IsNullOrWhiteSpace(settings.Theme))
                {
                    found = db.ThemeProfile.AsNoTracking().FirstOrDefault(t => t.Code == settings.Theme);
                }
                if (found != null)
                {
                    lock (_cacheLock) { _cachedProfile = found; _cacheKey = key; _cacheUntil = DateTime.UtcNow.Add(CacheTtl); }
                }
                return found;
            }
            catch
            {
                // Tema çözülemezse (ör. anlık DB erişim hatası) son bilinen profile düş;
                // yoksa statik CSS varsayılanları geçerli kalır.
                lock (_cacheLock) { return _cachedProfile; }
            }
        }

        // ---------------------------------------------------------------- tipografi

        /// <summary>
        /// Varyant CSS dosyalarının `[data-theme]` altında tanımladığı fontlar.
        /// Profilin FontFamily'si boşsa bu harita devreye girer.
        /// </summary>
        private static readonly Dictionary<string, string> VariantFonts = new(StringComparer.OrdinalIgnoreCase)
        {
            ["frues1-classic"]  = "Poppins",
            ["frues2-discount"] = "Inter",
            ["frues3-dual"]     = "DM Sans",
            ["frues4-drama"]    = "Playfair Display",
            ["frues5-showcase"] = "Manrope"
        };

        /// <summary>FontFamily CSV'sinden ilk aileyi alır ("DM Sans, sans-serif" → "DM Sans").</summary>
        public static string FirstFontFamily(string fontFamily)
        {
            if (string.IsNullOrWhiteSpace(fontFamily)) return null;
            var first = fontFamily.Split(',')[0].Trim().Trim('\'', '"');
            return string.IsNullOrWhiteSpace(first) ? null : first;
        }

        /// <summary>Profil fontu yoksa varyant kodunun fontuna düşer.</summary>
        public static string ResolveFontFamily(ThemeProfile profile, string themeCode)
        {
            var fromProfile = FirstFontFamily(profile?.FontFamily);
            if (!string.IsNullOrWhiteSpace(fromProfile)) return fromProfile;
            if (!string.IsNullOrWhiteSpace(themeCode) && VariantFonts.TryGetValue(themeCode, out var v)) return v;
            return null;
        }

        /// <summary>
        /// Tek bir Google Fonts bağlantısı üretir. Daha önce Frues layout'u 6 aileyi
        /// (~28 dosya) sabit yüklüyor, hiçbirini profile göre seçmiyordu.
        /// </summary>
        public static string GoogleFontHref(string fontFamily)
        {
            var family = FirstFontFamily(fontFamily) ?? fontFamily;
            if (string.IsNullOrWhiteSpace(family)) return null;

            // Sistem fontları Google'da yok — istek atmaya değmez.
            var systemFonts = new[] { "SF Pro Display", "Amazon Ember", "-apple-system", "system-ui", "sans-serif", "serif" };
            if (systemFonts.Any(f => string.Equals(f, family, StringComparison.OrdinalIgnoreCase))) return null;

            return $"https://fonts.googleapis.com/css2?family={Uri.EscapeDataString(family).Replace("%20", "+")}:wght@300;400;500;600;700;800;900&display=swap";
        }

        // ---------------------------------------------------------------- buton biçimi

        /// <summary>ThemeProfile.ButtonStyle → CSS border-radius.</summary>
        public static string ButtonRadius(string buttonStyle) => (buttonStyle ?? "").ToLowerInvariant() switch
        {
            "pill" => "999px",
            "round" => "999px",
            "rounded" => "12px",
            "card" => "10px",
            "square" => "0",
            "dark" => "0",
            _ => "6px"
        };

        // ---------------------------------------------------------------- CSS değişkenleri

        /// <summary>
        /// Moddan BAĞIMSIZ token'lar: ham palet, tipografi, buton yarıçapı ve
        /// her iki mod için önceden hesaplanmış CTA metin renkleri.
        /// `:root` üzerine basılır; koyu mod bloğu bunlardan türetir.
        /// </summary>
        public static Dictionary<string, string> BuildBaseVariables(ThemeProfile profile, string themeCode)
        {
            var v = new Dictionary<string, string>();
            if (profile == null) return v;

            var isDark = profile.IsDark;
            var bg = Blank(profile.BackgroundColor) ? (isDark ? "#1a1a1a" : "#ffffff") : profile.BackgroundColor;
            var primary = Blank(profile.PrimaryColor) ? "#6b8e5a" : profile.PrimaryColor;
            var accent = Blank(profile.AccentColor) ? primary : profile.AccentColor;
            var secondary = Blank(profile.SecondaryColor) ? (isDark ? "#252531" : "#fafaf7") : profile.SecondaryColor;

            v["--brand-primary"] = primary;
            v["--brand-secondary"] = secondary;
            v["--brand-accent"] = accent;
            v["--brand-bg"] = bg;
            // Koyu zeminde soluk kalan koyu markaları açığa çeker
            v["--brand-tinted"] = Luminance(primary) < 90 ? Lighten(primary, 0.30) : primary;

            v["--cta-radius"] = ButtonRadius(profile.ButtonStyle);

            // CSS'te YIQ hesaplanamaz — iki mod için burada hesaplanır
            var accentOnDark = Luminance(accent) < 90 ? Lighten(accent, 0.32) : accent;
            v["--cta-color-light"] = Contrast(accent);
            v["--cta-color-dark"] = Contrast(accentOnDark);

            var font = ResolveFontFamily(profile, themeCode);
            if (!string.IsNullOrWhiteSpace(font))
                v["--font"] = $"'{font}', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif";

            return v;
        }

        /// <summary>
        /// Yalnızca AÇIK moda ait türevler. `:root:not([data-color-scheme="dark"])`
        /// altına basılır ki koyu mod bloğunu ezmesin — profilin açık renkleri
        /// koyu modda uygulanırsa sayfa beyaz kalıyordu.
        /// </summary>
        public static Dictionary<string, string> BuildLightVariables(ThemeProfile profile, string themeCode)
        {
            var all = BuildCssVariables(profile, themeCode);
            var baseKeys = BuildBaseVariables(profile, themeCode).Keys;
            var v = new Dictionary<string, string>();
            foreach (var kv in all)
            {
                if (baseKeys.Contains(kv.Key)) continue;
                v[kv.Key] = kv.Value;
            }
            return v;
        }

        /// <summary>
        /// Profilden hem açık hem koyu mod için token sözlüğü üretir.
        /// CSS'te YIQ kontrastı hesaplanamadığı için CTA metin rengi iki mod için
        /// burada hesaplanır; CSS `--cta-color`'ı moda göre seçer.
        /// </summary>
        public static Dictionary<string, string> BuildCssVariables(ThemeProfile profile, string themeCode)
        {
            var vars = new Dictionary<string, string>();
            if (profile == null) return vars;

            var isDark = profile.IsDark;
            var bg = Blank(profile.BackgroundColor) ? (isDark ? "#1a1a1a" : "#ffffff") : profile.BackgroundColor;
            var primary = Blank(profile.PrimaryColor) ? "#6b8e5a" : profile.PrimaryColor;
            var accent = Blank(profile.AccentColor) ? primary : profile.AccentColor;
            var secondary = Blank(profile.SecondaryColor) ? (isDark ? "#252531" : "#fafaf7") : profile.SecondaryColor;

            // Ham palet — semantic token'lar CSS tarafında bunlardan türetilir
            vars["--brand-primary"] = primary;
            vars["--brand-secondary"] = secondary;
            vars["--brand-accent"] = accent;
            vars["--brand-bg"] = bg;

            vars["--primary"] = primary;
            vars["--secondary"] = secondary;
            vars["--accent"] = accent;
            vars["--body-bg"] = bg;

            var textPrimary = Blank(profile.TextColor) ? Contrast(bg, "#f5f5f0", "#1a1a1a") : profile.TextColor;
            vars["--text-primary"] = textPrimary;
            vars["--text-secondary"] = isDark ? "#b9b9b3" : "#555555";
            vars["--heading-color"] = Blank(profile.TextColor) ? Contrast(bg, "#ffffff", "#0f172a") : profile.TextColor;

            vars["--header-bg"] = isDark ? "rgba(20,20,30,0.85)" : "rgba(255,255,255,0.92)";
            vars["--footer-bg"] = isDark ? "#0a0a0f" : secondary;
            vars["--border-color"] = isDark ? "#2a2a32" : "#efefe9";
            vars["--card-img-bg"] = isDark ? "#2a2a32" : secondary;

            // Yüzey renkleri de profilden türetilmeli. Aksi halde koyu bir profil
            // (IsDark) açık modda seçildiğinde gövde koyu, kart/menü zemini beyaz
            // kalıyor ve profilin açık metin rengiyle birleşince okunmaz oluyordu.
            vars["--surface"] = isDark ? Lighten(bg, 0.06) : "#ffffff";
            vars["--surface-2"] = isDark ? Lighten(bg, 0.12) : secondary;
            vars["--surface-raised"] = isDark ? Lighten(bg, 0.16) : "#ffffff";
            vars["--divider"] = isDark ? Lighten(bg, 0.18) : "#f1f1ec";
            vars["--text-muted"] = isDark ? "#9a9aa2" : "#8a8a8a";
            vars["--btn-dark-bg"] = isDark ? Lighten(bg, 0.88) : "#1a1a1a";
            vars["--btn-dark-color"] = isDark ? "#14161a" : "#ffffff";

            // Eyebrow: primary hero zeminine (secondary) çok yakınsa okunmaz — accent'e düş
            vars["--eyebrow-color"] = RgbDistance(primary, secondary) < 80 ? accent : primary;

            vars["--cta-bg"] = accent;
            vars["--cta-radius"] = ButtonRadius(profile.ButtonStyle);

            // CTA metin rengi: koyu modda accent açığa çekildiği için ayrı hesaplanır
            var accentOnDark = Luminance(accent) < 90 ? Lighten(accent, 0.32) : accent;
            vars["--cta-color-light"] = Contrast(accent);
            vars["--cta-color-dark"] = Contrast(accentOnDark);
            vars["--cta-color"] = vars["--cta-color-light"];

            // Koyu zeminde soluk kalan koyu markaları açığa çeken türev (Faz 3 kullanır)
            vars["--brand-tinted"] = Luminance(primary) < 90 ? Lighten(primary, 0.30) : primary;

            var font = ResolveFontFamily(profile, themeCode);
            if (!string.IsNullOrWhiteSpace(font))
            {
                vars["--font"] = $"'{font}', -apple-system, BlinkMacSystemFont, 'Segoe UI', sans-serif";
            }

            // Geriye uyum — view'lardaki eski --theme-* kullanımları
            vars["--theme-primary"] = primary;
            vars["--theme-secondary"] = secondary;
            vars["--theme-accent"] = accent;
            vars["--theme-text"] = textPrimary;
            vars["--theme-bg"] = bg;

            return vars;
        }

        private static bool Blank(string s) => string.IsNullOrWhiteSpace(s);
    }
}
