using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2CWebApi.Models
{
    public class ProductsViewModel
    {

        public Products Products { get; set; }
        public List<Products>ProductsList { get; set; }
    }
}
