using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_14_AlterSettingsExtend : MigrationBase
    {
        public override string GetName() => "_2026_05_14_AlterSettingsExtend";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
ALTER TABLE `Settings`
  ADD COLUMN IF NOT EXISTS `ActiveThemeProfileId` INT NULL,
  ADD COLUMN IF NOT EXISTS `MobileThemeProfileId` INT NULL,
  ADD COLUMN IF NOT EXISTS `HeaderLogo2` VARCHAR(500) NULL,
  ADD COLUMN IF NOT EXISTS `FaviconPath` VARCHAR(500) NULL,
  ADD COLUMN IF NOT EXISTS `HeroVideoUrl` VARCHAR(500) NULL;";
        }
    }
}
