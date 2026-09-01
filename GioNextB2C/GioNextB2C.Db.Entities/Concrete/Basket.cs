using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Basket
    {
        public Basket()
        {
            Basketlines = new List<BasketLine>();
        }

        public List<BasketLine> Basketlines { get; set; }

        public decimal Total
        {
            get { return Math.Round(Basketlines.Sum(c => c.ProductsBasket.B2Csatisfiyati * c.Quantity), 2); }
        }

        // Puan indirimi — checkout öncesi kullanıcı tarafından session'a yazılır
        public decimal KullanilanPuan { get; set; }
        public decimal PuanIndirimTL { get; set; }
    }
}
