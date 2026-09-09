using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Db.Bussiness.Abstract;
using Microsoft.AspNetCore.Mvc;

using GioNextB2C.Web.Helpers;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Frues Sage Circles ürün kartları — featured products (B2C=true, Vitrinurun=1).
    /// </summary>
    public class FruesProductCirclesViewComponent : ViewComponent
    {
        private readonly IProductImagesService _productImages;

        public FruesProductCirclesViewComponent(IProductImagesService productImages)
        {
            _productImages = productImages;
        }

        public IViewComponentResult Invoke(int take = 8, string title = null, string subtitle = null)
        {
            using var db = new NatraDbContext();
            var settings = db.Settings.FirstOrDefault();
            var products = db.Products.BrandActive(db).Where(x => x.B2C == true && x.Vitrinurun == 1).OrderByDescending(x => x.ID).Take(take).ToList();
            foreach (var p in products)
            {
                p.ProductImages = _productImages.GetByStockCode(p.stokKodu);
            }
            return View(new FruesProductCirclesModel
            {
                Products = products,
                Layout = string.IsNullOrWhiteSpace(settings?.FeaturedLayout) ? "Grid" : settings.FeaturedLayout,
                ShowHeader = settings?.ShowFeaturedHeader ?? true,
                Title = title ?? (string.IsNullOrWhiteSpace(settings?.FeaturedTitle) ? "Öne Çıkan Ürünler" : settings.FeaturedTitle),
                Subtitle = subtitle ?? (string.IsNullOrWhiteSpace(settings?.FeaturedSubtitle) ? "" : settings.FeaturedSubtitle)
            });
        }
    }

    public class FruesProductCirclesModel
    {
        public List<Products> Products { get; set; } = new();
        public string Layout { get; set; } = "Grid";
        public bool ShowHeader { get; set; } = true;
        public string Title { get; set; }
        public string Subtitle { get; set; }
    }
}
