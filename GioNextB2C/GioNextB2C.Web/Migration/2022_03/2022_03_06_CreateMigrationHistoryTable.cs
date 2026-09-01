using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_06_CreateMigrationHistoryTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_06_CreateMigrationHistoryTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return "CREATE TABLE [dbo].[MigrationHistory](" +
                   "[MigrationName][varchar](200) NOT NULL," +
                   "[CreateDate][datetime] NOT NULL," +
                   "[IsExecuted] [bit] NOT NULL," +
                   "[ErrorMessage][varchar](2000) NULL," +
                        "CONSTRAINT[PK_MİgrationHistory] PRIMARY KEY CLUSTERED" +
                          "(" +
                          "[MigrationName] ASC" +
                          ")WITH(PAD_INDEX = OFF, " +
                                 "STATISTICS_NORECOMPUTE = OFF, " +
                                 "IGNORE_DUP_KEY = OFF, " +
                                 "ALLOW_ROW_LOCKS = ON, " +
                                 "ALLOW_PAGE_LOCKS = ON, " +
                                 "OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
                  ") ON[PRIMARY]";
        }
    }
}
