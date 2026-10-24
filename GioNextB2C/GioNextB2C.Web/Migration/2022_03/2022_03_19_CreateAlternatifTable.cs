using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateAlternatifTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateAlternatifTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
               "if not exists (select * from sysobjects where name='Alternatif' and xtype='U')" +
                   "BEGIN" +
                   " " +
                   "CREATE TABLE[dbo].[Alternatif](" +
                     "[ID][int] IDENTITY(1, 1) NOT NULL," +
                     "[StokKodu] [varchar](50) NULL," +
                     "[Marka] [varchar](50) NULL," +
                     "[OzelKod1] [varchar](50) NULL," +
                     "[OzelKod2] [varchar](50) NULL," +
                     "[Tipi] [int] NULL," +
                     "[OEMNo] [varchar](50) NULL," +
                     "[OEMNoAciklama] [varchar](50) NULL," +
                     "[UUID] [varchar](50) NULL," +
                     "[TeknikTip] [varchar](50) NULL," +
                     "[Kasa] [varchar](50) NULL," +
                     "[IlkYil] [varchar](50) NULL," +
                     "[SonYil] [varchar](50) NULL," +
                     "[BeygirGucu] [varchar](50) NULL," +
                     "[KasaTipi] [varchar](50) NULL," +
                     "[Yakit] [varchar](50) NULL," +
                     "[MotorHacmi] [varchar](50) NULL," +
                     "[Vites] [varchar](50) NULL," +
                     "[Model] [varchar](50) NULL," +
                     "[AlternatifStokKodu] [varchar](50) NULL," +
                "CONSTRAINT[PK_Alternatif] PRIMARY KEY CLUSTERED" +
                "(" +
                "[ID] ASC" +
                ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
                ") ON[PRIMARY]" +
                   " " +
                   "END";
        }
    }
}
