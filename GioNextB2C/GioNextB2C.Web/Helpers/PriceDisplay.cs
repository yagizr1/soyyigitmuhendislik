using System;
using System.Globalization;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Fiyatın nasıl gösterileceğine dair tek karar noktası.
    ///
    /// <c>B2Csatisfiyati</c> non-nullable bir <c>decimal</c> ve varsayılanı 0. Vitrin bunu düz
    /// bastığı için fiyatı girilmemiş ürün "₺0" olarak görünüyor ve 0 TL'ye sepete
    /// eklenebiliyordu. Böyle ürünlerde fiyat yerine "Fiyat Alınız" gösterilir ve müşteri
    /// iletişime yönlendirilir — stok tükendiğinde uygulanan desenin aynısı.
    ///
    /// İndirim ifadesi de burada: aynı üç satır altı ayrı view'a kopyalanmıştı.
    /// </summary>
    public static class PriceDisplay
    {
        /// <summary>Fiyat yerine yazılan metin.</summary>
        public const string RequestLabel = "Fiyat Alınız";

        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        /// <summary>
        /// Ürünün satılabilir bir fiyatı yok mu? Sepete ekleme reddi de buna bakar —
        /// gösterim ve doğrulama aynı kuralı kullansın diye.
        /// </summary>
        public static bool IsPriceOnRequest(this Products p) => p == null || p.B2Csatisfiyati <= 0;

        /// <summary>Aynı kural ham fiyat için.</summary>
        public static bool IsPriceOnRequest(decimal price) => price <= 0;

        /// <summary>Tutarı TL olarak biçimler. <paramref name="kurussuz"/> kart görünümleri için.</summary>
        public static string Format(decimal value, bool kurussuz = false) =>
            value.ToString(kurussuz ? "C0" : "C2", Tr);

        /// <summary>Kartta/detayda fiyat alanına yazılacak metin.</summary>
        public static string Text(this Products p, bool kurussuz = false) =>
            p.IsPriceOnRequest() ? RequestLabel : Format(p.B2Csatisfiyati, kurussuz);

        /// <summary>Üstü çizili eski fiyat gösterilecek mi.</summary>
        public static bool HasDiscount(this Products p) =>
            p != null && !p.IsPriceOnRequest() && p.satisFiyati1 > 0 && p.satisFiyati1 > p.B2Csatisfiyati;

        /// <summary>İndirim yüzdesi; indirim yoksa 0.</summary>
        public static int DiscountPercent(this Products p) =>
            p.HasDiscount() ? (int)Math.Round((p.satisFiyati1 - p.B2Csatisfiyati) / p.satisFiyati1 * 100) : 0;

        /// <summary>
        /// "Fiyat Alınız" durumunda butonun gideceği adres: WhatsApp üzerinden ürün adıyla
        /// hazırlanmış bir mesaj. Ayarlarda mobil numara yoksa iletişim sayfasına düşer —
        /// ürün detayında stok tükendiğinde zaten böyle yapılıyor.
        /// </summary>
        public static string ContactUrl(string productName = null)
        {
            string mobile = null;
            try { mobile = ThemeHelper.GetSettings()?.Mobile; } catch { /* ayarlar okunamazsa iletişim sayfası */ }

            var msisdn = ToMsisdn(mobile);
            if (msisdn == null) return "/iletisim";

            var text = string.IsNullOrWhiteSpace(productName)
                ? "Merhaba, bir ürün için fiyat bilgisi alabilir miyim?"
                : $"Merhaba, \"{productName}\" ürünü için fiyat bilgisi alabilir miyim?";

            return "https://api.whatsapp.com/send?phone=" + msisdn +
                   "&text=" + Uri.EscapeDataString(text);
        }

        /// <summary>
        /// Ayarlardaki numarayı WhatsApp'ın beklediği ülke kodlu biçime çevirir.
        /// Ayarlarda "0532 …", "532 …" ve "90532 …" biçimlerinin üçü de görülebiliyor;
        /// mevcut kod baştaki 0'ı atmadan "9" eklediği için "9053…" gibi geçersiz numara
        /// üretebiliyordu.
        /// </summary>
        private static string ToMsisdn(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            var digits = new string(System.Linq.Enumerable.ToArray(
                System.Linq.Enumerable.Where(raw, char.IsDigit)));

            if (digits.Length == 0) return null;
            if (digits.StartsWith("90") && digits.Length >= 12) return digits;
            if (digits.StartsWith("0")) digits = digits.TrimStart('0');
            if (digits.Length < 10) return null;

            return "90" + digits;
        }

        /// <summary>
        /// Ayarlardaki mobil numaranın WhatsApp biçimi; tanımlı/geçerli değilse <c>null</c>.
        /// Teklif penceresi bunu bir kez okuyup mesajı istemcide kurar — pencere tek olduğu için
        /// ürün adı her açılışta değişiyor.
        /// </summary>
        public static string WhatsAppNumber()
        {
            try { return ToMsisdn(ThemeHelper.GetSettings()?.Mobile); }
            catch { return null; }
        }

        /// <summary>İletişim butonunun etiketi — WhatsApp'a mı gidiyor, iletişim sayfasına mı.</summary>
        public static bool ContactIsWhatsApp(string url) =>
            !string.IsNullOrEmpty(url) && url.StartsWith("https://api.whatsapp.com", StringComparison.OrdinalIgnoreCase);
    }
}
