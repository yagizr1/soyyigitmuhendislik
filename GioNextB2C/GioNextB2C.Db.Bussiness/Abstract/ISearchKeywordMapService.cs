using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface ISearchKeywordMapService
    {
        List<SearchKeywordMap> GetAll(Expression<Func<SearchKeywordMap, bool>> filter = null);

        void Update(SearchKeywordMap searchKeywordMap);

        void Add(SearchKeywordMap searchKeywordMap);

        void Delete(SearchKeywordMap searchKeywordMap);

        SearchKeywordMap GetByKey(string searchKeywordKey, string searchKeywordValue);
    }
}
