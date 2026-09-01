using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_12_CreateProductEmbeddingTable : MigrationBase
    {
        public override string GetName() => "_2026_05_12_CreateProductEmbeddingTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `ProductEmbedding` (
  `ProductEmbeddingId` INT NOT NULL AUTO_INCREMENT,
  `ProductId` INT NOT NULL,
  `EmbeddingVector` LONGTEXT NOT NULL,
  `Model` VARCHAR(80) NOT NULL,
  `Dimensions` INT NOT NULL,
  `SourceText` LONGTEXT NULL,
  `GeneratedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`ProductEmbeddingId`),
  UNIQUE KEY `UQ_ProductEmbedding` (`ProductId`,`Model`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
