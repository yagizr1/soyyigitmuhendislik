using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_13_CreateBrandingTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_13_CreateBrandingTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "if not exists (select * from sysobjects where name='Branding' and xtype='U')" +
                "BEGIN" +
                " " +
                "CREATE TABLE[dbo].[Branding](" +
                  "[ID][int] NULL," +
                  "[MarkaKodu] [varchar](50) NULL," +
                  "[MarkaID] [nvarchar](50) NULL," +
                  "[Aktif] [varchar](1) NULL," +
                  "[MarkaTipi] [varchar](10) NULL," +
                  "[TestID] [int] IDENTITY(1, 1) NOT NULL," +
                "CONSTRAINT[PK_Branding] PRIMARY KEY CLUSTERED" +
                "(" +
                   "[TestID] ASC" +
                ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
              ") ON[PRIMARY]" +
                " " +
                "END";
        }
    }
}
