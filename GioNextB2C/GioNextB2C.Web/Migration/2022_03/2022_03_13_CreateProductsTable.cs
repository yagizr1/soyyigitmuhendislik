using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2020_03_13_CreateProductTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2020_03_13_CreateProductTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "if not exists (select * from sysobjects where name='Products' and xtype='U')" +
                "BEGIN" +
                " " +
                "CREATE TABLE[dbo].[Products](" +
                   "[ID][int] IDENTITY(1, 1) NOT NULL," +
                   "[stokKodu] [varchar](50) NULL," +
                   "[stokAciklamasi] [varchar](max)NULL," +
                   "[olcuBirimi1] [varchar](50) NULL," +
                   "[olcuBirimi2] [varchar](50) NULL," +
                   "[carpan] [nvarchar](50) NULL," +
                   "[satisFiyati1] [decimal](18, 2) NOT NULL," +
                   "[satisFiyati2] [decimal](18, 2) NOT NULL," +
                   "[satisIskonto] [decimal](18, 2) NOT NULL," +
                   "[dovizKodu] [nvarchar](50) NULL," +
                   "[dovizSatisFiyati1] [decimal](18, 2) NOT NULL," +
                   "[barkod1] [nvarchar](50) NULL," +
                   "[gmno] [nvarchar](50) NULL," +
                   "[marka] [varchar](50) NULL," +
                   "[grup] [varchar](50) NULL," +
                   "[urunCinsi] [varchar](50) NULL," +
                   "[dovizSatisFiyati2] [decimal](18, 2) NOT NULL," +
                   "[grup2] [varchar](50) NULL," +
                   "[grup3] [varchar](50) NULL," +
                   "[grup4] [varchar](50) NULL," +
                   "[resim] [varchar](350) NULL," +
                   "[satisYap] [int] NULL," +
                   "[recdate] [datetime] NOT NULL," +
                   "[mrecdate] [datetime] NULL," +
                   "[B2C] [bit] NOT NULL," +
                   "[StokBakiye] [decimal](18, 2) NOT NULL," +
                   "[Vitrinurun] [int] NULL," +
                   "[B2Ceklendi] [int] NULL," +
                   "[B2Cguncellenecek] [int] NULL," +
                   "[AnaID] [int] NULL," +
                   "[AnaID2] [int] NULL," +
                   "[AnaID3] [int] NULL," +
                   "[AnaID4] [int] NULL," +
                   "[KategoriID] [int] NULL," +
                   "[KategoriID2] [int] NULL," +
                   "[KategoriID3] [int] NULL," +
                   "[KategoriID4] [int] NULL," +
                   "[KategoriAdi] [varchar](50) NULL," +
                   "[KategoriAdi2] [varchar](50) NULL," +
                   "[KategoriAdi3] [varchar](50) NULL," +
                   "[KategoriAdi4] [varchar](50) NULL," +
                   "[StokAciklamaB2C] [varchar](150) NULL," +
                   "[Aciklama] [varchar](max)NULL," +
                   "[uuid] [varchar](40) NULL," +
                   "[SatisKDV] [decimal](18, 0) NULL," +
                   "[B2CMaxMiktar] [int] NULL," +
                   "[stokKoduEn] [varchar](50) NULL," +
                   "[stokAciklamasiEn] [varchar](150) NULL," +
                   "[markaEn] [varchar](50) NULL," +
                   "[kategoriAdiEn] [varchar](150) NULL," +
                   "[kategoriAdi2En] [varchar](150) NULL," +
                   "[kategoriAdi3En] [varchar](150) NULL," +
                   "[stokAciklamaB2CEn] [varchar](150) NULL," +
                   "[b2cSatisFiyati] [decimal](10, 2) NULL," +
              "CONSTRAINT[PK_Products] PRIMARY KEY CLUSTERED" +
                "(" +
                  "[ID] ASC" +
                ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
             ") ON[PRIMARY] TEXTIMAGE_ON[PRIMARY]" +

               "ALTER TABLE[dbo].[Products] ADD CONSTRAINT[DF_Products_SatisKDV]  DEFAULT((18)) FOR[SatisKDV]" +
                " " +
                "END";
        }
    }
}
