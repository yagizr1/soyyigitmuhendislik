using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace GioNextB2C.Web.Models
{
    public class BannerViewModel : BaseViewModel
    {
        public Banner Banner { get; set; }

        public List<Banner> BannerList { get; set; }

        public IFormFile[] BannerPathFile { get; set; }
    }
}
