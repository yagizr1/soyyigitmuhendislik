using System;
using System.Linq;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Sekme başlığının tek karar noktası.
    ///
    /// Sorun: 2022'deki kurulum göçü (<c>InsertDefaultSetting</c>) Settings satırını
    /// "Başlık Giriniz" / "Şirket Adı Giriniz" gibi yer tutucu metinlerle dolduruyor ve
    /// bu kurulumda hiç değiştirilmemiş. Layout başlığı düz <c>Settings.Title</c>'dan
    /// bastığı için canlı sitede her sekmede, Google sonuçlarında ve yer imlerinde
    /// "Başlık Giriniz" yazıyordu. Denetlenen sayfalar:
    ///   /            → "Başlık Giriniz"
    ///   /kategoriler → "Kategoriler -Başlık Giriniz"
    ///   /urunler     → "Tüm Ürünler — Başlık Giriniz"
    ///
    /// Controller'lar başlığı zaten birleştirip <c>ViewBag.seoTitle</c>'a yazdığı için
    /// yer tutucu metnin içine gömülü geliyor; bu yüzden temizlik son adımda,
    /// layout'ta yapılıyor. Ayırıcı da tek biçime geliyor ("-", "—", "|" karışıktı).
    /// </summary>
    public static class SeoTitle
    {
        /// <summary>
        /// Kurulum göçünün (<c>InsertDefaultSetting</c>) bıraktığı yer tutucular —
        /// hiçbiri gerçek içerik değil. Telefon numaraları da aynı satırdan geliyor;
        /// footer bunları olduğu gibi basıyordu, yani müşteriye çalışmayan bir numara
        /// gösteriliyordu.
        /// </summary>
        private static readonly string[] Seeds =
        {
            "Başlık Giriniz",
            "Şirket Adı Giriniz",
            "Açıklama Giriniz",
            "Adres Giriniz",
            "E mail Giriniz",
            "000 000 0000",
            "000 000 00 00"
        };

        private const string Separator = " — ";
        private static readonly char[] TrimChars = { ' ', '-', '–', '—', '|', '·', ',', ':' };

        /// <summary>Değer yer tutucu mu (ya da boş mu)?</summary>
        public static bool IsPlaceholder(string value) =>
            string.IsNullOrWhiteSpace(value) ||
            Seeds.Any(s => string.Equals(value.Trim(), s, StringComparison.OrdinalIgnoreCase));

        /// <summary>Yer tutucuysa null döner; böylece <c>??</c> zinciriyle yedeğe düşülebilir.</summary>
        public static string Clean(string value) => IsPlaceholder(value) ? null : value.Trim();

        /// <summary>
        /// Sitenin adı: Title → CompanyName → sabit yedek. Üçü de yer tutucuysa bile
        /// sekmede anlamlı bir şey yazar.
        /// </summary>
        public static string SiteName(Settings settings) =>
            Clean(settings?.Title) ?? Clean(settings?.CompanyName) ?? "Mağaza";

        /// <summary>
        /// Sekmede yazacak son metin. <paramref name="raw"/> controller'ın ürettiği
        /// başlık (içinde yer tutucu ve rastgele ayırıcı olabilir).
        /// </summary>
        public static string Page(string raw, Settings settings)
        {
            var site = SiteName(settings);
            var page = raw ?? string.Empty;

            // Gömülü yer tutucuları at — "Kategoriler -Başlık Giriniz" → "Kategoriler"
            foreach (var seed in Seeds)
            {
                page = page.Replace(seed, string.Empty, StringComparison.OrdinalIgnoreCase);
            }
            page = page.Trim().Trim(TrimChars).Trim();

            if (page.Length == 0) return site;
            // Sayfa adı site adını zaten taşıyorsa ikinci kez eklemiyoruz
            if (page.Equals(site, StringComparison.OrdinalIgnoreCase)) return site;
            if (page.EndsWith(site, StringComparison.OrdinalIgnoreCase)) return page;

            return page + Separator + site;
        }
    }
}
