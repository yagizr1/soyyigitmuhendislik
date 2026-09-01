using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class PuanKatalogTalep : IEntity
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int KatalogId { get; set; }
        public string UrunAd { get; set; }
        public decimal PuanFiyati { get; set; }
        public string Durum { get; set; } = "beklemede";
        public string TalepNot { get; set; }
        public DateTime Tarih { get; set; }
        public DateTime? OnayTarihi { get; set; }
        public string OnayUser { get; set; }
    }
}
