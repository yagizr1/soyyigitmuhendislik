using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_22_InsertDefaultSetting : MigrationBase
    {
        public override string GetName()
        {
            return "_2022_03_22_InsertDefaultSetting";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return
                  "if exists(select count(*) from dbo.Settings having COUNT(*) = 0)" +
                   "BEGIN " +
                   "INSERT INTO dbo.Settings(SettingID, CompanyName, Description, Title, Phone, Mobile, Address, Email, Logo," +
                   "Map, WorkTime, UcretsizKargo, SayfadaGoster, AnsayfaKatLimit, MenuLimit, TeslimatSaat, Theme, MenuDesign)" +
                   "VALUES(1, 'Şirket Adı Giriniz', 'Açıklama Giriniz', 'Başlık Giriniz', '000 000 0000', '000 000 00 00', 'Adres Giriniz', 'E mail Giriniz'," +
                   "'/Content/images/logo/default.jpeg','', '09:00 - 20:00', 0, 16, 4, 15, 0, 'marketv2', 'menuv1')" +
                   "END";
        }
    }
}
