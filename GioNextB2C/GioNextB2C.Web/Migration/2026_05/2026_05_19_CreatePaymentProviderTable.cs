using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_19_CreatePaymentProviderTable : MigrationBase
    {
        public override string GetName() => "_2026_05_19_CreatePaymentProviderTable";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
CREATE TABLE IF NOT EXISTS `PaymentProvider` (
  `PaymentProviderId` INT NOT NULL AUTO_INCREMENT,
  `Adi` VARCHAR(120) NOT NULL,
  `Provider` VARCHAR(40) NOT NULL,
  `Mode` VARCHAR(20) NOT NULL DEFAULT 'Stub',
  `IsActive` TINYINT(1) NOT NULL DEFAULT 0,
  `MerchantId` VARCHAR(120) NULL,
  `MerchantUser` VARCHAR(120) NULL,
  `MerchantPassword` VARCHAR(200) NULL,
  `PaytrMerchantKey` VARCHAR(200) NULL,
  `PaytrMerchantSalt` VARCHAR(200) NULL,
  `TestEndpoint` VARCHAR(300) NULL,
  `LiveEndpoint` VARCHAR(300) NULL,
  `ExtraConfigJson` LONGTEXT NULL,
  `CallbackUrl` VARCHAR(300) NULL,
  `MinAmount` DECIMAL(18,2) NOT NULL DEFAULT 0,
  `MaxAmount` DECIMAL(18,2) NOT NULL DEFAULT 0,
  `InstallmentMax` INT NOT NULL DEFAULT 1,
  `ThreeDRequired` TINYINT(1) NOT NULL DEFAULT 1,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `UpdatedAt` DATETIME NULL,
  `Notes` VARCHAR(500) NULL,
  PRIMARY KEY (`PaymentProviderId`),
  KEY `IX_PaymentProvider_Provider_Active` (`Provider`,`IsActive`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
    }
}
