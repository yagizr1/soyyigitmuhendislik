using System.ComponentModel.DataAnnotations.Schema;
using GioNextB2C.Core.Entities;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Kurumsal sitenin (GioWeb) ürün galerisi — paylaşılan <c>product_images</c> tablosu.
    ///
    /// Mağazanın kendi galeri tablosu <c>productimages</c> ayrı bir tablodur ve ürüne
    /// <b>stok koduyla</b> bağlanır; bu ise <b>ürün kimliğiyle</b> bağlanır. MySQL'de
    /// <c>lower_case_table_names=1</c> alt çizgiyi silmediği için ikisi asla aynı tabloya
    /// düşmez. Uzun süre bu yüzden mağaza, kurumsal panelden yüklenen galeriyi hiç görmedi:
    /// 145 üründe 536 satır duruyordu ve mağaza her üründe tek görsel gösteriyordu.
    ///
    /// Satırlar okuma anında <see cref="ProductImages"/> biçimine çevrilip birleştirilir
    /// (bkz. <c>ProductImagesManager.GetByStockCode</c>) — kopyalanmaz. Kopyalamak silme,
    /// sıralama ve tekrar sorunlarını beraberinde getirirdi.
    ///
    /// Navigation property yok: bu projede FK ilişkileri EF'e tanıtılmıyor.
    /// </summary>
    [Table("product_images")]
    public class WebProductImage : IEntity
    {
        public int Id { get; set; }

        /// <summary>Paylaşılan <c>products</c> tablosundaki kimlik — mağazada <c>Products.ID</c>.</summary>
        public int ProductId { get; set; }

        public string ImageUrl { get; set; }

        /// <summary>1'den başlayan görüntüleme sırası.</summary>
        public int SortOrder { get; set; }
    }
}
