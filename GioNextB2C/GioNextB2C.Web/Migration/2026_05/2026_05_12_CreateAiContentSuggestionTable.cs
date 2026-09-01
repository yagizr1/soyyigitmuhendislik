using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_12_CreateAiContentSuggestionTable : MigrationBase
    {
        public override string GetName() => "_2026_05_12_CreateAiContentSuggestionTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `AiContentSuggestion` (
  `AiContentSuggestionId` INT NOT NULL AUTO_INCREMENT,
  `EntityType` VARCHAR(50) NOT NULL,
  `EntityId` INT NOT NULL,
  `Field` VARCHAR(80) NULL,
  `SourceLanguage` VARCHAR(10) NULL,
  `TargetLanguage` VARCHAR(10) NULL,
  `Suggestion` LONGTEXT NOT NULL,
  `Prompt` LONGTEXT NULL,
  `Model` VARCHAR(80) NULL,
  `IsAccepted` TINYINT(1) NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `CreatedByUserId` INT NULL,
  PRIMARY KEY (`AiContentSuggestionId`),
  KEY `IX_AiContentSuggestion_Entity` (`EntityType`,`EntityId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
