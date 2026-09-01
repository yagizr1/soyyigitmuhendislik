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

        public ProductImagesManager(IProductImagesDal productImagesDal)
        {
            _productImagesDal = productImagesDal;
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

        public List<ProductImages> GetByStockCode(string stockCode)
        {
            return _productImagesDal.GetList(x => x.StockCode == stockCode).Where(x => x.IsActive == true).ToList();
        }

        public void Update(ProductImages productImage)
        {
            _productImagesDal.Update(productImage);
        }
    }
}
