using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_10_CreateBlogTagTables : MigrationBase
    {
        public override string GetName() => "_2026_05_10_CreateBlogTagTables";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `BlogTag` (
  `BlogTagId` INT NOT NULL AUTO_INCREMENT,
  `Slug` VARCHAR(120) NOT NULL,
  `NameTr` VARCHAR(500) NULL,
  `NameEn` VARCHAR(500) NULL,
  `NameAr` VARCHAR(500) NULL,
  `NameDe` VARCHAR(500) NULL,
  `NameFr` VARCHAR(500) NULL,
  `NameRu` VARCHAR(500) NULL,
  `NameEs` VARCHAR(500) NULL,
  `NameIt` VARCHAR(500) NULL,
  PRIMARY KEY (`BlogTagId`),
  UNIQUE KEY `UQ_BlogTag_Slug` (`Slug`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
CREATE TABLE IF NOT EXISTS `BlogPostTag` (
  `BlogPostTagId` INT NOT NULL AUTO_INCREMENT,
  `BlogPostId` INT NOT NULL,
  `BlogTagId` INT NOT NULL,
  PRIMARY KEY (`BlogPostTagId`),
  UNIQUE KEY `UQ_BlogPostTag` (`BlogPostId`,`BlogTagId`),
  KEY `IX_BlogPostTag_Tag` (`BlogTagId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
