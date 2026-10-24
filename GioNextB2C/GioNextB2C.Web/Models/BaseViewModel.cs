using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models
{
    public class BaseViewModel
    {
        public BaseViewModel()
        {
            PaginationModel = new PaginationModel();
        }

        public PaginationModel PaginationModel;
    }
}
