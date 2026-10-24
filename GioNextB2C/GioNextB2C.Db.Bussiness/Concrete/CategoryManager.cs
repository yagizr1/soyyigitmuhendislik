using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class CategoryManager : ICategoryService
    {
        private ICategoryDal _categorytDal;

        public CategoryManager(ICategoryDal categoryDal)
        {
            _categorytDal = categoryDal;
        }

        public void Add(Category category)
        {
            _categorytDal.Add(category);
        }

        public void Delete(Category categoryId)
        {
            _categorytDal.Delete(categoryId);
        }

        public List<Category> GetAll()
        {
            return _categorytDal.GetList();
        }

        public void Update(Category category)
        {
            _categorytDal.Update(category);
        }
    }
}
