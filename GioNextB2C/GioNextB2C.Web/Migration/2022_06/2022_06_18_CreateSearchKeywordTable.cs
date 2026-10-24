using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Migration._2022_06
{
    public class _2022_06_18_CreateSearchKeywordTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_06_18_CreateSearchKeywordTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                  "CREATE TABLE [dbo].[SearchKeyword](" +
                    "[SearchKeywordKey][varchar](100) NOT NULL," +
                    "[IsActive] [bit] NOT NULL," +
                    "[RecDate] [datetime] NOT NULL," +
                    "[MRecDate] [datetime] NULL," +
             " CONSTRAINT[PK_SearchKeyword] PRIMARY KEY CLUSTERED" +
             "([SearchKeywordKey] ASC" +
             ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
             ") ON[PRIMARY]";
        }
    }
}
