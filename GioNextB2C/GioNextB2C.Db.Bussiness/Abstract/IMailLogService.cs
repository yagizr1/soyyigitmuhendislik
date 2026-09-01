using GioNextB2C.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IMailLogService
    {
        List<MailLog> GetAll(Expression<Func<MailLog, bool>> filter = null);

        void Update(MailLog mailLog);

        void Add(MailLog mailLog);

        void Delete(MailLog mailLog);

        MailLog GetByID(int id);
    }
}
