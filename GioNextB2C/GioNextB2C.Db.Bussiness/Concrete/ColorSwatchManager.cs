using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;
namespace GioNextB2C.Db.Bussiness.Concrete {
    public class ColorSwatchManager : IColorSwatchService {
        private readonly IColorSwatchDal _colorSwatchDal;
        public ColorSwatchManager(IColorSwatchDal d) { _colorSwatchDal = d; }
        public List<ColorSwatch> GetAll() => _colorSwatchDal.GetList();
    }
}
