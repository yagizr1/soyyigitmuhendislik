using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_11_CreateCouponTable : MigrationBase
    {
        public override string GetName() => "_2026_05_11_CreateCouponTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `Coupon` (
  `CouponId` INT NOT NULL AUTO_INCREMENT,
  `Code` VARCHAR(60) NOT NULL,
  `Description` VARCHAR(500) NULL,
  `DiscountType` INT NOT NULL DEFAULT 0,
  `DiscountValue` DECIMAL(18,2) NOT NULL DEFAULT 0,
  `MinBasketTotal` DECIMAL(18,2) NOT NULL DEFAULT 0,
  `MaxDiscount` DECIMAL(18,2) NOT NULL DEFAULT 0,
  `ValidFrom` DATETIME NOT NULL,
  `ValidUntil` DATETIME NOT NULL,
  `UsageLimit` INT NOT NULL DEFAULT 0,
  `UsedCount` INT NOT NULL DEFAULT 0,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`CouponId`),
  UNIQUE KEY `UQ_Coupon_Code` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
