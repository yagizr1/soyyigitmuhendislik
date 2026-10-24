using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IProductImagesService
    {
        List<ProductImages> GetAll(Expression<Func<ProductImages, bool>> filter = null);

        void Update(ProductImages productImage);

        void Add(ProductImages productImage);

        void Add(List<ProductImages> productImages);

        void Delete(ProductImages productImage);

        ProductImages GetByID(int id);

        List<ProductImages> GetByStockCode(string stockCode);
    }
}
