using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IOrderMailAddressService
    {
        List<OrderMailAddress> GetAll(Expression<Func<OrderMailAddress, bool>> filter = null);

        void Update(OrderMailAddress orderMailAddress);

        void Add(OrderMailAddress orderMailAddress);

        void Delete(OrderMailAddress orderMailAddress);

        OrderMailAddress GetByID(int id);
    }
}
