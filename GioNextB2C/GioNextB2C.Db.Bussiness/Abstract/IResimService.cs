using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IResimService
    {
        List<Resim> GetAll();
    }
}
