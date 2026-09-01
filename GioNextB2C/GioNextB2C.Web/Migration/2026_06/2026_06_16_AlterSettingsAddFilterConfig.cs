using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Frues filter sidebar konfigürasyonu (toggle inline).
    /// FilterMode: Toggle | Always | Drawer. Renk filtresi sadece seçili kategorilerde görünür.
    /// </summary>
    public class _2026_06_16_AlterSettingsAddFilterConfig : MigrationBase
    {
        public override string GetName() => "_2026_06_16_AlterSettingsAddFilterConfig";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
ALTER TABLE `Settings`
  ADD COLUMN IF NOT EXISTS `FilterMode` VARCHAR(20) NULL DEFAULT 'Toggle',
  ADD COLUMN IF NOT EXISTS `FilterShowCategories` TINYINT(1) NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `FilterShowPrice` TINYINT(1) NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `FilterShowColor` TINYINT(1) NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `FilterColorCategoryIds` VARCHAR(500) NULL,
  ADD COLUMN IF NOT EXISTS `FilterShowTag` TINYINT(1) NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `FilterShowBrand` TINYINT(1) NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `FilterSortOptions` VARCHAR(200) NULL DEFAULT 'featured,price_asc,price_desc,newest';";
    }
}
