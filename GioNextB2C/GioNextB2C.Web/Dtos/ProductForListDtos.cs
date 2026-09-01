using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Dtos
{
    public class ProductForListDtos
    {
        public string stokKodu { get; set; }
        public string stokAciklamasi { get; set; }
        public string olcuBirimi1 { get; set; }
        public string olcuBirimi2 { get; set; }
        public double carpan { get; set; }
        public double satisFiyati1 { get; set; }
        public double satisFiyati2 { get; set; }
        public double satisIskonto { get; set; }
        public int? dovizKodu { get; set; }
        public double dovizSatisFiyati1 { get; set; }
        public double dovizSatisFiyati2 { get; set; }
        public string barkod1 { get; set; }
        public int? gmno { get; set; }
        public string marka { get; set; }
        public string grup { get; set; }
        public string urunCinsi { get; set; }
    }
}
