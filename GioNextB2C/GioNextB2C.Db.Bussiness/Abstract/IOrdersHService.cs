using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IOrdersHService
    {
        List<OrderH> GetAll(Expression<Func<OrderH, bool>> filter = null);
        
        void Add(OrderH ordersH);
        
        void Update(OrderH ordersH);
        
        void Delete(OrderH ordersHId);
    }
}
