using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class ProductGalleryImageManager : IProductGalleryImageService
    {
        private readonly IProductGalleryImageDal _productGalleryImageDal;

        public ProductGalleryImageManager(IProductGalleryImageDal productGalleryImageDal)
        {
            _productGalleryImageDal = productGalleryImageDal;
        }

        public List<ProductGalleryImage> GetAll()
        {
            return _productGalleryImageDal.GetList();
        }
    }
}
