using GioNextB2C.Core.Entities;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models
{
    public class OrderViewModel: BaseViewModel
    {
        public Order Orders { get; set; }

        public List<Order> OrderList { get; set; }

        public Products Products { get; set; }

        public List<Products> ProductsList { get; set; }

        public Kargo Kargo { get; set; }

        public List<Kargo> KargoLsit { get; set; }

        public Bank Bank { get; set; }

        public List<Bank> BankList { get; set; }

        public City City { get; set; }

        public List<City> CityList { get; set; }

        public District District { get; set; }

        public List<District> DistrictList { get; set; }

        public List<Settings> SettingsList { get; set; }
    }
}
