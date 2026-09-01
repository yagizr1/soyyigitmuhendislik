using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Models
{
    public class AlternatifViewModel : BaseViewModel
    {
        public Alternatif Alternatif { get; set; }

        public List<Alternatif> AlternatifList { get; set; }

        public Products Products { get; set; }

        public List<Products> ProductsList { get; set; }

        public List<Settings> SettingsList { get; set; }
    }
}
