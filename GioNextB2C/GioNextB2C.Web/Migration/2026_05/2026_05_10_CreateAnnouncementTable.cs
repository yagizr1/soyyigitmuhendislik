using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_10_CreateAnnouncementTable : MigrationBase
    {
        public override string GetName() => "_2026_05_10_CreateAnnouncementTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `Announcement` (
  `AnnouncementId` INT NOT NULL AUTO_INCREMENT,
  `AnnouncementType` INT NOT NULL DEFAULT 0,
  `DisplayLocation` INT NOT NULL DEFAULT 0,
  `LinkUrl` VARCHAR(500) NULL,
  `StartDate` DATETIME NULL,
  `EndDate` DATETIME NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `TitleTr` VARCHAR(500) NULL,
  `TitleEn` VARCHAR(500) NULL,
  `TitleAr` VARCHAR(500) NULL,
  `TitleDe` VARCHAR(500) NULL,
  `TitleFr` VARCHAR(500) NULL,
  `TitleRu` VARCHAR(500) NULL,
  `TitleEs` VARCHAR(500) NULL,
  `TitleIt` VARCHAR(500) NULL,
  `BodyTr` LONGTEXT NULL,
  `BodyEn` LONGTEXT NULL,
  `BodyAr` LONGTEXT NULL,
  `BodyDe` LONGTEXT NULL,
  `BodyFr` LONGTEXT NULL,
  `BodyRu` LONGTEXT NULL,
  `BodyEs` LONGTEXT NULL,
  `BodyIt` LONGTEXT NULL,
  PRIMARY KEY (`AnnouncementId`),
  KEY `IX_Announcement_Active_Dates` (`IsActive`,`StartDate`,`EndDate`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
