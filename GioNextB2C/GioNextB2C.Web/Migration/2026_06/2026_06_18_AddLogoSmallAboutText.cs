using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Settings tablosuna LogoSmall (Brand Mark) + AboutText (Hakkımızda).
    /// Multi-comma ALTER (NotificationSystem patterniyle aynı, sınanmış çalışıyor).
    /// </summary>
    public class _2026_06_18_AddLogoSmallAboutText_v2 : MigrationBase
    {
        public override string GetName() => "_2026_06_18_AddLogoSmallAboutText_v2";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
ALTER TABLE `Settings`
  ADD COLUMN IF NOT EXISTS `LogoSmall` VARCHAR(500) NULL,
  ADD COLUMN IF NOT EXISTS `AboutText` TEXT NULL;
";
    }
}
