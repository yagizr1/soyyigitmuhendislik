using Microsoft.AspNetCore.Mvc.RazorPages;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Page = GioNextB2C.Db.Entities.Concrete.Page;

namespace GioNextB2C.Web.Models
{
    public class PageViewModel: BaseViewModel
    {
        public Page Page { get; set; }

        public List<Page> PageList { get; set; }

        public List<Page> PagesListele { get; set; }

        public List<Settings> SettingsList { get; set; }
    }
}
