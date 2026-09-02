using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Vitrindeki "Fiyat Alınız" / "Stok Tükendi" penceresinden gelen müşteri talebi.
    ///
    /// Ürün bilgisi hem <see cref="ProductId"/> ile hem de <see cref="StokKodu"/>/<see cref="UrunAd"/>
    /// kopyasıyla tutuluyor: ürün sonradan silinse ya da adı değişse bile talebin hangi ürün için
    /// geldiği okunur kalsın. Bu yüzden bilinçli olarak yabancı anahtar tanımlanmadı.
    ///
    /// Kardeş projedeki (GioWeb) <c>quote_requests</c> tablosunun eksikleri burada kapatıldı:
    /// orada ürün ilişkisi yalnızca serbest metinde duruyor ve <c>Status</c> hiç doldurulmadığı
    /// için kayıtlar yönetim listesinde görünmüyor.
    /// </summary>
    public class TeklifTalep : IEntity
    {
        public int Id { get; set; }

        // ─── Ürün (talep anındaki hâli) ──────────────────────────────────────
        public int? ProductId { get; set; }
        public string StokKodu { get; set; }
        public string UrunAd { get; set; }
        public string UrunGorsel { get; set; }
        public int Adet { get; set; } = 1;

        // ─── Talep eden ──────────────────────────────────────────────────────
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Eposta { get; set; }
        public string Firma { get; set; }
        public string Mesaj { get; set; }

        /// <summary>Oturum açık müşteri varsa kimliği.</summary>
        public int? UserId { get; set; }

        // ─── Takip ───────────────────────────────────────────────────────────
        /// <summary>beklemede | gorusuldu | teklifverildi | kapandi. Varsayılan hem burada hem
        /// veritabanında tanımlı — biri unutulursa diğeri kurtarsın.</summary>
        public string Durum { get; set; } = TeklifDurum.Beklemede;

        /// <summary>Talebi doğuran durum: "fiyat" (fiyat alınız) ya da "stok" (stok tükendi).</summary>
        public string Kanal { get; set; } = "fiyat";

        public bool Okundu { get; set; }

        /// <summary>Kötüye kullanım incelemesi için; kişisel veri olarak kısa tutuluyor.</summary>
        public string IpAdresi { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;

        /// <summary>Yanıt verildiğinde damgalanır. <see cref="Tarih"/> ile aynı zaman dilimi.</summary>
        public DateTime? YanitTarihi { get; set; }
    }

    /// <summary>
    /// Durum değerleri tek yerde. Serbest string yerine sabit kullanmak, GioWeb'de görülen
    /// "Türkçe metin hem DB değeri hem dil anahtarı" kırılganlığını önlüyor.
    /// </summary>
    public static class TeklifDurum
    {
        public const string Beklemede = "beklemede";
        public const string Gorusuldu = "gorusuldu";
        public const string TeklifVerildi = "teklifverildi";
        public const string Kapandi = "kapandi";

        public static readonly string[] Tumu = { Beklemede, Gorusuldu, TeklifVerildi, Kapandi };

        /// <summary>Yönetim ekranında gösterilecek Türkçe etiket.</summary>
        public static string Etiket(string durum) => durum switch
        {
            Beklemede => "Beklemede",
            Gorusuldu => "Görüşüldü",
            TeklifVerildi => "Teklif Verildi",
            Kapandi => "Kapandı",
            _ => durum ?? "—"
        };
    }
}
