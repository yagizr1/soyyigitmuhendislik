using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class RecommendationLogManager : IRecommendationLogService
    {
        private readonly IRecommendationLogDal _recommendationLogDal;

        public RecommendationLogManager(IRecommendationLogDal recommendationLogDal)
        {
            _recommendationLogDal = recommendationLogDal;
        }

        public List<RecommendationLog> GetAll()
        {
            return _recommendationLogDal.GetList();
        }
    }
}
