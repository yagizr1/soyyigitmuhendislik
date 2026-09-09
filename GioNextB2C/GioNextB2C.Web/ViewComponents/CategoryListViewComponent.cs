using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Web.Sevices;

using GioNextB2C.Web.Helpers;

namespace GioNextB2C.Web.ViewComponents
{
    public class CategoryListViewComponent : ViewComponent
    {
        NatraDbContext db = new NatraDbContext();
        private ICategoryService _categoryService;

        public CategoryListViewComponent(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public ViewViewComponentResult Invoke()
        {
            CategoryViewsModel mv = new CategoryViewsModel();
            mv.Categories = (from i in db.Categories.OrderByDescending(x => x.ID) select i).ToList();
            // Vitrin kuralı: burada hiçbir filtre yoktu, tüm tablo çekiliyordu.
            mv.ProductsList = (from p in db.Products.Visible(db) select p).ToList();
            return View(mv);
        }
    }
}
