using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;
namespace GioNextB2C.Db.Bussiness.Concrete {
    public class CollectionManager : ICollectionService {
        private readonly ICollectionDal _collectionDal;
        public CollectionManager(ICollectionDal d) { _collectionDal = d; }
        public List<Collection> GetAll() => _collectionDal.GetList();
    }
}
