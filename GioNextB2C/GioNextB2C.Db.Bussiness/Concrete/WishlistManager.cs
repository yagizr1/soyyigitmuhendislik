using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class WishlistManager : IWishlistService
    {
        private readonly IWishlistDal _wishlistDal;

        public WishlistManager(IWishlistDal wishlistDal)
        {
            _wishlistDal = wishlistDal;
        }

        public List<Wishlist> GetAll()
        {
            return _wishlistDal.GetList();
        }
    }
}
