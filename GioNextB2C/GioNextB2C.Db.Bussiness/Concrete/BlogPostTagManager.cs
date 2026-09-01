using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class BlogPostTagManager : IBlogPostTagService
    {
        private readonly IBlogPostTagDal _blogPostTagDal;

        public BlogPostTagManager(IBlogPostTagDal blogPostTagDal)
        {
            _blogPostTagDal = blogPostTagDal;
        }

        public List<BlogPostTag> GetAll()
        {
            return _blogPostTagDal.GetList();
        }
    }
}
