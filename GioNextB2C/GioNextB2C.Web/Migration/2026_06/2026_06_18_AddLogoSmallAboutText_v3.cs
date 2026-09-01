using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace GioNextB2C.Web.Migration._2026_06
{
    public class _2026_06_18_AddLogoSmallAboutText_v3 : MigrationBase
    {
        public override string GetName() => "_2026_06_18_AddLogoSmallAboutText_v3";
        public override string GetQuery(NatraDbContext natraDbContext) => "SELECT 1;";

        public override void DoAction(NatraDbContext db)
        {
            var cs = db.Database.GetDbConnection().ConnectionString;
            AddCol(cs, "LogoSmall", "VARCHAR(500) NULL");
            AddCol(cs, "AboutText", "TEXT NULL");
        }

        private static void AddCol(string cs, string col, string type)
        {
            try
            {
                using var conn = new MySqlConnector.MySqlConnection(cs);
                conn.Open();
                // Önce var mı kontrol
                using var check = conn.CreateCommand();
                check.CommandText = $"SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='Settings' AND COLUMN_NAME='{col}';";
                var exists = System.Convert.ToInt32(check.ExecuteScalar()) > 0;
                if (exists) return;
                using var add = conn.CreateCommand();
                add.CommandText = $"ALTER TABLE `Settings` ADD COLUMN `{col}` {type};";
                add.ExecuteNonQuery();
            }
            catch { }
        }
    }
}
