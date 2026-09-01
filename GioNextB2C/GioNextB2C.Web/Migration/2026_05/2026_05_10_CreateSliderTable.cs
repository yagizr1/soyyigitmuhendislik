using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_10_CreateSliderTable : MigrationBase
    {
        public override string GetName() => "_2026_05_10_CreateSliderTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `Slider` (
  `SliderId` INT NOT NULL AUTO_INCREMENT,
  `ImagePath` VARCHAR(500) NULL,
  `MobileImagePath` VARCHAR(500) NULL,
  `LinkUrl` VARCHAR(500) NULL,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `ValidFrom` DATETIME NULL,
  `ValidUntil` DATETIME NULL,
  `ThemeName` VARCHAR(80) NULL,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `TitleTr` VARCHAR(500) NULL,
  `TitleEn` VARCHAR(500) NULL,
  `TitleAr` VARCHAR(500) NULL,
  `TitleDe` VARCHAR(500) NULL,
  `TitleFr` VARCHAR(500) NULL,
  `TitleRu` VARCHAR(500) NULL,
  `TitleEs` VARCHAR(500) NULL,
  `TitleIt` VARCHAR(500) NULL,
  `SubtitleTr` VARCHAR(500) NULL,
  `SubtitleEn` VARCHAR(500) NULL,
  `SubtitleAr` VARCHAR(500) NULL,
  `SubtitleDe` VARCHAR(500) NULL,
  `SubtitleFr` VARCHAR(500) NULL,
  `SubtitleRu` VARCHAR(500) NULL,
  `SubtitleEs` VARCHAR(500) NULL,
  `SubtitleIt` VARCHAR(500) NULL,
  `ButtonTextTr` VARCHAR(500) NULL,
  `ButtonTextEn` VARCHAR(500) NULL,
  `ButtonTextAr` VARCHAR(500) NULL,
  `ButtonTextDe` VARCHAR(500) NULL,
  `ButtonTextFr` VARCHAR(500) NULL,
  `ButtonTextRu` VARCHAR(500) NULL,
  `ButtonTextEs` VARCHAR(500) NULL,
  `ButtonTextIt` VARCHAR(500) NULL,
  PRIMARY KEY (`SliderId`),
  KEY `IX_Slider_Active_Sort` (`IsActive`,`SortOrder`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
