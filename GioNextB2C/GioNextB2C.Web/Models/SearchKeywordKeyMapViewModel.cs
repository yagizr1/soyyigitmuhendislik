using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models
{
    public class SearchKeywordKeyMapViewModel
    {
        public string SearchKeywordKey { get; set; }

        public List<SearchKeywordMap> SearchKeywordMapList { get; set; }
    }
}
