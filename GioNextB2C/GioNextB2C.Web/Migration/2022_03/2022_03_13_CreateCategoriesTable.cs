using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_13_CreateCategoriesTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_13_CreateCategoriesTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                  "if not exists (select * from sysobjects where name='Categories' and xtype='U')" +
                  "BEGIN" +
                  " " +
                  "CREATE TABLE[dbo].[Categories](" +
                     "[ID][int] IDENTITY(1, 1) NOT NULL," +
                     "[Pr_name] [varchar](50) NULL," +
                     "[Pr_parent] [int] NULL," +
                     "[Pr_id] [int] NULL," +
                     "[Pr_View] [int] NULL," +
                     "[Tipi] [int] NULL," +
                     "[Seviye] [int] NULL," +
                     "[n11ID] [int] NULL," +
                     "[n11CatTree] [nvarchar](350) NULL," +
                     "[Sira] [int] NULL," +
                     "[BannerPath] [varchar](250) NULL," +
                   "CONSTRAINT[PK_Categories] PRIMARY KEY CLUSTERED" +
                   "(" +
                    "[ID] ASC" +
                    ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
                  ") ON[PRIMARY]" +
                  " " +
                  "END";
        }
    }
}
