using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class PuanHareket : IEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Tip { get; set; }
        public decimal Puan { get; set; }
        public string Aciklama { get; set; }
        public string KaynakEvrak { get; set; }
        public string AdminUser { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
