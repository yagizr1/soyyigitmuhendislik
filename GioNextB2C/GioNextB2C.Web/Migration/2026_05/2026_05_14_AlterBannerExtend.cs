using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_14_AlterBannerExtend : MigrationBase
    {
        public override string GetName() => "_2026_05_14_AlterBannerExtend";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
ALTER TABLE `Banner`
  ADD COLUMN IF NOT EXISTS `MobileImagePath` VARCHAR(500) NULL,
  ADD COLUMN IF NOT EXISTS `ButtonText` VARCHAR(200) NULL,
  ADD COLUMN IF NOT EXISTS `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `StartDate` DATETIME NULL,
  ADD COLUMN IF NOT EXISTS `EndDate` DATETIME NULL,
  ADD COLUMN IF NOT EXISTS `ThemeName` VARCHAR(80) NULL,
  ADD COLUMN IF NOT EXISTS `Position` INT NULL;";
        }
    }
}
