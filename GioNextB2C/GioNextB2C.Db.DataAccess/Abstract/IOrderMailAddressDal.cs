using GioNextB2C.Core.DataAccess;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Db.DataAccess.Abstract
{
    public interface IOrderMailAddressDal : IEntityRepository<OrderMailAddress>
    {
    }
}
