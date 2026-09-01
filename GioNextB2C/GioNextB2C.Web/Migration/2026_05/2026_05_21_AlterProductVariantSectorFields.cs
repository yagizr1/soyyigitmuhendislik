using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// Faz C — ProductVariant'a sektör-spesifik alanlar (Apparel/Footwear/Furniture/Other).
    /// Products'a DefaultVariantKind.
    /// </summary>
    public class _2026_05_21_AlterProductVariantSectorFields : MigrationBase
    {
        public override string GetName() => "_2026_05_21_AlterProductVariantSectorFields";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
ALTER TABLE `ProductVariant`
  ADD COLUMN IF NOT EXISTS `VariantKind` VARCHAR(20) NOT NULL DEFAULT 'Furniture',
  ADD COLUMN IF NOT EXISTS `ApparelSize` VARCHAR(10) NULL,
  ADD COLUMN IF NOT EXISTS `ShoeSize` DECIMAL(4,1) NULL,
  ADD COLUMN IF NOT EXISTS `ShoeWidth` VARCHAR(20) NULL,
  ADD COLUMN IF NOT EXISTS `Gender` VARCHAR(20) NULL;

ALTER TABLE `Products`
  ADD COLUMN IF NOT EXISTS `DefaultVariantKind` VARCHAR(20) NOT NULL DEFAULT 'Furniture';

CREATE INDEX IF NOT EXISTS `idx_pv_kind` ON `ProductVariant` (`VariantKind`);
CREATE INDEX IF NOT EXISTS `idx_pv_apparelsize` ON `ProductVariant` (`ApparelSize`);
CREATE INDEX IF NOT EXISTS `idx_pv_shoesize` ON `ProductVariant` (`ShoeSize`);
";
    }
}
