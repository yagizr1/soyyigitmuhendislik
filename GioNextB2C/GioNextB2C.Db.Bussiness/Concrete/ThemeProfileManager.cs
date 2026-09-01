using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class ThemeProfileManager : IThemeProfileService
    {
        private readonly IThemeProfileDal _themeProfileDal;

        public ThemeProfileManager(IThemeProfileDal themeProfileDal)
        {
            _themeProfileDal = themeProfileDal;
        }

        public List<ThemeProfile> GetAll()
        {
            return _themeProfileDal.GetList();
        }
    }
}
