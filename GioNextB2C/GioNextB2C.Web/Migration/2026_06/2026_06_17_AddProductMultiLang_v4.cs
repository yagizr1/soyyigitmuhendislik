using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// v4: Products multi-lang fields — her sütun ayrı try-catch.
    /// </summary>
    public class _2026_06_17_AddProductMultiLang_v4 : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddProductMultiLang_v4";

        public override string GetQuery(NatraDbContext natraDbContext) => "SELECT 1;";

        public override void DoAction(NatraDbContext db)
        {
            var langs = new[] { "Ar", "De", "Fr", "Ru", "Es", "It" };
            foreach (var l in langs)
            {
                try { db.Database.ExecuteSqlRaw($"ALTER TABLE `Products` ADD COLUMN `stokAciklamasi{l}` TEXT NULL;"); } catch { }
                try { db.Database.ExecuteSqlRaw($"ALTER TABLE `Products` ADD COLUMN `StokAciklamaB2C{l}` LONGTEXT NULL;"); } catch { }
            }
        }
    }
}
