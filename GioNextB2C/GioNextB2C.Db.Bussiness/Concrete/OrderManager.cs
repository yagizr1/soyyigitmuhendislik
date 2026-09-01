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
    public class OrderManager : IOrderService
    {
        private IOrderDal _OrderDal;

        public OrderManager(IOrderDal orderDal)
        {
            _OrderDal = orderDal;
        }

        public void Add(Order order)
        {
            _OrderDal.Add(order);
        }

        public void Delete(Order orderId)
        {
            _OrderDal.Delete(orderId);
        }

        public List<Order> GetAll(Expression<Func<Order, bool>> filter = null)
        {
            return _OrderDal.GetList(filter);
        }

        public void Update(Order order)
        {
            _OrderDal.Update(order);
        }
    }
}
