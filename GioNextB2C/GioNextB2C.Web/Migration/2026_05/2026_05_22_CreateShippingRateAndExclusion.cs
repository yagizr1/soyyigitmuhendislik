using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// Faz D — Konum bazlı kargo tarife + ürün yasak tabloları.
    /// </summary>
    public class _2026_05_22_CreateShippingRateAndExclusion : MigrationBase
    {
        public override string GetName() => "_2026_05_22_CreateShippingRateAndExclusion";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
CREATE TABLE IF NOT EXISTS `ShippingRate` (
  `ShippingRateId` INT NOT NULL AUTO_INCREMENT,
  `KargoId` INT NOT NULL,
  `CityId` INT NULL,
  `DistrictId` INT NULL,
  `Price` DECIMAL(18,2) NOT NULL DEFAULT 0,
  `FreeAbove` DECIMAL(18,2) NULL,
  `DeliveryDays` INT NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`ShippingRateId`),
  INDEX `idx_sr_kargo` (`KargoId`),
  INDEX `idx_sr_city` (`CityId`),
  INDEX `idx_sr_district` (`DistrictId`),
  INDEX `idx_sr_lookup` (`KargoId`, `CityId`, `DistrictId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `ShippingExclusion` (
  `ShippingExclusionId` INT NOT NULL AUTO_INCREMENT,
  `ProductId` INT NOT NULL,
  `CityId` INT NOT NULL,
  `DistrictId` INT NULL,
  `Reason` VARCHAR(300) NULL,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`ShippingExclusionId`),
  INDEX `idx_se_product` (`ProductId`),
  INDEX `idx_se_city` (`CityId`),
  INDEX `idx_se_lookup` (`ProductId`, `CityId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
";
    }
}
