using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class AlternatifManager : IAlternatifService
    {
        private IAlternatifDal _alternatifDal;

        public AlternatifManager(IAlternatifDal alternatifDal)
        {
            _alternatifDal = alternatifDal;
        }

        public List<Alternatif> GetAll()
        {
            return _alternatifDal.GetList();
        }
    }
}
