using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using GioNextB2C.Web.Models;
using GioNextB2C.Web.Sevices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.ViewComponents
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private IBasketSessionService _basketSessionService;

        public CartSummaryViewComponent(IBasketSessionService basketSessionService)
        {
            _basketSessionService = basketSessionService;
        }

        public ViewViewComponentResult Invoke()
        {
            var model = new CartSummaryViewModel();
            model.Basket = _basketSessionService.GetBasket();

            return View(model: model);
        }
    }
}
