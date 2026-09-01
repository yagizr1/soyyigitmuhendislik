using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class BrandingManager : IBrandingService
    {
        private IBrandingDal _brandingDal;

        public BrandingManager(IBrandingDal brandingDal)
        {
            _brandingDal = brandingDal;
        }

        public List<Branding> GetAll()
        {
            return _brandingDal.GetList();
        }
    }
}
