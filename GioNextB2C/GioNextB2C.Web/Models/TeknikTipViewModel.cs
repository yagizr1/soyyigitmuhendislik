using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Models
{
    public class TeknikTipViewModel: BaseViewModel
    {
        public TeknikTip TeknikTip { get; set; }

        public List<TeknikTip> TeknikTipList { get; set; }

        public Branding Branding { get; set; }

        public List<Branding> BrandingList { get; set; }

        public Model Model { get; set; }

        public List<Model> ModelList { get; set; }

        public List<Settings> SettingsList { get; set; }
    }
}
