using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Ürünlere ait resimlerin tutulduğu tablodur
    /// </summary>
    public class ProductImages : IEntity
    {
        public ProductImages()
        {
            CreateDate = DateTime.Now;
        }

        /// <summary>
        /// PK
        /// </summary>
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// Stok Kodu
        /// </summary>
        public string StockCode { get; set; }

        /// <summary>
        /// Resim yolu bilgisi
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// Aktif mi bilgisi
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Sıra no bilgisi
        /// </summary>
        public short SeqNumber { get; set; }

        /// <summary>
        /// Oluşturulma Zamanı
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// Son düzenlenme tarihi
        /// </summary>
        public DateTime? ModifyDate { get; set; }

        /// <summary>
        /// Bu satır bu tablodan değil, kurumsal sitenin paylaşılan <c>product_images</c>
        /// tablosundan geldi (bkz. <c>ProductImagesManager.GetByStockCode</c>).
        ///
        /// Görüntüleme tarafı için fark etmez; yazma tarafı için eder: böyle bir satırın
        /// <see cref="Id"/>'si bu tabloda bir karşılığı olmadığı için <b>0</b> bırakılır ve
        /// güncelleme/silme yapılmamalıdır. Kurumsal galeri <c>IWebProductImageDal</c>
        /// üzerinden yönetilir.
        /// </summary>
        [NotMapped]
        public bool FromWeb { get; set; }
    }
}
