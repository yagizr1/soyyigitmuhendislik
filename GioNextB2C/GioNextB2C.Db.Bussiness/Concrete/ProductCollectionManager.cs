using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;
namespace GioNextB2C.Db.Bussiness.Concrete {
    public class ProductCollectionManager : IProductCollectionService {
        private readonly IProductCollectionDal _productCollectionDal;
        public ProductCollectionManager(IProductCollectionDal d) { _productCollectionDal = d; }
        public List<ProductCollection> GetAll() => _productCollectionDal.GetList();
    }
}
