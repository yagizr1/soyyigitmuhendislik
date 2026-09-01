using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Fatura adresine kurumsal/bireysel bilgi alanları:
    /// - BillingType: "Bireysel" | "Kurumsal"
    /// - VergiDairesi, VergiNo (Kurumsal için)
    /// - TC2 zaten var (Bireysel fatura için)
    /// </summary>
    public class _2026_06_15_AlterUserAddBillingFields : MigrationBase
    {
        public override string GetName() => "_2026_06_15_AlterUserAddBillingFields";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
ALTER TABLE `User`
  ADD COLUMN IF NOT EXISTS `BillingType` VARCHAR(20) NULL DEFAULT 'Bireysel',
  ADD COLUMN IF NOT EXISTS `VergiDairesi` VARCHAR(100) NULL,
  ADD COLUMN IF NOT EXISTS `VergiNo` VARCHAR(20) NULL,
  ADD COLUMN IF NOT EXISTS `FirmaAdi` VARCHAR(200) NULL;";
        }
    }
}
