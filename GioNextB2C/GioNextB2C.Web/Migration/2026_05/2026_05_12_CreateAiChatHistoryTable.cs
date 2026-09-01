using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_12_CreateAiChatHistoryTable : MigrationBase
    {
        public override string GetName() => "_2026_05_12_CreateAiChatHistoryTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `AiChatHistory` (
  `AiChatHistoryId` INT NOT NULL AUTO_INCREMENT,
  `UserId` INT NULL,
  `SessionId` VARCHAR(80) NULL,
  `Role` VARCHAR(20) NOT NULL,
  `Content` LONGTEXT NOT NULL,
  `Tokens` INT NULL,
  `Model` VARCHAR(80) NULL,
  `Provider` VARCHAR(40) NULL,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`AiChatHistoryId`),
  KEY `IX_AiChatHistory_Session` (`SessionId`,`CreatedAt`),
  KEY `IX_AiChatHistory_User` (`UserId`,`CreatedAt`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
