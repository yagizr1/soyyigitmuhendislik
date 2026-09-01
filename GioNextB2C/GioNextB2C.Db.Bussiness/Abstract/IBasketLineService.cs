using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IBasketLineService
    {
        List<BasketLine> GetAll(Expression<Func<BasketLine, bool>> filter = null);

        void Update(BasketLine basketLine);

        void Add(BasketLine basketLine);

        void Delete(BasketLine basketLine);

        Products GetByID(int id);
    }
}
