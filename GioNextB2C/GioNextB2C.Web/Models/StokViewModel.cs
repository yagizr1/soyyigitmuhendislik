using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models
{
    public class StokViewModel: BaseViewModel
    {
        public Stok Stok { get; set; }

        public List<Stok> StokList { get; set; }
    }
}
