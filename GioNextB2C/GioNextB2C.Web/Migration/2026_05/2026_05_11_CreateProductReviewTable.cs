using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_11_CreateProductReviewTable : MigrationBase
    {
        public override string GetName() => "_2026_05_11_CreateProductReviewTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `ProductReview` (
  `ReviewId` INT NOT NULL AUTO_INCREMENT,
  `ProductId` INT NOT NULL,
  `UserId` INT NOT NULL,
  `Rating` TINYINT UNSIGNED NOT NULL,
  `Title` VARCHAR(200) NULL,
  `Body` LONGTEXT NULL,
  `IsApproved` TINYINT(1) NOT NULL DEFAULT 0,
  `AdminReply` VARCHAR(2000) NULL,
  `CreatedDate` DATETIME NOT NULL DEFAULT NOW(),
  `ApprovedDate` DATETIME NULL,
  PRIMARY KEY (`ReviewId`),
  KEY `IX_ProductReview_Product` (`ProductId`,`IsApproved`),
  KEY `IX_ProductReview_User` (`UserId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
