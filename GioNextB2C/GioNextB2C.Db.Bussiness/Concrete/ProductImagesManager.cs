using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class ProductImagesManager : IProductImagesService
    {
        private IProductImagesDal _productImagesDal;
        private IWebProductImageDal _webProductImageDal;

        public ProductImagesManager(IProductImagesDal productImagesDal, IWebProductImageDal webProductImageDal)
        {
            _productImagesDal = productImagesDal;
            _webProductImageDal = webProductImageDal;
        }

        public void Add(ProductImages productImage)
        {
            _productImagesDal.Add(productImage);
        }

        public void Add(List<ProductImages> productImages)
        {
            foreach (var productImage in productImages)
            {
                _productImagesDal.Add(productImage);
            }
        }

        public void Delete(ProductImages productImage)
        {
            _productImagesDal.Delete(productImage);
        }

        public List<ProductImages> GetAll(Expression<Func<ProductImages, bool>> filter = null)
        {
            return _productImagesDal.GetList(filter);
        }

        public ProductImages GetByID(int id)
        {
            return _productImagesDal.Get(x => x.Id == id);
        }

        /// <summary>
        /// Ürünün galerisi — mağazanın kendi satırları + kurumsal sitenin satırları.
        ///
        /// Galeri iki ayrı tabloda duruyor: mağazanınki <c>productimages</c> (stok koduyla,
        /// yalnız ERP yazıyor), kurumsal sitenin <c>product_images</c> (ürün kimliğiyle,
        /// GioWeb paneli yazıyor). Aralarında hiçbir eşleme yoktu; sonuç olarak mağaza
        /// 145 ürünün galerisini hiç görmüyor, her üründe tek görsel gösteriyordu.
        ///
        /// Birleştirme bilerek <b>burada</b>, tek yerde yapılıyor: bu metodun yirmiye yakın
        /// çağıranı var (ürün detayı, hızlı bakış, kart bileşenleri, sepet çekmecesi,
        /// sipariş detayı, eski temalar) ve hepsi tek düzeltmeyle galeriyi görüyor.
        ///
        /// Satırlar kopyalanmıyor, okuma anında birleşiyor — kopyalamak silme, sıralama ve
        /// tekrar sorunlarını beraberinde getirirdi.
        /// </summary>
        public List<ProductImages> GetByStockCode(string stockCode)
        {
            var own = _productImagesDal.GetList(x => x.StockCode == stockCode)
                                       .Where(x => x.IsActive == true)
                                       .ToList();

            var web = _webProductImageDal.GetByStockCode(stockCode);
            if (web.Count == 0) return own;

            // Aynı dosya iki tabloda birden olabilir; normalleştirilmiş yola göre tekilleştir.
            var seen = new HashSet<string>(
                own.Select(x => GioAnaWeb.Core.Media.MediaPath.Normalize(x.ImageUrl))
                   .Where(x => x != null),
                StringComparer.OrdinalIgnoreCase);

            foreach (var w in web)
            {
                var url = GioAnaWeb.Core.Media.MediaPath.Normalize(w.ImageUrl);
                if (url == null || !seen.Add(url)) continue;

                own.Add(new ProductImages
                {
                    // Id = 0: bu satırın bu tabloda karşılığı yok, kimse onu güncelleyip
                    // silmeye kalkmasın. Kurumsal galeri IWebProductImageDal ile yönetilir.
                    Id = 0,
                    FromWeb = true,
                    StockCode = stockCode,
                    ImageUrl = url,
                    IsActive = true,
                    // 1000 tabanı: ERP'nin yazdığı satırlar önde kalsın.
                    SeqNumber = (short)System.Math.Min(short.MaxValue, 1000 + w.SortOrder)
                });
            }

            return own;
        }

        public void Update(ProductImages productImage)
        {
            _productImagesDal.Update(productImage);
        }
    }
}
