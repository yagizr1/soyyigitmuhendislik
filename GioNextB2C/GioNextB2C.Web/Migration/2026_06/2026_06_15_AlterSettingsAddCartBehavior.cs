using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Sepet davranışı seçeneği — "Drawer" (sağdan slide-in panel) | "Redirect" (eski - /cart'a yönlendir).
    /// Default: "Drawer".
    /// </summary>
    public class _2026_06_15_AlterSettingsAddCartBehavior : MigrationBase
    {
        public override string GetName() => "_2026_06_15_AlterSettingsAddCartBehavior";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
ALTER TABLE `Settings`
  ADD COLUMN IF NOT EXISTS `CartBehavior` VARCHAR(20) NULL DEFAULT 'Drawer';";
    }
}
