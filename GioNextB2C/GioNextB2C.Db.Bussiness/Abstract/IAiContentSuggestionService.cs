using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IAiContentSuggestionService
    {
        List<AiContentSuggestion> GetAll();
    }
}
