using System;
using System.Text.RegularExpressions;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Ürün kartındaki köşe rozetinin tek karar yeri.
    ///
    /// Üç durum var ve bir kartta **en fazla biri** görünür:
    ///   indirim varsa      → İNDİRİM
    ///   yoksa fiyatı varsa → SATIŞ
    ///   o da yoksa         → "fiyat alınız" (metni yönetici girer)
    ///
    /// Sıralama yöneticinin kararı: indirimli üründe iki rozet birden basılmıyor, köşe
    /// kalabalıklaşmasın diye. Her tür ayrı ayrı kapatılabiliyor.
    /// </summary>
    public static class CardRibbon
    {
        public enum Kind { None, Discount, Sale, Request }

        /// <summary>Rozet rengi olarak kabul edilen biçim. Serbest metin doğrudan CSS'e yazılmaz.</summary>
        private static readonly Regex HexColor = new Regex("^#[0-9a-fA-F]{3,8}$", RegexOptions.Compiled);

        public const string DefaultRequestText = "Fiyat Alınız";
        public const string DefaultRequestColor = "#4b5563";

        /// <summary>
        /// Kullanıcının girdiği rengi güvenli biçimde döner; geçersizse <c>null</c>.
        /// </summary>
        /// <remarks>
        /// Layout renkleri <c>Html.Raw</c> ile <c>&lt;style&gt;</c> içine yazıyor. Bugüne dek tüm
        /// değerler ThemeHelper tarafından üretiliyordu; panelden girilen renk oraya akan ilk
        /// serbest metin. Doğrulanmazsa stil bloğundan çıkıp sayfaya kod sızabilirdi.
        /// </remarks>
        public static string SafeColor(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            var t = raw.Trim();
            return HexColor.IsMatch(t) ? t : null;
        }

        /// <summary>Bir ürün için hangi rozetin görüneceği. Ayarlar kapalıysa <c>None</c>.</summary>
        public static Kind For(Products p, Settings s)
        {
            if (p == null) return Kind.None;

            if (p.HasDiscount())
                return (s?.RibbonDiscountOn ?? true) ? Kind.Discount : Kind.None;

            if (!p.IsPriceOnRequest())
                return (s?.RibbonSaleOn ?? true) ? Kind.Sale : Kind.None;

            // Fiyatsız ürün sayıca baskın olabildiği için varsayılan KAPALI.
            return (s?.RibbonRequestOn ?? false) ? Kind.Request : Kind.None;
        }

        /// <summary>Rozetin CSS sınıfı.</summary>
        public static string CssClass(Kind k) => k switch
        {
            Kind.Discount => "is-discount",
            Kind.Sale => "is-sale",
            Kind.Request => "is-request",
            _ => ""
        };

        /// <summary>Yöneticinin girdiği rozet metni; boşsa varsayılan.</summary>
        public static string RequestText(Settings s)
        {
            var t = s?.RibbonRequestText;
            return string.IsNullOrWhiteSpace(t) ? DefaultRequestText : t.Trim();
        }
    }
}
