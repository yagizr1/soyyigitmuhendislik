using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class LookbookItemManager : ILookbookItemService
    {
        private readonly ILookbookItemDal _lookbookItemDal;

        public LookbookItemManager(ILookbookItemDal lookbookItemDal)
        {
            _lookbookItemDal = lookbookItemDal;
        }

        public List<LookbookItem> GetAll()
        {
            return _lookbookItemDal.GetList();
        }
    }
}
