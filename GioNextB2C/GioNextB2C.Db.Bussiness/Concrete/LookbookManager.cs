using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class LookbookManager : ILookbookService
    {
        private readonly ILookbookDal _lookbookDal;

        public LookbookManager(ILookbookDal lookbookDal)
        {
            _lookbookDal = lookbookDal;
        }

        public List<Lookbook> GetAll()
        {
            return _lookbookDal.GetList();
        }
    }
}
