using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;
namespace GioNextB2C.Web.Models
{
    public class DashboardViewModel : BaseViewModel
    {
        public Products Products { get; set; }

        public List<Products> ProductsList { get; set; }

        public Branding Branding { get; set; }

        public List<Branding> BrandingList { get; set; }

        public Model Model { get; set; }

        public List<Model> ModelList { get; set; }

        public List<Category> Categories { get; set; }

        public List<Settings> SettingsList { get; set; }

        public Category Category { get; set; }

        public Order Orders { get; set; }

        public List<Order> OrderList { get; set; }
    }
}
