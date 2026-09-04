using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Core.DataAccess.EntityFramework;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork
{
    public class EfWebProductImageDal : EfEntityRepositoryBase<WebProductImage, NatraDbContext>, IWebProductImageDal
    {
        public List<WebProductImage> GetByStockCode(string stockCode)
        {
            if (string.IsNullOrWhiteSpace(stockCode)) return new List<WebProductImage>();

            using (var context = new NatraDbContext())
            {
                return (from img in context.WebProductImage
                        join p in context.Products on img.ProductId equals p.ID
                        where p.stokKodu == stockCode
                        orderby img.SortOrder, img.Id
                        select img).ToList();
            }
        }

        public List<WebProductImage> GetByProductId(int productId)
        {
            if (productId <= 0) return new List<WebProductImage>();

            using (var context = new NatraDbContext())
            {
                return context.WebProductImage
                    .Where(x => x.ProductId == productId)
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.Id)
                    .ToList();
            }
        }
    }
}
