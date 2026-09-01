using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class ProductEmbeddingManager : IProductEmbeddingService
    {
        private readonly IProductEmbeddingDal _productEmbeddingDal;

        public ProductEmbeddingManager(IProductEmbeddingDal productEmbeddingDal)
        {
            _productEmbeddingDal = productEmbeddingDal;
        }

        public List<ProductEmbedding> GetAll()
        {
            return _productEmbeddingDal.GetList();
        }
    }
}
