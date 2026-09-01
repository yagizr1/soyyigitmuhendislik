using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class SalesTarget : IEntity
    {
        public int Id { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public string Scope { get; set; }          // General | Category | Brand
        public string ScopeRef { get; set; }       // Category ID veya Brand kodu
        public string TargetType { get; set; }     // Revenue | OrderCount | NewCustomer | AvgBasket
        public decimal TargetAmount { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
