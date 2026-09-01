using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Models;

namespace GioNextB2C.Web.ViewComponents
{
    public class CategoriesViewComponent : ViewComponent
    {
        NatraDbContext db = new NatraDbContext();
        private ICategoryService _categoryService;

        public CategoriesViewComponent(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public ViewViewComponentResult Invoke()
        {
            CategoryViewsModel mv = new CategoryViewsModel();
            mv.Categories = (from i in db.Categories.OrderByDescending(x => x.ID) select i).ToList();
            return View(mv);
        }
    }
}
