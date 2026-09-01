using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// GioWeb-style ColorSwatchGroup: MaterialType (Metal/Ahsap/Doseme), SubType, ImageUrl.
    /// </summary>
    public class _2026_05_20_AlterColorSwatchGroupExtend : MigrationBase
    {
        public override string GetName() => "_2026_05_20_AlterColorSwatchGroupExtend";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
ALTER TABLE `ColorSwatchGroup`
  ADD COLUMN IF NOT EXISTS `MaterialType` VARCHAR(50) NULL,
  ADD COLUMN IF NOT EXISTS `SubType` VARCHAR(100) NULL,
  ADD COLUMN IF NOT EXISTS `ImageUrl` VARCHAR(500) NULL;
";
    }
}
