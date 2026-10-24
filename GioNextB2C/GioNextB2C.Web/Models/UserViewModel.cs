using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Models
{
    public class UserViewModel: BaseViewModel
    {
        public User User { get; set; }

        public List<User> UserList { get; set; }

        public Order Order { get; set; }

        public List<Order> OrderList { get; set; }

        public Products Products { get; set; }

        public List<Products> ProductsList { get; set; }

        public List<Settings> SettingsList { get; set; }

        public City City { get; set; }

        public List<City> CityList { get; set; }

        public List<District> DistrictList { get; set; }

        public District District { get; set; }
    }
}
