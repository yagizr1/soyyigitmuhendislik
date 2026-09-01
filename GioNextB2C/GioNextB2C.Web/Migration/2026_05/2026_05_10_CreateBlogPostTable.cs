using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_10_CreateBlogPostTable : MigrationBase
    {
        public override string GetName() => "_2026_05_10_CreateBlogPostTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `BlogPost` (
  `BlogPostId` INT NOT NULL AUTO_INCREMENT,
  `Slug` VARCHAR(200) NOT NULL,
  `CoverImagePath` VARCHAR(500) NULL,
  `AuthorUserId` INT NULL,
  `CategoryId` INT NULL,
  `PublishedDate` DATETIME NULL,
  `IsPublished` TINYINT(1) NOT NULL DEFAULT 0,
  `ViewCount` INT NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `UpdatedAt` DATETIME NULL,
  `MetaTitle` VARCHAR(200) NULL,
  `MetaDescription` VARCHAR(500) NULL,
  `TitleTr` VARCHAR(500) NULL,
  `TitleEn` VARCHAR(500) NULL,
  `TitleAr` VARCHAR(500) NULL,
  `TitleDe` VARCHAR(500) NULL,
  `TitleFr` VARCHAR(500) NULL,
  `TitleRu` VARCHAR(500) NULL,
  `TitleEs` VARCHAR(500) NULL,
  `TitleIt` VARCHAR(500) NULL,
  `ExcerptTr` LONGTEXT NULL,
  `ExcerptEn` LONGTEXT NULL,
  `ExcerptAr` LONGTEXT NULL,
  `ExcerptDe` LONGTEXT NULL,
  `ExcerptFr` LONGTEXT NULL,
  `ExcerptRu` LONGTEXT NULL,
  `ExcerptEs` LONGTEXT NULL,
  `ExcerptIt` LONGTEXT NULL,
  `BodyTr` LONGTEXT NULL,
  `BodyEn` LONGTEXT NULL,
  `BodyAr` LONGTEXT NULL,
  `BodyDe` LONGTEXT NULL,
  `BodyFr` LONGTEXT NULL,
  `BodyRu` LONGTEXT NULL,
  `BodyEs` LONGTEXT NULL,
  `BodyIt` LONGTEXT NULL,
  PRIMARY KEY (`BlogPostId`),
  UNIQUE KEY `UQ_BlogPost_Slug` (`Slug`),
  KEY `IX_BlogPost_Published` (`IsPublished`,`PublishedDate`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
