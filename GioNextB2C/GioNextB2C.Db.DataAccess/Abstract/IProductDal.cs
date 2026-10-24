using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Core.DataAccess;
using GioNextB2C.Core.Entities;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.DataAccess.Abstract
{
    public interface IProductDal : IEntityRepository<Products>
    {

    }
}
