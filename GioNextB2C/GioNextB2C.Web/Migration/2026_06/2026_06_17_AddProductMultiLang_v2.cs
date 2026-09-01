using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Products tablosuna 6 yeni dil alanı (retry — bazı kolonlar eksik kalmış olabilir).
    /// </summary>
    public class _2026_06_17_AddProductMultiLang_v2 : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddProductMultiLang_v2";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            var sb = new System.Text.StringBuilder();
            var langs = new[] { "Ar", "De", "Fr", "Ru", "Es", "It" };
            foreach (var l in langs) sb.Append($"ALTER TABLE `Products` ADD COLUMN IF NOT EXISTS `stokAciklamasi{l}` TEXT NULL;\n");
            foreach (var l in langs) sb.Append($"ALTER TABLE `Products` ADD COLUMN IF NOT EXISTS `StokAciklamaB2C{l}` LONGTEXT NULL;\n");
            return sb.ToString();
        }
    }
}
