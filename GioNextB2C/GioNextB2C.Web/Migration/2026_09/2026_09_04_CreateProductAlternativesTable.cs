using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_09
{
    /// <summary>
    /// Ürün ailesi bağı ("Opsiyonlar ve Modeller") tablosu.
    ///
    /// Paylaşılan veritabanında tablo <b>zaten var</b> — GioWeb'in
    /// <c>20260409005530_AddProductAlternatives</c> migration'ı oluşturmuştu. Bu cümle orada
    /// <c>IF NOT EXISTS</c> sayesinde sessizce geçer. Amacı, GioWeb'siz saf bir B2C
    /// kurulumunda panelin ve ürün detayının tabloyu bulamayıp patlamamasıdır.
    ///
    /// Şema GioWeb'in migration'ıyla birebir tutulmalı: iki uygulama aynı satırları yazıyor.
    /// Yabancı anahtar kısıtı bilinçli olarak yok — bu projede FK'lar EF'e tanıtılmıyor ve
    /// paylaşılan tabloda <c>products</c>'a kısıt eklemek karşı tarafın silme akışını kilitler.
    /// </summary>
    public class _2026_09_04_CreateProductAlternativesTable : MigrationBase
    {
        public override string GetName() => "_2026_09_04_CreateProductAlternativesTable";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
CREATE TABLE IF NOT EXISTS `product_alternatives` (
  `Id` INT NOT NULL AUTO_INCREMENT,
  `ProductId` INT NOT NULL,
  `AlternativeProductId` INT NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `IX_product_alternatives_ProductId` (`ProductId`),
  KEY `IX_product_alternatives_AlternativeProductId` (`AlternativeProductId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
    }
}
