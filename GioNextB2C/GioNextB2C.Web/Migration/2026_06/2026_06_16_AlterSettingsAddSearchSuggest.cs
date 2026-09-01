using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Frues canlı arama önerisi (search input → debounce → Frues kart dropdown).
    /// </summary>
    public class _2026_06_16_AlterSettingsAddSearchSuggest : MigrationBase
    {
        public override string GetName() => "_2026_06_16_AlterSettingsAddSearchSuggest";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
ALTER TABLE `Settings`
  ADD COLUMN IF NOT EXISTS `SearchLiveSuggest` TINYINT(1) NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `SearchSuggestLimit` INT NULL DEFAULT 8;";
    }
}
