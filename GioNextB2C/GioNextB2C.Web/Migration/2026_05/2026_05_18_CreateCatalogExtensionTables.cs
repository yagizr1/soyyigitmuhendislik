using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_18_CreateCatalogExtensionTables : MigrationBase
    {
        public override string GetName() => "_2026_05_18_CreateCatalogExtensionTables";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
CREATE TABLE IF NOT EXISTS `ProductVariant` (
  `ProductVariantId` INT NOT NULL AUTO_INCREMENT,
  `ProductId` INT NOT NULL,
  `SizeLabel` VARCHAR(120) NULL,
  `Width` DECIMAL(10,2) NULL,
  `Height` DECIMAL(10,2) NULL,
  `Depth` DECIMAL(10,2) NULL,
  `DimensionUnit` VARCHAR(10) NULL,
  `ColorSwatchId` INT NULL,
  `ColorLabel` VARCHAR(80) NULL,
  `Material` VARCHAR(120) NULL,
  `Pattern` VARCHAR(120) NULL,
  `PriceDelta` DECIMAL(18,2) NULL,
  `AbsolutePrice` DECIMAL(18,2) NULL,
  `StockQuantity` DECIMAL(18,2) NOT NULL DEFAULT 0,
  `Sku` VARCHAR(80) NULL,
  `Barcode` VARCHAR(80) NULL,
  `ImagePath` VARCHAR(500) NULL,
  `VectorImagePath` VARCHAR(500) NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`ProductVariantId`),
  KEY `IX_ProductVariant_Product` (`ProductId`,`SortOrder`),
  KEY `IX_ProductVariant_Color` (`ColorSwatchId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `Collection` (
  `CollectionId` INT NOT NULL AUTO_INCREMENT,
  `Code` VARCHAR(80) NULL,
  `Slug` VARCHAR(200) NULL,
  `CoverImagePath` VARCHAR(500) NULL,
  `StartDate` DATETIME NULL,
  `EndDate` DATETIME NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  `NameTr` VARCHAR(300) NULL, `NameEn` VARCHAR(300) NULL, `NameAr` VARCHAR(300) NULL, `NameDe` VARCHAR(300) NULL,
  `NameFr` VARCHAR(300) NULL, `NameRu` VARCHAR(300) NULL, `NameEs` VARCHAR(300) NULL, `NameIt` VARCHAR(300) NULL,
  `DescriptionTr` LONGTEXT NULL, `DescriptionEn` LONGTEXT NULL, `DescriptionAr` LONGTEXT NULL, `DescriptionDe` LONGTEXT NULL,
  `DescriptionFr` LONGTEXT NULL, `DescriptionRu` LONGTEXT NULL, `DescriptionEs` LONGTEXT NULL, `DescriptionIt` LONGTEXT NULL,
  `MetaTitle` VARCHAR(200) NULL,
  `MetaDescription` VARCHAR(500) NULL,
  PRIMARY KEY (`CollectionId`),
  UNIQUE KEY `UQ_Collection_Slug` (`Slug`),
  KEY `IX_Collection_Active_Sort` (`IsActive`,`SortOrder`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `ProductCollection` (
  `ProductCollectionId` INT NOT NULL AUTO_INCREMENT,
  `ProductId` INT NOT NULL,
  `CollectionId` INT NOT NULL,
  `SortOrder` INT NOT NULL DEFAULT 0,
  PRIMARY KEY (`ProductCollectionId`),
  UNIQUE KEY `UQ_ProductCollection` (`ProductId`,`CollectionId`),
  KEY `IX_ProductCollection_Coll` (`CollectionId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `ColorSwatchGroup` (
  `ColorSwatchGroupId` INT NOT NULL AUTO_INCREMENT,
  `Code` VARCHAR(60) NOT NULL,
  `NameTr` VARCHAR(200) NULL, `NameEn` VARCHAR(200) NULL, `NameAr` VARCHAR(200) NULL, `NameDe` VARCHAR(200) NULL,
  `NameFr` VARCHAR(200) NULL, `NameRu` VARCHAR(200) NULL, `NameEs` VARCHAR(200) NULL, `NameIt` VARCHAR(200) NULL,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`ColorSwatchGroupId`),
  UNIQUE KEY `UQ_ColorSwatchGroup_Code` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS `ColorSwatch` (
  `ColorSwatchId` INT NOT NULL AUTO_INCREMENT,
  `ColorSwatchGroupId` INT NULL,
  `Code` VARCHAR(60) NOT NULL,
  `HexValue` VARCHAR(10) NULL,
  `ImagePath` VARCHAR(500) NULL,
  `Description` VARCHAR(500) NULL,
  `NameTr` VARCHAR(200) NULL, `NameEn` VARCHAR(200) NULL, `NameAr` VARCHAR(200) NULL, `NameDe` VARCHAR(200) NULL,
  `NameFr` VARCHAR(200) NULL, `NameRu` VARCHAR(200) NULL, `NameEs` VARCHAR(200) NULL, `NameIt` VARCHAR(200) NULL,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`ColorSwatchId`),
  UNIQUE KEY `UQ_ColorSwatch_Code` (`Code`),
  KEY `IX_ColorSwatch_Group` (`ColorSwatchGroupId`,`SortOrder`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
    }
}
