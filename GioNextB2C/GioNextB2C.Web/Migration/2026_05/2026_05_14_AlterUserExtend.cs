using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_14_AlterUserExtend : MigrationBase
    {
        public override string GetName() => "_2026_05_14_AlterUserExtend";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
ALTER TABLE `User`
  ADD COLUMN IF NOT EXISTS `UserPasswordV2` VARCHAR(200) NULL,
  ADD COLUMN IF NOT EXISTS `PasswordSalt` VARCHAR(100) NULL,
  ADD COLUMN IF NOT EXISTS `RoleId` INT NULL,
  ADD COLUMN IF NOT EXISTS `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `LastLoginAt` DATETIME NULL;";
        }
    }
}
