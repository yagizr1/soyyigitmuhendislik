using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace GioNextB2C.Web.Models
{
    public class BankViewModel : BaseViewModel
    {
        public Bank Bank { get; set; }

        public List<Bank> BankList { get; set; }

        public IFormFile[] LogoPathFile { get; set; }
    }
}
