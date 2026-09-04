using System.Collections.Generic;
using GioNextB2C.Core.DataAccess;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.DataAccess.Abstract
{
    public interface IWebProductImageDal : IEntityRepository<WebProductImage>
    {
        /// <summary>
        /// Stok kodundan ürün kimliğine geçip kurumsal sitenin galerisini döner.
        /// Mağaza tarafında elimizde çoğunlukla stok kodu olur (galeri servisi onunla
        /// çağrılıyor), bu tablo ise ürün kimliğiyle bağlı — join tek sorguda yapılır.
        /// </summary>
        List<WebProductImage> GetByStockCode(string stockCode);

        /// <summary>Ürün kimliği elde varken doğrudan; panel bunu kullanır.</summary>
        List<WebProductImage> GetByProductId(int productId);
    }
}
