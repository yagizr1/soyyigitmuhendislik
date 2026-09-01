using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_14_AlterPageExtend : MigrationBase
    {
        public override string GetName() => "_2026_05_14_AlterPageExtend";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
ALTER TABLE `Page`
  ADD COLUMN IF NOT EXISTS `Slug` VARCHAR(200) NULL,
  ADD COLUMN IF NOT EXISTS `MetaTitle` VARCHAR(200) NULL,
  ADD COLUMN IF NOT EXISTS `MetaDescription` VARCHAR(500) NULL,
  ADD COLUMN IF NOT EXISTS `CoverImagePath` VARCHAR(500) NULL,
  ADD COLUMN IF NOT EXISTS `IsPublished` TINYINT(1) NOT NULL DEFAULT 0,
  ADD COLUMN IF NOT EXISTS `PublishedDate` DATETIME NULL;";
        }
    }
}
