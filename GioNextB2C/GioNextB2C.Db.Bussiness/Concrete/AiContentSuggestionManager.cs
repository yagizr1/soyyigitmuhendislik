using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class AiContentSuggestionManager : IAiContentSuggestionService
    {
        private readonly IAiContentSuggestionDal _aiContentSuggestionDal;

        public AiContentSuggestionManager(IAiContentSuggestionDal aiContentSuggestionDal)
        {
            _aiContentSuggestionDal = aiContentSuggestionDal;
        }

        public List<AiContentSuggestion> GetAll()
        {
            return _aiContentSuggestionDal.GetList();
        }
    }
}
