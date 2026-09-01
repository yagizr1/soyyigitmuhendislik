using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_13_CreateAuditLogTable : MigrationBase
    {
        public override string GetName() => "_2026_05_13_CreateAuditLogTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `AuditLog` (
  `AuditLogId` INT NOT NULL AUTO_INCREMENT,
  `UserId` INT NULL,
  `UserName` VARCHAR(80) NULL,
  `EntityType` VARCHAR(80) NULL,
  `EntityId` VARCHAR(80) NULL,
  `Action` VARCHAR(20) NULL,
  `Changes` LONGTEXT NULL,
  `IpAddress` VARCHAR(60) NULL,
  `UserAgent` VARCHAR(512) NULL,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`AuditLogId`),
  KEY `IX_AuditLog_Entity` (`EntityType`,`EntityId`),
  KEY `IX_AuditLog_User` (`UserId`,`CreatedAt`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
