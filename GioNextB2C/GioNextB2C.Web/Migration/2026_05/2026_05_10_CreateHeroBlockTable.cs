using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_10_CreateHeroBlockTable : MigrationBase
    {
        public override string GetName() => "_2026_05_10_CreateHeroBlockTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `HeroBlock` (
  `HeroBlockId` INT NOT NULL AUTO_INCREMENT,
  `ThemeName` VARCHAR(80) NULL,
  `ImagePath` VARCHAR(500) NULL,
  `MobileImagePath` VARCHAR(500) NULL,
  `VideoUrl` VARCHAR(500) NULL,
  `CtaUrl` VARCHAR(500) NULL,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `HeadlineTr` VARCHAR(500) NULL,
  `HeadlineEn` VARCHAR(500) NULL,
  `HeadlineAr` VARCHAR(500) NULL,
  `HeadlineDe` VARCHAR(500) NULL,
  `HeadlineFr` VARCHAR(500) NULL,
  `HeadlineRu` VARCHAR(500) NULL,
  `HeadlineEs` VARCHAR(500) NULL,
  `HeadlineIt` VARCHAR(500) NULL,
  `SubHeadlineTr` VARCHAR(500) NULL,
  `SubHeadlineEn` VARCHAR(500) NULL,
  `SubHeadlineAr` VARCHAR(500) NULL,
  `SubHeadlineDe` VARCHAR(500) NULL,
  `SubHeadlineFr` VARCHAR(500) NULL,
  `SubHeadlineRu` VARCHAR(500) NULL,
  `SubHeadlineEs` VARCHAR(500) NULL,
  `SubHeadlineIt` VARCHAR(500) NULL,
  `CtaTextTr` VARCHAR(500) NULL,
  `CtaTextEn` VARCHAR(500) NULL,
  `CtaTextAr` VARCHAR(500) NULL,
  `CtaTextDe` VARCHAR(500) NULL,
  `CtaTextFr` VARCHAR(500) NULL,
  `CtaTextRu` VARCHAR(500) NULL,
  `CtaTextEs` VARCHAR(500) NULL,
  `CtaTextIt` VARCHAR(500) NULL,
  PRIMARY KEY (`HeroBlockId`),
  KEY `IX_HeroBlock_Theme_Active` (`ThemeName`,`IsActive`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
