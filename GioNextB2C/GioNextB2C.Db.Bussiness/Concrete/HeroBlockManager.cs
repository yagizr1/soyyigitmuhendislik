using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class HeroBlockManager : IHeroBlockService
    {
        private readonly IHeroBlockDal _heroBlockDal;

        public HeroBlockManager(IHeroBlockDal heroBlockDal)
        {
            _heroBlockDal = heroBlockDal;
        }

        public List<HeroBlock> GetAll()
        {
            return _heroBlockDal.GetList();
        }
    }
}
