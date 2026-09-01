using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_11_CreateStockMovementTable : MigrationBase
    {
        public override string GetName() => "_2026_05_11_CreateStockMovementTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `StockMovement` (
  `MovementId` INT NOT NULL AUTO_INCREMENT,
  `ProductId` INT NOT NULL,
  `Quantity` DECIMAL(18,3) NOT NULL,
  `MovementType` INT NOT NULL,
  `OrderId` INT NULL,
  `Note` VARCHAR(500) NULL,
  `CreatedDate` DATETIME NOT NULL DEFAULT NOW(),
  `CreatedByUserId` INT NULL,
  PRIMARY KEY (`MovementId`),
  KEY `IX_StockMovement_Product` (`ProductId`,`CreatedDate`),
  KEY `IX_StockMovement_Order` (`OrderId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
