using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class ProductReview : IEntity
    {
        public int ReviewId { get; set; }
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public byte Rating { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public bool IsApproved { get; set; }
        public string AdminReply { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
}
