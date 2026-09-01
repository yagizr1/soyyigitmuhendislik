using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Frues promo banner — Banner tablosundan BannerType=2 (promo) ilk kayıt.
    /// Shopify Frues "20% OFF Water Apple" banner mantığı.
    /// </summary>
    public class FruesPromoBannerViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            using var db = new NatraDbContext();
            Banner promo = null;
            try
            {
                // Projection — NULL int kolon crash önlemi
                promo = db.Banner
                    .AsNoTracking()
                    .Where(b => b.BannerType == 2)
                    .OrderByDescending(b => b.BannerID)
                    .Select(b => new Banner
                    {
                        BannerID = b.BannerID,
                        BannerTitle = b.BannerTitle,
                        BannerUrl = b.BannerUrl,
                        BannerType = b.BannerType,
                        BannerPath = b.BannerPath,
                        MobileImagePath = b.MobileImagePath,
                        ButtonText = b.ButtonText,
                        IsActive = b.IsActive
                    })
                    .FirstOrDefault();
            }
            catch { }
            return View(promo);
        }
    }
}
