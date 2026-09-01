using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Müşteriye gösterilen kişiselleştirilmiş öneri kaydı. Reason: "history", "wishlist", "cooccur", "semantic".
    /// </summary>
    public class RecommendationLog : IEntity
    {
        public int RecommendationLogId { get; set; }
        public int? UserId { get; set; }
        public string SessionId { get; set; }
        public int ProductId { get; set; }
        public decimal Score { get; set; }
        public string Reason { get; set; }
        public string Source { get; set; }
        public DateTime ShownAt { get; set; }
        public bool Clicked { get; set; }
        public DateTime? ClickedAt { get; set; }
    }
}
