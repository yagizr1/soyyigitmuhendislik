using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Products tablosuna 6 yeni dil (Ar/De/Fr/Ru/Es/It) için stokAciklamasi + StokAciklamaB2C alanları.
    /// </summary>
    public class _2026_06_17_AddProductMultiLang : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddProductMultiLang";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
ALTER TABLE `Products`
  ADD COLUMN IF NOT EXISTS `stokAciklamasiAr` TEXT NULL,
  ADD COLUMN IF NOT EXISTS `stokAciklamasiDe` TEXT NULL,
  ADD COLUMN IF NOT EXISTS `stokAciklamasiFr` TEXT NULL,
  ADD COLUMN IF NOT EXISTS `stokAciklamasiRu` TEXT NULL,
  ADD COLUMN IF NOT EXISTS `stokAciklamasiEs` TEXT NULL,
  ADD COLUMN IF NOT EXISTS `stokAciklamasiIt` TEXT NULL,
  ADD COLUMN IF NOT EXISTS `StokAciklamaB2CAr` LONGTEXT NULL,
  ADD COLUMN IF NOT EXISTS `StokAciklamaB2CDe` LONGTEXT NULL,
  ADD COLUMN IF NOT EXISTS `StokAciklamaB2CFr` LONGTEXT NULL,
  ADD COLUMN IF NOT EXISTS `StokAciklamaB2CRu` LONGTEXT NULL,
  ADD COLUMN IF NOT EXISTS `StokAciklamaB2CEs` LONGTEXT NULL,
  ADD COLUMN IF NOT EXISTS `StokAciklamaB2CIt` LONGTEXT NULL;
";
    }
}
