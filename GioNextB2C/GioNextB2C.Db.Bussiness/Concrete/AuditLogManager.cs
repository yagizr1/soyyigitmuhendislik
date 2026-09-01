using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class AuditLogManager : IAuditLogService
    {
        private readonly IAuditLogDal _auditLogDal;

        public AuditLogManager(IAuditLogDal auditLogDal)
        {
            _auditLogDal = auditLogDal;
        }

        public List<AuditLog> GetAll()
        {
            return _auditLogDal.GetList();
        }
    }
}
