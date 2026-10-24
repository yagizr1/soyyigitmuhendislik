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
    public class SearchKeywordMapManager : ISearchKeywordMapService
    {
        private ISearchKeywordMapDal _searchKeywordMapDal;

        public SearchKeywordMapManager(ISearchKeywordMapDal searchKeywordMapDal)
        {
            _searchKeywordMapDal = searchKeywordMapDal;
        }

        public void Add(SearchKeywordMap searchKeywordMapDal)
        {
            _searchKeywordMapDal.Add(searchKeywordMapDal);
        }

        public void Delete(SearchKeywordMap searchKeywordMapDal)
        {
            _searchKeywordMapDal.Delete(searchKeywordMapDal);
        }

        public List<SearchKeywordMap> GetAll(Expression<Func<SearchKeywordMap, bool>> filter = null)
        {
            return _searchKeywordMapDal.GetList(filter);
        }

        public SearchKeywordMap GetByKey(string searchKeywordKey, string searchKeywordValue)
        {
            return _searchKeywordMapDal.Get(x => x.SearchKeywordKey == searchKeywordKey && x.SearchKeywordValue == searchKeywordValue);
        }

        public void Update(SearchKeywordMap searchKeywordMap)
        {
            _searchKeywordMapDal.Update(searchKeywordMap);
        }
    }
}
