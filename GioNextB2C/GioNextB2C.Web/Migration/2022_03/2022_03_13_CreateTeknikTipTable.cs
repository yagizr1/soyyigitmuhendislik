using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_13_CreateTeknikTipTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_13_CreateTeknikTipTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                  "if not exists (select * from sysobjects where name='Tekniktip' and xtype='U')" +
                  "BEGIN" +
                  " " +
                  "CREATE TABLE[dbo].[Tekniktip](" +
                    "[ID][int] NOT NULL," +
                    "[TeknikTipKodu] [nvarchar](50) NULL," +
                    "[MarkaKodu] [nvarchar](50) NULL," +
                    "[ModelKodu] [nvarchar](50) NULL," +
                    "[Aciklama] [nvarchar](150) NULL," +
                    "[OturumUUID] [nvarchar](40) NULL," +
                    "[USER] [nvarchar](20) NULL," +
                    "[MUSER] [nvarchar](20) NULL," +
                    "[RECDATE] [datetime] NULL," +
                    "[MRECDATE] [datetime] NULL," +
                    "[IlkYil] [int] NULL," +
                    "[SonYil] [int] NULL," +
                    "[BeygirGucu] [int] NULL," +
                    "[KasaTipi] [nvarchar](30) NULL," +
                    "[Kapi] [int] NULL," +
                    "[Yakit] [nvarchar](30) NULL," +
                    "[MotorHacmi] [nvarchar](20) NULL," +
                    "[Vites] [nvarchar](20) NULL" +
                ") ON[PRIMARY]" +
                   " " +
                   "END";
        }
    }
}
