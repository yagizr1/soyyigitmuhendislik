using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.ViewComponents
{
    public class FilterSidebarViewComponent : ViewComponent
    {
        NatraDbContext db = new NatraDbContext();
        private ICategoryService _categoryService;
        private IBrandingService _brandingService;
        private IModelServices _modelServices;

        public FilterSidebarViewComponent(ICategoryService categoryService, IBrandingService brandingService, IModelServices modelServices)
        {
            _categoryService = categoryService;
            _brandingService = brandingService;
            _modelServices = modelServices;
        }

        public ViewViewComponentResult Invoke()
        {
            var cek = 1;
            CategoryViewsModel mv = new CategoryViewsModel();
            mv.Categories = (from i in db.Categories.OrderByDescending(x => x.ID) select i).ToList();
            mv.BrandingList = (from x in db.Branding.Where(a => a.Aktif == cek.ToString()).OrderByDescending(c => c.ID) select x).ToList();
            mv.ModelList = (from c in db.Modeller.OrderByDescending(c => c.ID) select c).ToList();
            return View(mv);
        }
    }
}
