using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface ISearchKeywordService
    {
        List<SearchKeyword> GetAll(Expression<Func<SearchKeyword, bool>> filter = null);

        void Update(SearchKeyword searchKeyword);

        void Add(SearchKeyword searchKeyword);

        void Delete(SearchKeyword searchKeyword);

        SearchKeyword GetByKey(string key);
    }
}
