using System;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Ürün adı / açıklama gibi multi-lang alanları için culture'a göre seçim — fallback: TR.
    /// </summary>
    public static class ProductLocalizationExtensions
    {
        private static string Pick(string preferred, string fallback)
            => string.IsNullOrWhiteSpace(preferred) ? fallback : preferred;

        public static string GetLocalizedName(this Products p, string culture)
        {
            if (p == null) return "";
            return (culture ?? "tr").ToLowerInvariant() switch
            {
                "en" => Pick(p.stokAciklamasiEn, p.stokAciklamasi),
                "ar" => Pick(p.stokAciklamasiAr, p.stokAciklamasi),
                "de" => Pick(p.stokAciklamasiDe, p.stokAciklamasi),
                "fr" => Pick(p.stokAciklamasiFr, p.stokAciklamasi),
                "ru" => Pick(p.stokAciklamasiRu, p.stokAciklamasi),
                "es" => Pick(p.stokAciklamasiEs, p.stokAciklamasi),
                "it" => Pick(p.stokAciklamasiIt, p.stokAciklamasi),
                _ => p.stokAciklamasi ?? ""
            };
        }

        public static string GetLocalizedDescription(this Products p, string culture)
        {
            if (p == null) return "";
            return (culture ?? "tr").ToLowerInvariant() switch
            {
                "en" => Pick(p.StokAciklamaB2CEn, p.StokAciklamaB2C),
                "ar" => Pick(p.StokAciklamaB2CAr, p.StokAciklamaB2C),
                "de" => Pick(p.StokAciklamaB2CDe, p.StokAciklamaB2C),
                "fr" => Pick(p.StokAciklamaB2CFr, p.StokAciklamaB2C),
                "ru" => Pick(p.StokAciklamaB2CRu, p.StokAciklamaB2C),
                "es" => Pick(p.StokAciklamaB2CEs, p.StokAciklamaB2C),
                "it" => Pick(p.StokAciklamaB2CIt, p.StokAciklamaB2C),
                _ => p.StokAciklamaB2C ?? ""
            };
        }

        /// <summary>Mevcut request culture'ını döndürür — view'larda kullanım için.</summary>
        public static string CurrentCulture(Microsoft.AspNetCore.Http.HttpContext ctx)
        {
            try
            {
                var c = ctx?.Request?.Cookies[".AspNetCore.Culture"];
                if (!string.IsNullOrEmpty(c))
                {
                    // c|tr|uic|tr formatı
                    var parts = c.Split('|');
                    if (parts.Length > 0)
                    {
                        var first = parts[0].Replace("c=", "");
                        if (!string.IsNullOrEmpty(first)) return first.Substring(0, Math.Min(2, first.Length)).ToLowerInvariant();
                    }
                }
            }
            catch { }
            return System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName ?? "tr";
        }
    }
}
