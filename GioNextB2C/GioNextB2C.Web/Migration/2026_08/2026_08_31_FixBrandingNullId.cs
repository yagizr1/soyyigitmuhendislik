using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_08
{
    /// <summary>
    /// Branding.ID kolonu NULL kalabiliyordu; entity onu `int` (non-nullable)
    /// olarak okuduğu için /markalar sayfası "Can't convert NULL to Int32" ile
    /// 500 veriyordu. Tablonun gerçek PK'sı TestID olduğundan boş ID'ler
    /// oradan doldurulur.
    /// </summary>
    public class _2026_08_31_FixBrandingNullId : MigrationBase
    {
        public override string GetName() => "_2026_08_31_FixBrandingNullId";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
UPDATE `Branding` SET `ID` = `TestID` WHERE `ID` IS NULL;";
    }
}
