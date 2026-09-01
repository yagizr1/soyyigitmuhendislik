using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class BlogPostManager : IBlogPostService
    {
        private readonly IBlogPostDal _blogPostDal;

        public BlogPostManager(IBlogPostDal blogPostDal)
        {
            _blogPostDal = blogPostDal;
        }

        public List<BlogPost> GetAll()
        {
            return _blogPostDal.GetList();
        }
    }
}
