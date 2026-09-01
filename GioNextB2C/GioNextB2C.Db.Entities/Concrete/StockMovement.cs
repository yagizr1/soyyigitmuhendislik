using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Stok hareket kaydı. MovementType: 0=Purchase (giriş), 1=Sale (sipariş çıkışı), 2=Adjustment (manuel/senkron), 3=Return (iade).
    /// Quantity işaretli (giriş +, çıkış -).
    /// </summary>
    public class StockMovement : IEntity
    {
        public int MovementId { get; set; }
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }
        public int MovementType { get; set; }
        public int? OrderId { get; set; }
        public string Note { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? CreatedByUserId { get; set; }
    }
}
