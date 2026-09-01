using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;
namespace GioNextB2C.Db.Bussiness.Concrete {
    public class ColorSwatchGroupManager : IColorSwatchGroupService {
        private readonly IColorSwatchGroupDal _colorSwatchGroupDal;
        public ColorSwatchGroupManager(IColorSwatchGroupDal d) { _colorSwatchGroupDal = d; }
        public List<ColorSwatchGroup> GetAll() => _colorSwatchGroupDal.GetList();
    }
}
