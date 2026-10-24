using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Kargo : IEntity
    {
        public int KargoID { get; set; }
        public string KargoName { get; set; }
        public decimal KargoFiyat { get; set; }
        public decimal KapidaOdeme { get; set; }
        public string KargoLogo { get; set; }
        public int? Aktif { get; set; }
        [NotMapped]
        public IFormFile LogoPathFile { get; set; }
    }
}
