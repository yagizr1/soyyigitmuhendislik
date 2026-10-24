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
    public class SearchKeywordManager : ISearchKeywordService
    {
        private ISearchKeywordDal _searchKeywordDal;

        public SearchKeywordManager(ISearchKeywordDal searchKeywordDal)
        {
            _searchKeywordDal = searchKeywordDal;
        }

        public void Add(SearchKeyword searchKeyword)
        {
            _searchKeywordDal.Add(searchKeyword);
        }

        public void Delete(SearchKeyword searchKeyword)
        {
            _searchKeywordDal.Delete(searchKeyword);
        }

        public List<SearchKeyword> GetAll(Expression<Func<SearchKeyword, bool>> filter = null)
        {
            return _searchKeywordDal.GetList(filter);
        }

        public SearchKeyword GetByKey(string key)
        {
            return _searchKeywordDal.Get(x => x.SearchKeywordKey == key);
        }

        public void Update(SearchKeyword searchKeyword)
        {
            _searchKeywordDal.Update(searchKeyword);
        }
    }
}
