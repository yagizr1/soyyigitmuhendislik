using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class TeknikTipManager : ITeknikTipService
    {
        private ITeknikTipDal _teknikTipDal;

        public TeknikTipManager(ITeknikTipDal teknikTipDal)
        {
            _teknikTipDal = teknikTipDal;
        }

        List<TeknikTip> ITeknikTipService.GetAll()
        {
            return _teknikTipDal.GetList();
        }
    }
}
