using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface ICategoryService
    {
        List<Category> GetAll();
        
        void Update(Category category);
        
        void Add(Category category);
        
        void Delete(Category categoryId);
    }
}
