using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_13_CreateAdminNotificationTable : MigrationBase
    {
        public override string GetName() => "_2026_05_13_CreateAdminNotificationTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `AdminNotification` (
  `AdminNotificationId` INT NOT NULL AUTO_INCREMENT,
  `TargetUserId` INT NULL,
  `Type` VARCHAR(40) NOT NULL,
  `Severity` VARCHAR(20) NULL,
  `Title` VARCHAR(300) NULL,
  `Body` LONGTEXT NULL,
  `Link` VARCHAR(500) NULL,
  `IsRead` TINYINT(1) NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `ReadAt` DATETIME NULL,
  PRIMARY KEY (`AdminNotificationId`),
  KEY `IX_AdminNotification_Read` (`IsRead`,`CreatedAt`),
  KEY `IX_AdminNotification_User` (`TargetUserId`,`IsRead`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
