using System.ComponentModel.DataAnnotations.Schema;
using GioNextB2C.Core.Entities;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Kurumsal sitenin (GioWeb) marka tablosu — paylaşılan <c>brands</c> tablosu.
    /// Mağaza buradan yalnız <b>okur</b>: markası pasife alınmış ürün mağazada da
    /// görünmesin diye.
    ///
    /// Mağazanın KENDİ marka tablosu ayrı: <see cref="Branding"/> → <c>Branding</c>.
    /// İkisi karıştırılmamalı, aralarında hiçbir bağ yok:
    ///
    /// |            | Kurumsal (bu sınıf)     | Mağaza (<c>Branding</c>)        |
    /// |------------|-------------------------|---------------------------------|
    /// | Tablo      | <c>brands</c>           | <c>Branding</c>                 |
    /// | Anahtar    | <c>Id</c> (int)         | <c>MarkaKodu</c> (metin)        |
    /// | Ürün bağı  | <c>products.BrandId</c> | <c>products.marka</c> (metin)   |
    /// | Aktiflik   | <c>IsActive</c> (bool)  | <c>Aktif</c> (varchar "1"/"0")  |
    /// | Yazan      | GioWeb paneli           | ERP + mağaza paneli             |
    ///
    /// Ürün görünürlüğü kuralı <c>BrandId</c> üzerinden işliyor, <c>marka</c> metni
    /// üzerinden değil: bu katalogda <c>marka</c> alanı boş (ölçüldü), gerçek bağ
    /// paylaşılan satırdaki yabancı anahtar.
    ///
    /// Navigation property yok — bu projede FK ilişkileri EF'e tanıtılmıyor
    /// (aynı desen: <see cref="WebProductImage"/>).
    /// </summary>
    [Table("brands")]
    public class WebBrand : IEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }

        /// <summary>Marka aktif mi. Kapalıysa markanın ürünleri de vitrinde görünmez.</summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Yalnız markanın adını/logosunu gizler; ürünleri ETKİLEMEZ.
        /// Panelin kendi açıklaması da bunu söylüyor, o yüzden görünürlük kuralına
        /// bilinçli olarak dâhil edilmedi.
        /// </summary>
        public bool IsHidden { get; set; }
    }
}
