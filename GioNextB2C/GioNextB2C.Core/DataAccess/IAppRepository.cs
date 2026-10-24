using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Core.DataAccess
{
    public interface IAppRepository
    {
        void Add2<T>(T entity);
        void Delete2<T>(T entity);
        bool SaveAll();
    }
}
