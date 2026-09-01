using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System.Collections.Generic;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class AdminNotificationManager : IAdminNotificationService
    {
        private readonly IAdminNotificationDal _adminNotificationDal;

        public AdminNotificationManager(IAdminNotificationDal adminNotificationDal)
        {
            _adminNotificationDal = adminNotificationDal;
        }

        public List<AdminNotification> GetAll()
        {
            return _adminNotificationDal.GetList();
        }
    }
}
