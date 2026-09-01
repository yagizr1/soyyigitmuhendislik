using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateOrderTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateOrderTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "if not exists (select * from sysobjects where name='Order' and xtype='U')" +
                "BEGIN" +
                " " +
                "CREATE TABLE[dbo].[Order](" +
                   "[OrderID][int] IDENTITY(1, 1) NOT NULL," +
                   "[OrderNumber] [varchar](50) NULL," +
                   "[UserID] [int] NULL," +
                   "[ProductID] [int] NULL," +
                   "[Quantiy] [decimal](18, 0) NULL," +
                   "[AddedDate] [datetime] NOT NULL," +
                   "[Status] [int] NULL," +
                   "[Price] [decimal](18, 2) NOT NULL," +
                   "[PaymentType] [int] NULL," +
                   "[Bank] [int] NULL," +
                   "[EkBedel] [decimal](18, 2) NULL," +
                   "[Ip] [nchar](50) NULL," +
                   "[Kargo] [decimal](18, 2) NULL," +
                   "[OrderHId] [int] NOT NULL," +
                 "CONSTRAINT[PK_Orders] PRIMARY KEY CLUSTERED" +
                 "(" +
                 "[OrderID] ASC" +
                 ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
                 ") ON[PRIMARY]" +
                " " +
                "END";
        }
    }
}
