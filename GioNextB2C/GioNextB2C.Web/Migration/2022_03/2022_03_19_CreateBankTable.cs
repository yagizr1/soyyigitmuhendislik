using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateBankTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateBankTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                  "if not exists (select * from sysobjects where name='Bank' and xtype='U')" +
                  "BEGIN" +
                  " " +
                  "CREATE TABLE[dbo].[Bank](" +
                    "[BankID][int] IDENTITY(1, 1) NOT NULL," +
                    "[BankName] [nvarchar](50) NULL," +
                    "[BankIban] [nvarchar](50) NULL," +
                    "[BankLogo] [nvarchar](max)NULL," +
                 "CONSTRAINT[PK_Bank] PRIMARY KEY CLUSTERED" +
                 "(" +
                 "[BankID] ASC" +
                 ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
                 ") ON[PRIMARY] TEXTIMAGE_ON[PRIMARY]" +
                  " " +
                  "END";
        }
    }
}
