using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Öne Çıkan Ürünler bölümü ayarları — Shopify Frues paritesi.
    /// FeaturedLayout: "Grid" (4-col) | "Carousel" (owl).
    /// </summary>
    public class _2026_06_15_AlterSettingsAddFeaturedConfig : MigrationBase
    {
        public override string GetName() => "_2026_06_15_AlterSettingsAddFeaturedConfig";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
ALTER TABLE `Settings`
  ADD COLUMN IF NOT EXISTS `FeaturedLayout` VARCHAR(20) NULL DEFAULT 'Grid',
  ADD COLUMN IF NOT EXISTS `ShowFeaturedHeader` TINYINT(1) NULL DEFAULT 1,
  ADD COLUMN IF NOT EXISTS `FeaturedTitle` VARCHAR(120) NULL DEFAULT 'Best Seller',
  ADD COLUMN IF NOT EXISTS `FeaturedSubtitle` VARCHAR(200) NULL DEFAULT 'Bu haftanın en çok satan ürünleri!';";
    }
}
