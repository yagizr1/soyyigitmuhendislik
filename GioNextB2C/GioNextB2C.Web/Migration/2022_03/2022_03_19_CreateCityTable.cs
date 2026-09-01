using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateCityTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateCityTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                 "if not exists (select * from sysobjects where name='City' and xtype='U')" +
                 "BEGIN" +
                 " " +
                 "CREATE TABLE[dbo].[City](" +
                  "[CityID][int] NULL," +
                  "[CityName] [varchar](50) NULL" +
                ") ON[PRIMARY]" +
                 " " +
                 "END";
        }
    }
}
