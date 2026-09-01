using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace GioNextB2C.Web.Models
{
    public class SettingsViewModel: BaseViewModel
    {
        public Settings Settings { get; set; }

        public List<Settings> SettingsList { get; set; }

        public Page Page { get; set; }

        public List<Page> PageList { get; set; }

        public List<Page> PagesListele { get; set; }

        public IFormFile[] LogoPathFile { get; set; }
    }
}
