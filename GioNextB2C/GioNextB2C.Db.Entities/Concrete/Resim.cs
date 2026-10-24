using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Core.Entities;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Resim : IEntity
    {
        public int Id { get; set; }
        public string StokKodu { get; set; }
        public string yol { get; set; }
    }
}
