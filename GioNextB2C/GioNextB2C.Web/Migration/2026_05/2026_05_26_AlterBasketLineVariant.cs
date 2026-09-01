using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// Faz C — BasketLine'a ProductVariantId + VariantSummary kolonları.
    /// Sipariş kalemleri için seçilen varyantı (beden/numara/renk) hatırlamak.
    /// </summary>
    public class _2026_05_26_AlterBasketLineVariant : MigrationBase
    {
        public override string GetName() => "_2026_05_26_AlterBasketLineVariant";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
ALTER TABLE `BasketLine`
  ADD COLUMN `ProductVariantId` INT NULL,
  ADD COLUMN `VariantSummary` VARCHAR(255) NULL;";
        }
    }
}
