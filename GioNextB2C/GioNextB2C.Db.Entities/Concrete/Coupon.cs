using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// İndirim kuponu. DiscountType: 0=Yüzde (DiscountValue 0-100), 1=Sabit Tutar.
    /// </summary>
    public class Coupon : IEntity
    {
        public int CouponId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public int DiscountType { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal MinBasketTotal { get; set; }
        public decimal MaxDiscount { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidUntil { get; set; }
        public int UsageLimit { get; set; }
        public int UsedCount { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
