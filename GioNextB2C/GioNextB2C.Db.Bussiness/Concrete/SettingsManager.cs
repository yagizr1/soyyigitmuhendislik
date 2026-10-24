using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class SettingsManager : ISettingsService
    {
        private ISettingsDal _settingsDal;

        public SettingsManager(ISettingsDal settingsDal)
        {
            _settingsDal = settingsDal;
        }

        public List<Settings> GetAll()
        {
            return _settingsDal.GetList();
        }
    }
}
