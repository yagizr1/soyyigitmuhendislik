using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Frues Clean 4-Column footer — INFO / SHOP / NEWSLETTERS sütunları + sosyal medya + ödeme ikonları.
    /// </summary>
    public class FruesFooterViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int variant = 1)
        {
            using var db = new NatraDbContext();
            var s = db.Settings.FirstOrDefault();
            var model = new FruesFooterModel
            {
                Variant = variant,
                Logo = s?.Logo,
                CompanyName = string.IsNullOrWhiteSpace(s?.CompanyName) ? s?.Title : s.CompanyName,
                Address = s?.Address,
                Email = s?.Email,
                Phone = s?.Phone,
                Facebook = s?.Facebook,
                Twitter = s?.Twitter,
                Instagram = s?.Instagram
            };
            return View(model);
        }
    }

    public class FruesFooterModel
    {
        public int Variant { get; set; }
        public string Logo { get; set; }
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Facebook { get; set; }
        public string Twitter { get; set; }
        public string Instagram { get; set; }
    }
}
