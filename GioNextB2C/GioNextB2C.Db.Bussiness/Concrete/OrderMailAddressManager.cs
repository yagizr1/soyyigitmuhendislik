using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class OrderMailAddressManager : IOrderMailAddressService
    {
        private IOrderMailAddressDal _orderMailAddressDal;

        public OrderMailAddressManager(IOrderMailAddressDal orderMailAddressDal)
        {
            _orderMailAddressDal = orderMailAddressDal;
        }

        public void Add(OrderMailAddress orderMailAddress)
        {
            _orderMailAddressDal.Add(orderMailAddress);
        }

        public void Delete(OrderMailAddress orderMailAddress)
        {
            _orderMailAddressDal.Delete(orderMailAddress);
        }

        public List<OrderMailAddress> GetAll(Expression<Func<OrderMailAddress, bool>> filter = null)
        {
            return _orderMailAddressDal.GetList(filter);
        }

        public OrderMailAddress GetByID(int id)
        {
            return _orderMailAddressDal.Get(x => x.OrderMailId == id);
        }

        public void Update(OrderMailAddress orderMailAddress)
        {
            _orderMailAddressDal.Update(orderMailAddress);
        }
    }
}
