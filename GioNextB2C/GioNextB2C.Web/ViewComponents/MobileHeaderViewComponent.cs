using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Models;
using GioNextB2C.Web.Sevices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.ViewComponents
{
    public class MobileHeaderViewComponent : ViewComponent
    {
        NatraDbContext db = new NatraDbContext();
        private IBasketSessionService _basketSessionService;
        private ICategoryService _categoryService;

        public MobileHeaderViewComponent(IBasketSessionService basketSessionService, ICategoryService categoryService)
        {
            _basketSessionService = basketSessionService;
            _categoryService = categoryService;
        }

        public ViewViewComponentResult Invoke()
        {
            CartSummaryViewModel model = new CartSummaryViewModel();
            model.Basket = _basketSessionService.GetBasket();
            model.Categories = (from i in db.Categories.OrderByDescending(x => x.ID) select i).ToList();
            return View(model: model);
        }
    }
}
