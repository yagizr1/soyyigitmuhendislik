using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class OrderH : IEntity
    {
        [Key]
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string EvrakNo { get; set; }
        public string BelgeNo { get; set; }
        public string BelgeTuru { get; set; }
        public DateTime RecDate { get; set; }
        public decimal Total { get; set; }
        public decimal KargoBedel { get; set; }
        public decimal KapidaOdemeBedel { get; set; }
        public int? Status { get; set; }
        public int? NatraStatus { get; set; }

        public int? CouponId { get; set; }
        public decimal DiscountAmount { get; set; }
    }
}
