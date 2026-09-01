using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class ProductReviewManager : IProductReviewService
    {
        private readonly IProductReviewDal _productReviewDal;

        public ProductReviewManager(IProductReviewDal productReviewDal)
        {
            _productReviewDal = productReviewDal;
        }

        public List<ProductReview> GetAll()
        {
            return _productReviewDal.GetList();
        }
    }
}
