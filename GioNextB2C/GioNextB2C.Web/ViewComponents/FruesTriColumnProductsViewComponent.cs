using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Db.Bussiness.Abstract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using GioNextB2C.Web.Helpers;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// 3 sütun ürün listesi: ÖNE ÇIKAN ÜRÜNLER / EN İYİ PUAN ALAN ÜRÜNLER / EN ÇOK SATAN ÜRÜNLER.
    /// Her sütunda perColumn kadar ürün (varsayılan 3).
    /// </summary>
    public class FruesTriColumnProductsViewComponent : ViewComponent
    {
        private readonly IProductImagesService _productImages;
        public FruesTriColumnProductsViewComponent(IProductImagesService productImages) { _productImages = productImages; }

        public IViewComponentResult Invoke(int perColumn = 3)
        {
            using var db = new NatraDbContext();
            var b2cActive = db.Products.AsNoTracking().BrandActive(db).Where(p => p.B2C == true);

            var featured = SafeList(b2cActive.Where(p => p.Vitrinurun == 1).OrderByDescending(p => p.ID).Take(perColumn));
            var topRated = SafeList(b2cActive.OrderByDescending(p => p.ID).Skip(perColumn).Take(perColumn));
            var topSale = SafeList(b2cActive.OrderByDescending(p => p.StokBakiye).Take(perColumn));

            Hydrate(featured); Hydrate(topRated); Hydrate(topSale);

            return View(new FruesTriColumnModel { Featured = featured, TopRated = topRated, TopSale = topSale });
        }

        private List<Products> SafeList(IQueryable<Products> q) { try { return q.ToList(); } catch { return new(); } }
        private void Hydrate(List<Products> list) { foreach (var p in list) p.ProductImages = _productImages.GetByStockCode(p.stokKodu); }
    }

    public class FruesTriColumnModel
    {
        public List<Products> Featured { get; set; } = new();
        public List<Products> TopRated { get; set; } = new();
        public List<Products> TopSale { get; set; } = new();
    }
}
