using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_08
{
    /// <summary>
    /// Sipariş kalemine varyant bilgisi — BasketLine.ProductVariantId/VariantSummary
    /// artık Order tablosuna da taşınıyor (kapıda/havale/iyzico üç akışta da).
    /// </summary>
    public class _2026_08_30_AlterOrderVariant : MigrationBase
    {
        public override string GetName() => "_2026_08_30_AlterOrderVariant";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
ALTER TABLE `Order`
  ADD COLUMN `ProductVariantId` INT NULL,
  ADD COLUMN `VariantSummary` VARCHAR(255) NULL;";
        }
    }
}
