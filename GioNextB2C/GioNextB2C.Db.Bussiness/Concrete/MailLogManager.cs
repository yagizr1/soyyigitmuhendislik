using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class MailLogManager : IMailLogService
    {
        private IMailLogDal _mailLogDal;

        public MailLogManager(IMailLogDal mailLogDal)
        {
            _mailLogDal = mailLogDal;
        }

        public void Add(MailLog mailLog)
        {
            _mailLogDal.Add(mailLog);
        }

        public void Delete(MailLog mailLog)
        {
            _mailLogDal.Delete(mailLog);
        }

        public List<MailLog> GetAll(Expression<Func<MailLog, bool>> filter = null)
        {
            throw new NotImplementedException();
        }

        public MailLog GetByID(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(MailLog mailLog)
        {
            throw new NotImplementedException();
        }
    }
}
