using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class PageManager : IPageService
    {
        private IPageDal _pageDal;

        public PageManager(IPageDal pageDal)
        {
            _pageDal = pageDal;
        }

        public List<Page> GetAll()
        {
            return _pageDal.GetList();
        }
    }
}
