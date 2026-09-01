using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class BasketLineManager: IBasketLineService
    {
        private IBasketLineDal _basketLineDal;

        public BasketLineManager(IBasketLineDal basketLineDal)
        {
            _basketLineDal = basketLineDal;
        }

        public List<BasketLine> GetAll(Expression<Func<BasketLine, bool>> filter = null)
        {
            return _basketLineDal.GetList(filter);
        }

        public void Add(BasketLine basketLine)
        {
            _basketLineDal.Add(basketLine);
        }

        public void Update(BasketLine basketLine)
        {
            _basketLineDal.Update(basketLine);
        }

        public void Delete(BasketLine basketLine)
        {
            _basketLineDal.Delete(basketLine);
        }

        public Products GetByID(int id)
        {
            throw new NotImplementedException();
        }

    }
}
