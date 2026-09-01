using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_17_CreateSupportMessageTable : MigrationBase
    {
        public override string GetName() => "_2026_05_17_CreateSupportMessageTable";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
CREATE TABLE IF NOT EXISTS `SupportMessage` (
  `SupportMessageId` INT NOT NULL AUTO_INCREMENT,
  `ThreadId` VARCHAR(80) NOT NULL,
  `CustomerUserId` INT NULL,
  `OperatorUserId` INT NULL,
  `Sender` VARCHAR(20) NOT NULL,
  `Body` LONGTEXT NOT NULL,
  `IsRead` TINYINT(1) NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `MetaJson` LONGTEXT NULL,
  PRIMARY KEY (`SupportMessageId`),
  KEY `IX_SupportMessage_Thread` (`ThreadId`,`CreatedAt`),
  KEY `IX_SupportMessage_Customer` (`CustomerUserId`,`CreatedAt`),
  KEY `IX_SupportMessage_Operator` (`OperatorUserId`,`IsRead`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
    }
}
