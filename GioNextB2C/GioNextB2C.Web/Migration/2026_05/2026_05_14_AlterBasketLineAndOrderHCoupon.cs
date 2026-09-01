using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_14_AlterBasketLineAndOrderHCoupon : MigrationBase
    {
        public override string GetName() => "_2026_05_14_AlterBasketLineAndOrderHCoupon";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
ALTER TABLE `BasketLine`
  ADD COLUMN IF NOT EXISTS `CouponId` INT NULL,
  ADD COLUMN IF NOT EXISTS `DiscountAmount` DECIMAL(18,2) NOT NULL DEFAULT 0;
ALTER TABLE `OrderH`
  ADD COLUMN IF NOT EXISTS `CouponId` INT NULL,
  ADD COLUMN IF NOT EXISTS `DiscountAmount` DECIMAL(18,2) NOT NULL DEFAULT 0;";
        }
    }
}
