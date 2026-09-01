using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateBasketLineTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateBasketLineTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                  "if not exists (select * from sysobjects where name='BasketLine' and xtype='U')" +
                  "BEGIN" +
                  " " +
                  "CREATE TABLE[dbo].[BasketLine](" +
                    "[Id][int] IDENTITY(1, 1) NOT NULL," +
                    "[ProductID] [int] NOT NULL," +
                    "[Quantity] [decimal](18, 2) NOT NULL," +
                    "[UserId] [int] NOT NULL," +
                    "[IyzicoToken] [nvarchar](40) NULL," +
                    "[OrderNumber] [nvarchar](100) NULL," +
                    "[IsPayed] [bit] NOT NULL," +
                    "[CreateDate] [datetime] NOT NULL," +
                    "[LastModifyDate] [datetime] NULL," +
                    "[Price] [decimal](18, 2) NOT NULL," +
                    "[PaymentStatus] [varchar](200) NULL," +
                "CONSTRAINT[PK_Basket] PRIMARY KEY CLUSTERED" +
                "(" +
                "[Id] ASC" +
                ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
                ") ON[PRIMARY]" +
                  " " +
                  "END";
        }
    }
}
