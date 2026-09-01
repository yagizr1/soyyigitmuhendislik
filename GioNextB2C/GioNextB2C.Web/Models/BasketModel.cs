using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models
{
    public class BasketModel : BaseViewModel
    {
        public Dictionary<int, int> Products { get; set; }
    }
}
