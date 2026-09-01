using GioNextB2C.Core.DataAccess.EntityFramework;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.DataAccess.Abstract;

namespace GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork
{
    public class EfTeknikTipDal : EfEntityRepositoryBase<TeknikTip, NatraDbContext>, ITeknikTipDal
    {

    }
}
