using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Bir ürünün mağaza vitrininde görünüp görünmeyeceğinin TEK karar noktası.
    ///
    /// İki koşul var:
    ///   1. Kanal bayrağı <c>B2C</c> açık olmalı (mağazanın kendi bayrağı, ERP yazar).
    ///   2. Ürünün markası pasife alınmamış olmalı — kurumsal sitenin <c>brands</c>
    ///      tablosundaki <c>IsActive</c>. Marka pasife alındığında ürün "aktif görünse
    ///      dahi" pasif kabul edilir; bu, kullanıcının açıkça istediği davranış.
    ///
    /// <b>Kural okuma anında işliyor, ürüne yazmıyor.</b> Marka geri açıldığında ürünler
    /// aynen döner ve ERP senkronu kararı geri alamaz — <c>products.B2C</c>'yi ERP
    /// yazdığı için yazma temelli bir çözüm bir sonraki senkronda silinirdi.
    ///
    /// <b>Neden global sorgu filtresi DEĞİL:</b> <c>Category</c> için
    /// <c>NatraDbContext</c>'te öyle yapıldı ama <c>Products</c> için aynısı tehlikeli.
    /// ERP senkronu <c>ProductsApiController</c>'da "stok kodu var mı?" diye bakıp
    /// yoksa INSERT ediyor (upsert). Global filtre o sorguyu da süzseydi senkron ürünü
    /// bulamayıp <b>her turda kopya satır eklerdi</b>. Ayrıca EF'te <c>FindAsync</c>
    /// filtreyi uygular ama <c>IgnoreQueryFilters</c> ile zincirlenemez; panelde
    /// <c>FindAsync</c> kullanan altı yer sessizce bozulurdu. Bu yüzden kural
    /// yalnızca vitrin okuma yollarına, açıkça uygulanıyor.
    ///
    /// Marka bağı <c>products.BrandId</c> üzerinden — mağazanın <c>marka</c> metin alanı
    /// üzerinden değil: bu katalogda <c>marka</c> boş, gerçek bağ paylaşılan satırdaki
    /// yabancı anahtar (bkz. <see cref="WebBrand"/>).
    /// </summary>
    public static class ProductVisibility
    {
        /// <summary>
        /// Marka koşulu. OLUMSUZ yazıldı ("pasif markası OLMAYAN"), olumlu değil:
        /// <c>BrandId</c> ham DDL ile açıldı, yabancı anahtar kısıtı yok, yani boşta
        /// kalan bir id taşıyabilir. Olumlu form böyle bir ürünü vitrinden tümüyle
        /// silerdi; olumsuz form emin olmadığında GÖSTERİR.
        /// </summary>
        public static IQueryable<Products> BrandActive(this IQueryable<Products> query, NatraDbContext db) =>
            query.Where(p => p.BrandId == null
                          || !db.WebBrand.Any(b => b.Id == p.BrandId && !b.IsActive));

        /// <summary>Vitrinde görünen ürünler: kanal bayrağı + marka koşulu.</summary>
        public static IQueryable<Products> Visible(this IQueryable<Products> query, NatraDbContext db) =>
            query.Where(p => p.B2C).BrandActive(db);

        /// <summary>
        /// Tek ürün için aynı karar. Ürün detayı, hızlı bakış, sepete ekleme ve teklif
        /// uçları bunu kullanıyor — üçünde de bugüne kadar hiçbir kontrol yoktu, yani
        /// pasif bir ürün adresi bilinerek satın alınabiliyordu.
        /// </summary>
        public static bool IsVisible(Products p, NatraDbContext db)
        {
            if (p == null || !p.B2C) return false;
            if (p.BrandId == null) return true;
            return !db.WebBrand.Any(b => b.Id == p.BrandId && !b.IsActive);
        }
    }
}
