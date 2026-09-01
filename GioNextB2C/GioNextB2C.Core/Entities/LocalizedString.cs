using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Core.Entities
{
    /// <summary>
    /// 8 dil destekli metin alanı. Veritabanında 8 ayrı kolon olarak saklanır
    /// (örn. NameTr, NameEn, NameAr, NameDe, NameFr, NameRu, NameEs, NameIt).
    /// Bu sınıf entity'ye doğrudan property olarak konmaz; entity'de 8 string kolon
    /// bulunur, code tarafında bunlardan LocalizedString üretilir.
    /// </summary>
    public class LocalizedString
    {
        public string Tr { get; set; }
        public string En { get; set; }
        public string Ar { get; set; }
        public string De { get; set; }
        public string Fr { get; set; }
        public string Ru { get; set; }
        public string Es { get; set; }
        public string It { get; set; }

        /// <summary>
        /// Verilen kültür kodu için içeriği döner; bulunamazsa Türkçe (tr) fallback;
        /// o da yoksa boş string.
        /// </summary>
        public string Get(string culture)
        {
            if (string.IsNullOrWhiteSpace(culture)) return Tr ?? string.Empty;

            string value = culture.ToLowerInvariant() switch
            {
                "tr" or "tr-tr" => Tr,
                "en" or "en-us" or "en-gb" => En,
                "ar" or "ar-sa" => Ar,
                "de" or "de-de" => De,
                "fr" or "fr-fr" => Fr,
                "ru" or "ru-ru" => Ru,
                "es" or "es-es" => Es,
                "it" or "it-it" => It,
                _ => null
            };

            if (!string.IsNullOrWhiteSpace(value)) return value;
            return Tr ?? string.Empty;
        }

        /// <summary>
        /// Entity'nin 8 ayrı kolonundan LocalizedString üretmek için pratik factory.
        /// </summary>
        public static LocalizedString From(string tr, string en = null, string ar = null,
            string de = null, string fr = null, string ru = null, string es = null, string it = null)
        {
            return new LocalizedString
            {
                Tr = tr, En = en, Ar = ar, De = de,
                Fr = fr, Ru = ru, Es = es, It = it
            };
        }
    }
}
