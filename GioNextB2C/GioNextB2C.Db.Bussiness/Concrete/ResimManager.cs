using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class ResimManager : IResimService
    {
        private IResimDal _resimDal;

        public ResimManager(IResimDal resimDal)
        {
            _resimDal = resimDal;
        }

        public List<Resim> GetAll()
        {
            return _resimDal.GetList();
        }
    }
}
