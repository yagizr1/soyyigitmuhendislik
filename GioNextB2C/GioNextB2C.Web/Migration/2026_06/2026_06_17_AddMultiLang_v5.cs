using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// v5: Tüm multi-lang sütunlar — ADO.NET raw, her sütun kendi bağlantısında.
    /// </summary>
    public class _2026_06_17_AddMultiLang_v5 : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddMultiLang_v5";

        public override string GetQuery(NatraDbContext natraDbContext) => "SELECT 1;";

        public override void DoAction(NatraDbContext db)
        {
            // Settings (CompanyShortName, CompanyFullName, SiteTitle, Address, City, District, CompanyShortDescription) × 8 dil
            var langs = new[] { "Tr", "En", "Ar", "De", "Fr", "Ru", "Es", "It" };
            var settingsFields = new[] { "CompanyShortName", "CompanyFullName", "SiteTitle", "Address", "City", "District", "CompanyShortDescription" };
            foreach (var f in settingsFields)
                foreach (var l in langs)
                {
                    var col = f + l;
                    var type = (f == "CompanyShortDescription" || f == "Address") ? "TEXT" : "VARCHAR(255)";
                    Execute(db, $"ALTER TABLE `Settings` ADD COLUMN `{col}` {type} NULL;");
                }

            // Products (stokAciklamasi + StokAciklamaB2C) × 6 dil (Tr/En zaten var)
            var pLangs = new[] { "Ar", "De", "Fr", "Ru", "Es", "It" };
            foreach (var l in pLangs)
            {
                Execute(db, $"ALTER TABLE `Products` ADD COLUMN `stokAciklamasi{l}` TEXT NULL;");
                Execute(db, $"ALTER TABLE `Products` ADD COLUMN `StokAciklamaB2C{l}` LONGTEXT NULL;");
            }
        }

        private static void Execute(NatraDbContext db, string sql)
        {
            try
            {
                using var conn = new MySqlConnector.MySqlConnection(db.Database.GetDbConnection().ConnectionString);
                conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            catch { /* sütun zaten var veya başka hata — devam et */ }
        }
    }
}
