using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Models
{
    public class CategoryViewsModel : BaseViewModel
    {
        public List<Category> Categories { get; set; }

        public List<Category> CategoryList { get; set; }

        public Category Category { get; set; }

        public List<Settings> SettingsList { get; set; }

        public Model Model { get; set; }

        public List<Model> ModelList { get; set; }

        public List<Products> ProductsList { get; set; }

        public Branding Branding { get; set; }

        public List<Branding> BrandingList { get; set; }

        public Settings Settings { get; set; }

        public IFormFile[] BannerPathFile { get; set; }
    }
}
