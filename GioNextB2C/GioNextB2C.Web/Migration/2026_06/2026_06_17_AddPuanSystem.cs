using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Puan (sadakat) sistemi: 3 yeni tablo + User puan bakiyesi cache + Product/Category override + Settings konfig.
    /// Kazanım hiyerarşisi: Ürün > Kategori > Global. Harcama: sepet indirim + gift catalog.
    /// </summary>
    public class _2026_06_17_AddPuanSystem : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddPuanSystem";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
CREATE TABLE IF NOT EXISTS `PuanHareket` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `UserId` INT NOT NULL,
  `Tip` VARCHAR(20) NOT NULL,
  `Puan` DECIMAL(14,2) NOT NULL,
  `Aciklama` VARCHAR(255) NULL,
  `KaynakEvrak` VARCHAR(40) NULL,
  `AdminUser` VARCHAR(60) NULL,
  `CreatedDate` DATETIME DEFAULT CURRENT_TIMESTAMP,
  INDEX `idx_user` (`UserId`),
  INDEX `idx_user_date` (`UserId`, `CreatedDate`),
  UNIQUE KEY `uq_kazanim` (`UserId`, `Tip`, `KaynakEvrak`)
);

CREATE TABLE IF NOT EXISTS `PuanKatalog` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `Ad` VARCHAR(200) NOT NULL,
  `Aciklama` VARCHAR(500) NULL,
  `PuanFiyati` DECIMAL(14,2) NOT NULL,
  `ResimUrl` VARCHAR(500) NULL,
  `Stok` INT NULL,
  `Aktif` TINYINT DEFAULT 1,
  `Sira` INT DEFAULT 0,
  `CreatedDate` DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS `PuanKatalogTalep` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `UserId` INT NOT NULL,
  `KatalogId` INT NOT NULL,
  `UrunAd` VARCHAR(200) NOT NULL,
  `PuanFiyati` DECIMAL(14,2) NOT NULL,
  `Durum` VARCHAR(20) DEFAULT 'beklemede',
  `TalepNot` VARCHAR(500) NULL,
  `Tarih` DATETIME DEFAULT CURRENT_TIMESTAMP,
  `OnayTarihi` DATETIME NULL,
  `OnayUser` VARCHAR(60) NULL,
  INDEX `idx_durum` (`Durum`),
  INDEX `idx_user` (`UserId`)
);

ALTER TABLE `User`
  ADD COLUMN IF NOT EXISTS `PuanBakiyesi` DECIMAL(14,2) NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `LastPuanUpdate` DATETIME NULL;

ALTER TABLE `Products`
  ADD COLUMN IF NOT EXISTS `PuanOrani` DECIMAL(7,4) NULL;

ALTER TABLE `Categories`
  ADD COLUMN IF NOT EXISTS `PuanOrani` DECIMAL(7,4) NULL;

ALTER TABLE `Settings`
  ADD COLUMN IF NOT EXISTS `PuanAktif` TINYINT NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `PuanTlDegeri` DECIMAL(10,4) NOT NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `PuanGlobalOrani` DECIMAL(7,4) NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `PuanOdemeBonusOrani` DECIMAL(7,4) NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `PuanMinKullanim` INT NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `PuanMaxKullanimYuzde` INT NOT NULL DEFAULT 100;
";
    }
}
