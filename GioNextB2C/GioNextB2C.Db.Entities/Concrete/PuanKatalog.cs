using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class PuanKatalog : IEntity
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public decimal PuanFiyati { get; set; }
        public string ResimUrl { get; set; }
        public int? Stok { get; set; }
        public byte Aktif { get; set; } = 1;
        public int Sira { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
