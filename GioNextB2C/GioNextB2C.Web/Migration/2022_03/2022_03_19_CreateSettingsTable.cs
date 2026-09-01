using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateSettingsTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateSettingsTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
               "if not exists (select * from sysobjects where name='Settings' and xtype='U')" +
               "BEGIN" +
               " " +
               "CREATE TABLE[dbo].[Settings](" +
                  "[SettingID][int] NULL," +
                  "[CompanyName] [varchar](75) NULL," +
                  "[Description] [varchar](max)NULL," +
                  "[Title] [varchar](max)NULL," +
                  "[Phone] [varchar](25) NULL," +
                  "[Mobile] [varchar](25) NULL," +
                  "[Address] [varchar](max)NULL," +
                  "[Email] [varchar](50) NULL," +
                  "[Logo] [varchar](150) NULL," +
                  "[Keyword] [varchar](max)NULL," +
                  "[GgUID] [varchar](max)NULL," +
                  "[Map] [varchar](max)NULL," +
                  "[WorkTime] [nchar](20) NULL," +
                  "[Facebook] [varchar](150) NULL," +
                  "[Instagram] [varchar](150) NULL," +
                  "[Twitter] [varchar](150) NULL," +
                  "[id] [int] IDENTITY(1, 1) NOT NULL," +
                  "[ApiKey] [varchar](150) NULL," +
                  "[SecretKey] [varchar](150) NULL," +
                  "[Reservation] [int] NULL," +
                  "[SiteAddress] [varchar](30) NULL," +
                  "[ApiUrl] [varchar](100) NULL," +
                  "[ResimURL] [varchar](150) NULL," +
                  "[ErpIP] [varchar](70) NULL," +
                  "[ErpPort] [varchar](50) NULL," +
                  "[ErpDatabase] [varchar](50) NULL," +
                  "[ErpPassword] [varchar](100) NULL," +
                  "[AALimit] [varchar](10) NULL," +
                  "[UcretsizKargo] [decimal](18, 2) NOT NULL," +
                  "[N11ApiKey] [varchar](100) NULL," +
                  "[N11ApiSecret] [varchar](100) NULL," +
                  "[N11TeslimatSablonu] [varchar](100) NULL," +
                  "[SayfadaGoster] [int] NOT NULL," +
                  "[AnsayfaKatLimit] [int] NOT NULL," +
                  "[MenuLimit] [int] NOT NULL," +
                  "[TeslimatSaat] [int] NULL," +
                  "[Theme] [varchar](75) NULL," +
                  "[MenuDesign] [varchar](15) NULL," +
                  "[FacebookDomainVerification] [varchar](1000) NULL," +
                  "[FacebooxPixelScript] [varchar](1000) NULL," +
                  "[FacebooxPixelNonScript] [varchar](1000) NULL," +
                "CONSTRAINT[PK_Settings] PRIMARY KEY CLUSTERED" +
                "(" +
                "[id] ASC" +
                ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
                ") ON[PRIMARY] TEXTIMAGE_ON[PRIMARY]" +
               " " +
               "END";
        }
    }
}
