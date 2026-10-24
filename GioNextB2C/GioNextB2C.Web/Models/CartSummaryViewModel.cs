using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Models
{
    public class CartSummaryViewModel : BaseViewModel
    {
        public Basket Basket { get; set; }

        public User User { get; set; }

        public List<User> UserList { get; set; }

        public List<Category> Categories { get; set; }

        public Products Products { get; set; }

        public List<Products> ProductsList { get; set; }

        public District District { get; set; }

        public List<District> DistrictList { get; set; }

        public City City { get; set; }

        public List<City> CityList { get; set; }

        public List<Settings> SettingsList { get; set; }

        public Kargo Kargo { get; set; }

        public List<Kargo> KargoLsit { get; set; }

        public Bank Bank { get; set; }

        public List<Bank> BankList { get; set; }

        public List<OrderH> OrdersHList { get; set; }

        public OrderH OrdersH { get; set; }
    }
}
