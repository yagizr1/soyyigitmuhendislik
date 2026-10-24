using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateOrderMailAddressTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateOrderMailAddressTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "if not exists (select * from sysobjects where name='OrderMailAddress' and xtype='U')" +
                "BEGIN" +
                " " +
                "CREATE TABLE[dbo].[OrderMailAddress](" +
                   "[OrderMailId][int] IDENTITY(1, 1) NOT NULL," +
                   "[MailAddress] [varchar](200) NOT NULL," +
                   "[IsActive] [bit] NOT NULL," +
                   "[CreateDate] [datetime] NOT NULL," +
                   "[ModifyDate] [datetime] NULL," +
               "PRIMARY KEY CLUSTERED" +
               "(" +
               "[OrderMailId] ASC" +
               ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
               ") ON[PRIMARY]" +
               " " +
               "END";
        }
    }
}
