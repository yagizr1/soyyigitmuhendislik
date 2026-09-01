using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class BlogTagManager : IBlogTagService
    {
        private readonly IBlogTagDal _blogTagDal;

        public BlogTagManager(IBlogTagDal blogTagDal)
        {
            _blogTagDal = blogTagDal;
        }

        public List<BlogTag> GetAll()
        {
            return _blogTagDal.GetList();
        }
    }
}
