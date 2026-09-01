using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace GioNextB2C.Web.ViewComponents
{
    public class HeaderLogoViewComponent : ViewComponent
    {
        private readonly NatraDbContext _db;

        public HeaderLogoViewComponent(NatraDbContext db)
        {
            _db = db;
        }

        public IViewComponentResult Invoke()
        {
            var logoUrl = "/Content/assets-backend/images/brand/logo.png";
            try
            {
                var settings = _db.Settings.AsNoTracking().FirstOrDefault();
                if (settings != null && !string.IsNullOrEmpty(settings.Logo))
                {
                    logoUrl = settings.Logo.StartsWith("/")
                        ? settings.Logo
                        : "/" + settings.Logo.TrimStart('/');
                }
            }
            catch
            {
                /* fallback to default */
            }

            return View(model: logoUrl);
        }
    }
}
