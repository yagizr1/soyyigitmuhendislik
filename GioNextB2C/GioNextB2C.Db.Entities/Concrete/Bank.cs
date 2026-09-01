using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Bank : IEntity
    {
        public int BankID { get; set; }
        public string BankName { get; set; }
        public string BankIban { get; set; }
        public string BankLogo { get; set; }
        [NotMapped]
        public IFormFile LogoPathFile { get; set; }
    }
}
