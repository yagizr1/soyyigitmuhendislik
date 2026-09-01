using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class CustomerSegment : IEntity
    {
        public int UserId { get; set; }            // PK
        public int RecencyDays { get; set; }
        public int FrequencyCount { get; set; }
        public decimal MonetaryAmount { get; set; }
        public byte RScore { get; set; }           // 1-5 quintile
        public byte FScore { get; set; }
        public byte MScore { get; set; }
        public string Segment { get; set; }        // Champions | Loyal | Potential | AtRisk | Lost | New
        public DateTime ComputedAt { get; set; } = DateTime.Now;
    }
}
