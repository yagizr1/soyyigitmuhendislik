using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateModellerTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateModellerTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                 "if not exists (select * from sysobjects where name='Modeller' and xtype='U')" +
                 "BEGIN" +
                 " " +
                 "CREATE TABLE[dbo].[Modeller](" +
                   "[ID][int] NOT NULL," +
                   "[ModelKodu] [nvarchar](50) NULL," +
                   "[MarkaKodu] [nvarchar](50) NULL," +
                   "[ModelTipi] [varchar](10) NULL" +
                 ") ON[PRIMARY]" +
                  " " +
                 "END";
        }
    }
}
