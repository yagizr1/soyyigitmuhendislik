using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class StokManager : IStokService
    {
        private IStokDal _stokDal;

        public StokManager(IStokDal stokDal)
        {
            _stokDal = stokDal;
        }

        public List<Stok> GetAll()
        {
            return _stokDal.GetList();
        }
    }
}
