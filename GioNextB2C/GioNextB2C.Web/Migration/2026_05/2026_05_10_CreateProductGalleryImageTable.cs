using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_10_CreateProductGalleryImageTable : MigrationBase
    {
        public override string GetName() => "_2026_05_10_CreateProductGalleryImageTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `ProductGalleryImage` (
  `ProductGalleryImageId` INT NOT NULL AUTO_INCREMENT,
  `ProductId` INT NOT NULL,
  `ImagePath` VARCHAR(500) NOT NULL,
  `Alt` VARCHAR(300) NULL,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`ProductGalleryImageId`),
  KEY `IX_ProductGalleryImage_Product` (`ProductId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
