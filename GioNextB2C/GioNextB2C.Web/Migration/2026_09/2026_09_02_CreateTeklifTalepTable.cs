using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_09
{
    /// <summary>
    /// "Fiyat Alınız" / "Stok Tükendi" penceresinden gelen teklif taleplerinin tablosu.
    ///
    /// Migration bir kez çalışır: <c>Startup.RunMigrations</c> hata alsa bile MigrationHistory'ye
    /// IsExecuted=false yazıp bir daha denemez. Bu yüzden idempotent (IF NOT EXISTS) ve
    /// varsayılanları tam yazılmış durumda.
    ///
    /// <c>Durum</c> için veritabanı varsayılanı bilinçli: kardeş projede (GioWeb) karşılık gelen
    /// alan uygulama tarafında hiç doldurulmadığı için kayıtlar ya hiç oluşmuyor ya da yönetim
    /// listesinde görünmüyordu.
    /// </summary>
    public class _2026_09_02_CreateTeklifTalepTable : MigrationBase
    {
        public override string GetName() => "_2026_09_02_CreateTeklifTalepTable";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
CREATE TABLE IF NOT EXISTS `TeklifTalep` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ProductId` INT NULL,
  `StokKodu` VARCHAR(50) NULL,
  `UrunAd` VARCHAR(300) NULL,
  `UrunGorsel` VARCHAR(500) NULL,
  `Adet` INT NOT NULL DEFAULT 1,
  `AdSoyad` VARCHAR(150) NULL,
  `Telefon` VARCHAR(40) NULL,
  `Eposta` VARCHAR(200) NULL,
  `Firma` VARCHAR(200) NULL,
  `Mesaj` TEXT NULL,
  `UserId` INT NULL,
  `Durum` VARCHAR(30) NOT NULL DEFAULT 'beklemede',
  `Kanal` VARCHAR(20) NOT NULL DEFAULT 'fiyat',
  `Okundu` TINYINT(1) NOT NULL DEFAULT 0,
  `IpAdresi` VARCHAR(45) NULL,
  `Tarih` DATETIME NOT NULL DEFAULT NOW(),
  `YanitTarihi` DATETIME NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_TeklifTalep_Durum` (`Durum`,`Tarih`),
  KEY `IX_TeklifTalep_Urun` (`ProductId`),
  KEY `IX_TeklifTalep_Okundu` (`Okundu`,`Tarih`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
    }
}
