using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Helpers;

namespace GioNextB2C.Web.Migration._2022_03
{
    public class _2022_03_22_InsertDefaultUser : MigrationBase
    {
        private string password = string.Empty;

        public override string GetName()
        {
            return "_2022_03_22_InsertDefaultUser";
        }

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            SetPassword();

            return
                "INSERT INTO dbo.[User](UserName, UserPhone, UserEmail, UserAddress, UserAddressAciklama, UserPassword, AddedDate, UserRole)" +
                "VALUES('admin', '000 000 0000', 'admin@admin.com', ' ', ' ', '" + Helper.HashHelper.GetSHA1Hash(password) + "','" + DateTime.Now.ToString("dd-MM-yyyy") + "', 1);";

        }

        private void SetPassword()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[6];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            password = new string(stringChars);
        }

        public override void DoAction(NatraDbContext natraDbContext)
        {
            IConfigurationRoot configuration = new ConfigurationBuilder()
                         .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                         .AddJsonFile("appsettings.json")
                         .Build();
            IConfiguration mailInfos = configuration.GetSection("MailInfos");
            List<string> toList = mailInfos.GetSection("NewUserNotificationMailAddresses").Value.Split(',').ToList();

            MailHelper.SendMail("Yeni B2C Kurulumu", "B2C'ye ait login bilgileri: Kullanıdı Adı :admin@admin.com, Şifre: " + password, toList);
        }
    }
}
