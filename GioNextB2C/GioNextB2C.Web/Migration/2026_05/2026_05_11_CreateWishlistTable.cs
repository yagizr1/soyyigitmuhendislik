using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_11_CreateWishlistTable : MigrationBase
    {
        public override string GetName() => "_2026_05_11_CreateWishlistTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `Wishlist` (
  `WishlistId` INT NOT NULL AUTO_INCREMENT,
  `UserId` INT NOT NULL,
  `ProductId` INT NOT NULL,
  `AddedDate` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`WishlistId`),
  UNIQUE KEY `UQ_Wishlist` (`UserId`,`ProductId`),
  KEY `IX_Wishlist_Product` (`ProductId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
