using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Models
{
    public class BrandingViewModel : BaseViewModel
    {
        public Branding Branding { get; set; }

        public List<Branding> BrandingList { get; set; }

        public List<Settings> SettingsList { get; set; }

        public List<Products> ProductsList { get; set; }
    }
}
