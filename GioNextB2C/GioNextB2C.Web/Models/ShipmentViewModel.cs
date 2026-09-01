using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace GioNextB2C.Web.Models
{
    public class ShipmentViewModel: BaseViewModel
    {
        public Kargo Kargo { get; set; }

        public List<Kargo> KargoLsit { get; set; }

        public IFormFile[] LogoPathFile { get; set; }
    }
}
