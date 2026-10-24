using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateBannerTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateBannerTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
               "if not exists (select * from sysobjects where name='Banner' and xtype='U')" +
               "BEGIN" +
               " " +
               "CREATE TABLE[dbo].[Banner](" +
                 "[BannerID][int] NULL," +
                 "[BannerPath] [varchar](250) NULL," +
                 "[BannerTitle] [varchar](250) NULL," +
                 "[BannerUrl] [varchar](250) NULL," +
                 "[BannerType] [int] NULL," +
                 "[BannerrrID] [int] IDENTITY(1, 1) NOT NULL," +
            "CONSTRAINT[PK_Banner] PRIMARY KEY CLUSTERED" +
            "(" +
            "[BannerrrID] ASC" +
            ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
            ") ON[PRIMARY]" +
               " " +
               "END";
        }
    }
}
