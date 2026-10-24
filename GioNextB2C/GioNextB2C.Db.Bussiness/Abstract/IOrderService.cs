using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IOrderService
    {
        List<Order> GetAll(Expression<Func<Order, bool>> filter = null);

        void Add(Order order);

        void Update(Order order);

        void Delete(Order orderId);
    }
}
