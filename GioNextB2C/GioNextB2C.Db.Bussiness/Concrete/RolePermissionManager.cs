using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class RolePermissionManager : IRolePermissionService
    {
        private readonly IRolePermissionDal _rolePermissionDal;

        public RolePermissionManager(IRolePermissionDal rolePermissionDal)
        {
            _rolePermissionDal = rolePermissionDal;
        }

        public List<RolePermission> GetAll()
        {
            return _rolePermissionDal.GetList();
        }
    }
}
