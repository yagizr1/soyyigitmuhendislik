using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2022_07
{
    public class _2022_07_16_CreateProductImagesTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_07_16_CreateProductImagesTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return "CREATE TABLE [dbo].[ProductImages](" +
                   "[Id][int] IDENTITY(1, 1) NOT NULL," +
                   "[StockCode] [varchar](50) NOT NULL," +
                   "[ImageUrl] [varchar](2000) NULL," +
                   "[IsActive] [bit] NOT NULL," +
                   "[CreateDate] [datetime] NOT NULL," +
                   "[ModifyDate] [datetime] NULL," +
                   "[SeqNumber] [smallint] NOT NULL," +
               " CONSTRAINT[PK_ProductImages] PRIMARY KEY CLUSTERED" +
               "(" +
               "   [Id] ASC" +
               ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
               ") ON[PRIMARY]";
        }
    }
}
