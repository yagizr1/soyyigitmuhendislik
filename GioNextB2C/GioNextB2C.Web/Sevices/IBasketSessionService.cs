using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Sevices
{
    public interface IBasketSessionService
    {
        Basket GetBasket();

        void SetBasket(Basket basket);
    }
}
