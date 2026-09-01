using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateOrderHTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateOrderHTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "if not exists (select * from sysobjects where name='OrderH' and xtype='U')" +
                "BEGIN" +
                " " +
                "CREATE TABLE[dbo].[OrderH](" +
                 "[OrderNumber][varchar](50) NULL," +
                 "[EvrakNo] [varchar](50) NULL," +
                 "[BelgeNo] [varchar](50) NULL," +
                 "[BelgeTuru] [varchar](50) NULL," +
                 "[KargoBedel] [decimal](18, 2) NOT NULL," +
                 "[KapidaOdemeBedel] [decimal](18, 2) NOT NULL," +
                 "[Status] [int] NULL," +
                 "[NatraStatus] [int] NULL," +
                 "[Total] [decimal](18, 2) NOT NULL," +
                 "[RecDate] [datetime] NOT NULL," +
                 "[Id] [int] IDENTITY(1, 1) NOT NULL," +
              "CONSTRAINT[PK_OrdersH] PRIMARY KEY CLUSTERED" +
              "(" +
              "[Id] ASC" +
              ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
              ") ON[PRIMARY]" +
                " " +
                "END";
        }
    }
}
