using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Wishlist : IEntity
    {
        public int WishlistId { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public DateTime AddedDate { get; set; }
    }
}
