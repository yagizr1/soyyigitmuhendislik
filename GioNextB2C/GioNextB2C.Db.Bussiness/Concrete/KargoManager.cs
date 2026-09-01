using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class KargoManager : IKargoService
    {
        private IKargoDal _kargoDal;

        public KargoManager(IKargoDal kargoDal)
        {
            _kargoDal = kargoDal;
        }

        public List<Kargo> GetALL()
        {
            return _kargoDal.GetList();
        }
    }
}
