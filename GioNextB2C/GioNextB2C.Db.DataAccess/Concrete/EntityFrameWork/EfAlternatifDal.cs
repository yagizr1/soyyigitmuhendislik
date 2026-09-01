using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Core.DataAccess.EntityFramework;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork
{
    public class EfAlternatifDal : EfEntityRepositoryBase<Alternatif, NatraDbContext>, IAlternatifDal
    {

    }
}
