using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Ürün detay bağlantısını üretmenin tek yolu: <c>/urun/{slug}/{id}</c>.
    ///
    /// Slug yalnız kozmetik — route ürünü <c>id</c> ile buluyor
    /// (<c>HomeController.ProductDetail</c>, <c>[Route("urun/{title=title}/{id}")]</c>).
    /// Buna rağmen kopyalanması sorun: aynı mantık şimdiden birkaç yere dağılmıştı ve
    /// "Opsiyonlar ve Modeller" bölümü bir kopya daha getirecekti.
    ///
    /// Dönüşüm, <c>_FruesProductCard.cshtml</c>'deki yerel <c>Slug()</c> ile <b>birebir</b>
    /// aynıdır; buraya taşınırken mevcut bağlantıların değişmemesi için tek karakteri bile
    /// farklı davranmıyor.
    /// </summary>
    public static class ProductUrl
    {
        /// <summary>Metni URL parçasına çevirir. Boş metin boş string döner.</summary>
        public static string Slug(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace(" ", "-").Replace("ç", "c").Replace("ı", "i").Replace("ş", "s")
                    .Replace("ö", "o").Replace("ü", "u").Replace("ğ", "g")
                    .Replace(",", "-").Replace("'", "-").Replace(".", "-").Replace("/", "-").ToLower();
        }

        /// <summary>
        /// Ürünün detay bağlantısı. Slug için önce <c>stokAciklamasi</c> kullanılır;
        /// o boşsa <paramref name="fallbackName"/> (genelde ekranda gösterilen çevrilmiş ad).
        /// </summary>
        public static string For(Products p, string fallbackName = null)
        {
            if (p == null) return "#";
            return "/urun/" + Slug(p.stokAciklamasi ?? fallbackName) + "/" + p.ID;
        }
    }
}
