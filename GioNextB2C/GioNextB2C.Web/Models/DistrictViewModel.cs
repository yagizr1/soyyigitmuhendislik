using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models
{
    public class DistrictViewModel: BaseViewModel
    {
        public District District { get; set; }

        public List<District> DistrictList { get; set; }
    }
}
