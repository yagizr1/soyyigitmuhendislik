using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_19_CreateUserTable : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_19_CreateUserTable";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                "if not exists (select * from sysobjects where name='User' and xtype='U')" +
                "BEGIN" +
                " " +
                "CREATE TABLE[dbo].[User](" +
                   "[ID][int] IDENTITY(1, 1) NOT NULL," +
                   "[UserName] [varchar](50) NULL," +
                   "[UserPhone] [varchar](50) NULL," +
                   "[UserEmail] [varchar](50) NULL," +
                   "[TC] [varchar](50) NULL," +
                   "[UserIlId] [int] NULL," +
                   "[UserIlceId] [int] NULL," +
                   "[UserAddress] [varchar](250) NULL," +
                   "[UserAddressAciklama] [varchar](250) NULL," +
                   "[UserPassword] [varchar](80) NULL," +
                   "[AddedDate] [varchar](50) NULL," +
                   "[UpdateDate] [varchar](50) NULL," +
                   "[UserType] [nvarchar](50) NULL," +
                   "[UserPostCode] [int] NULL," +
                   "[UserName2] [varchar](50) NULL," +
                   "[UserPhone2] [varchar](50) NULL," +
                   "[UserEmail2] [varchar](50) NULL," +
                   "[TC2] [varchar](50) NULL," +
                   "[UserIlId2] [int] NULL," +
                   "[UserIlceId2] [int] NULL," +
                   "[UserAddress2] [varchar](250) NULL," +
                   "[UserAddressAciklama2] [varchar](250) NULL," +
                   "[UserPostCode2] [int] NULL," +
                   "[TeslimatSaati] [varchar](50) NULL," +
                   "[TeslimatTarihi] [varchar](50) NULL," +
                   "[UserRole] [int] NULL," +
                "CONSTRAINT[PK_User] PRIMARY KEY CLUSTERED" +
                "(" +
                "[ID] ASC" +
                ")WITH(PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON[PRIMARY]" +
                ") ON[PRIMARY]" +
                " " +
                "ALTER TABLE [dbo].[User] ADD  CONSTRAINT [DF_User_UserRole]  DEFAULT ((0)) FOR [UserRole]" +
                " " +
                "END";
        }
    }
}
