using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;
namespace GioNextB2C.Db.Bussiness.Concrete {
    public class ProductVariantManager : IProductVariantService {
        private readonly IProductVariantDal _productVariantDal;
        public ProductVariantManager(IProductVariantDal d) { _productVariantDal = d; }
        public List<ProductVariant> GetAll() => _productVariantDal.GetList();
    }
}
