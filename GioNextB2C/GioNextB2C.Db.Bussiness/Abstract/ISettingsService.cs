using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface ISettingsService
    {
        List<Settings> GetAll();
    }
}
