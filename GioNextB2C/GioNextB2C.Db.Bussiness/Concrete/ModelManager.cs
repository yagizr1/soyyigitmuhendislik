using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class ModelManager : IModelServices
    {
        private IModelDal _modelDal;

        public ModelManager(IModelDal modelDal)
        {
            _modelDal = modelDal;
        }

        public List<Model> GetAll()
        {
            throw new NotImplementedException();
        }

        public void Add(Model model)
        {
            _modelDal.Add(model);
        }
    }
}
