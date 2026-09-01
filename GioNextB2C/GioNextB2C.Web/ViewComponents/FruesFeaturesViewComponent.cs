using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Frues features bar — 4 sütun trust badge.
    /// Settings.FeaturesVisible flag'i kontrol eder; false ise hiç render etmez.
    /// </summary>
    public class FruesFeaturesViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            using var db = new NatraDbContext();
            bool visible = true; // varsayılan: göster
            try
            {
                var s = db.Settings.FirstOrDefault();
                if (s != null && s.FeaturesVisible.HasValue) visible = s.FeaturesVisible.Value;
            }
            catch { }
            return View(visible);
        }
    }
}
