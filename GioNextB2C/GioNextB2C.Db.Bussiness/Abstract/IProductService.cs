using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IProductService
    {
        List<Products> GetAll(Expression<Func<Products, bool>> filter = null);
        
        void Update(Products products);
     
        void Add(Products products);
        
        void Delete(Products productsId);
        
        Products GetByID(int productId);
    }
}
