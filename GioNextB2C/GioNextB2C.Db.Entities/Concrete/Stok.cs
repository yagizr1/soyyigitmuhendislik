using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Stok : IEntity
    {
        public int ID { get; set; }
        public string StokKodu { get; set; }
        public string GirenMiktar { get; set; }
        public string CikanMiktar { get; set; }
    }
}
