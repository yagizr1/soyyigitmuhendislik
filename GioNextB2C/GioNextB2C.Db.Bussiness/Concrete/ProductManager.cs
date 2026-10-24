using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class ProductManager : IProductService
    {
        private IProductDal _productDal;

        public ProductManager(IProductDal productDal)
        {
            _productDal = productDal;
        }

        public void Add(Products products)
        {
            _productDal.Add(products);
        }

        public void Delete(Products productsId)
        {
            _productDal.Delete(productsId);
        }

        public List<Products> GetAll(Expression<Func<Products, bool>> filter = null)
        {
            return _productDal.GetList(filter);
        }

        public Products GetByID(int productId)
        {
            return _productDal.Get(p => p.ID == productId);
        }

        public void Update(Products products)
        {
            _productDal.Update(products);
        }
    }
}
