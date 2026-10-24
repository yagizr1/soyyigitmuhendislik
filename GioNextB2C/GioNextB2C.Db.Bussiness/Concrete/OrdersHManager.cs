using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class OrdersHManager : IOrdersHService
    {
        private IOrdersHDal _OrdersHDal;

        public OrdersHManager(IOrdersHDal ordersHDal)
        {
            _OrdersHDal = ordersHDal;
        }

        public void Add(OrderH ordersH)
        {
            _OrdersHDal.Add(ordersH);
        }

        public void Delete(OrderH ordersHId)
        {
            _OrdersHDal.Delete(ordersHId);
        }

        public List<OrderH> GetAll(Expression<Func<OrderH, bool>> filter = null)
        {
            return _OrdersHDal.GetList(filter);
        }

        public void Update(OrderH ordersH)
        {
            _OrdersHDal.Update(ordersH);
        }
    }
}
