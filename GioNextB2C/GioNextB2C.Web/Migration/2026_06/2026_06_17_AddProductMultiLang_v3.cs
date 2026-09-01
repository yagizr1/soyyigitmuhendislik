using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Products tablosuna 6 yeni dil alanı (tek ALTER + virgül).
    /// </summary>
    public class _2026_06_17_AddProductMultiLang_v3 : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddProductMultiLang_v3";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            var langs = new[] { "Ar", "De", "Fr", "Ru", "Es", "It" };
            var parts = new System.Collections.Generic.List<string>();
            foreach (var l in langs) parts.Add($"ADD COLUMN IF NOT EXISTS `stokAciklamasi{l}` TEXT NULL");
            foreach (var l in langs) parts.Add($"ADD COLUMN IF NOT EXISTS `StokAciklamaB2C{l}` LONGTEXT NULL");
            return "ALTER TABLE `Products` " + string.Join(", ", parts) + ";";
        }
    }
}
