using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models
{
    public class CityViewModel : BaseViewModel
    {
        public City City { get; set; }

        public List<City> CityList { get; set; }
    }
}
