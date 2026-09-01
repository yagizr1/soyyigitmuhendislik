using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_10_CreateLookbookTables : MigrationBase
    {
        public override string GetName() => "_2026_05_10_CreateLookbookTables";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `Lookbook` (
  `LookbookId` INT NOT NULL AUTO_INCREMENT,
  `CoverImagePath` VARCHAR(500) NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `NameTr` VARCHAR(500) NULL,
  `NameEn` VARCHAR(500) NULL,
  `NameAr` VARCHAR(500) NULL,
  `NameDe` VARCHAR(500) NULL,
  `NameFr` VARCHAR(500) NULL,
  `NameRu` VARCHAR(500) NULL,
  `NameEs` VARCHAR(500) NULL,
  `NameIt` VARCHAR(500) NULL,
  PRIMARY KEY (`LookbookId`),
  KEY `IX_Lookbook_Active_Sort` (`IsActive`,`SortOrder`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
CREATE TABLE IF NOT EXISTS `LookbookItem` (
  `LookbookItemId` INT NOT NULL AUTO_INCREMENT,
  `LookbookId` INT NOT NULL,
  `ProductId` INT NOT NULL,
  `PositionX` DECIMAL(7,4) NOT NULL DEFAULT 0,
  `PositionY` DECIMAL(7,4) NOT NULL DEFAULT 0,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `CaptionTr` VARCHAR(500) NULL,
  `CaptionEn` VARCHAR(500) NULL,
  `CaptionAr` VARCHAR(500) NULL,
  `CaptionDe` VARCHAR(500) NULL,
  `CaptionFr` VARCHAR(500) NULL,
  `CaptionRu` VARCHAR(500) NULL,
  `CaptionEs` VARCHAR(500) NULL,
  `CaptionIt` VARCHAR(500) NULL,
  PRIMARY KEY (`LookbookItemId`),
  KEY `IX_LookbookItem_Lookbook` (`LookbookId`),
  KEY `IX_LookbookItem_Product` (`ProductId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
