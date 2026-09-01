using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateKargoTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateKargoTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                 "if not exists (select * from sysobjects where name='Kargo' and xtype='U')" +
                 "BEGIN" +
                 " " +
                 "CREATE TABLE[dbo].[Kargo](" +
                   "[KargoID][int] IDENTITY(1, 1) NOT NULL," +
                   "[KargoName] [varchar](50) NULL," +
                   "[KargoFiyat] [decimal](18, 2) NOT NULL," +
                   "[KapidaOdeme] [decimal](18, 2) NOT NULL," +
                   "[KargoLogo] [varchar](max)NULL," +
                   "[Aktif] [int] NULL," +
                "CONSTRAINT[PK_Kargo_1] PRIMARY KEY CLUSTERED" +
                "(" +
                "[KargoID] ASC" +
                ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
                ") ON[PRIMARY] TEXTIMAGE_ON[PRIMARY]" +
                 " " +
                 "END";
        }
    }
}
