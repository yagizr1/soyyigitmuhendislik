using System.ComponentModel.DataAnnotations.Schema;
using GioNextB2C.Core.Entities;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Ürün ailesi bağı — "Opsiyonlar ve Modeller". Aynı modelin farklı gövdeleri
    /// (makam / misafir / toplantı koltuğu gibi) bu tabloyla birbirine bağlanır.
    ///
    /// Tablo <c>product_alternatives</c> GioWeb (kurumsal site) ile paylaşılıyor;
    /// <c>ProductId</c> ve <c>AlternativeProductId</c> doğrudan <see cref="Products.ID"/>
    /// ile eşleşir (aynı fiziksel <c>products</c> tablosu, bkz. GioAnaWeb.Core/Catalog).
    ///
    /// Bağ <b>çift yönlü</b> tutulur: A↔B iki ayrı satırdır. Grup içindeki tüm çiftler
    /// yazılır (tam ağ), böylece hangi üyenin sayfası açılırsa açılsın aile eksiksiz görünür.
    /// Sıra kolonu yoktur — sıralama ada göre yapılır.
    ///
    /// Navigation property bilinçli olarak yok: bu projede FK ilişkileri EF'e tanıtılmıyor
    /// (bkz. NatraDbContext.OnModelCreating sonundaki not).
    /// </summary>
    [Table("product_alternatives")]
    public class ProductAlternative : IEntity
    {
        public int Id { get; set; }

        /// <summary>Bağın sahibi ürün.</summary>
        public int ProductId { get; set; }

        /// <summary>Aynı ailedeki diğer ürün.</summary>
        public int AlternativeProductId { get; set; }
    }
}
