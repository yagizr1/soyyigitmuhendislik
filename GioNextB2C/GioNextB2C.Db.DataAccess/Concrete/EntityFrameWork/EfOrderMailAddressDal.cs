using GioNextB2C.Core.DataAccess.EntityFramework;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork
{
    public class EfOrderMailAddressDal : EfEntityRepositoryBase<OrderMailAddress, NatraDbContext>, IOrderMailAddressDal
    {
    }
}
