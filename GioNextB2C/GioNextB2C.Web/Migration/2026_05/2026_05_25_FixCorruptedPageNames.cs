using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// SQL Server → MySQL geçişinde Page.PageName kolonunda Türkçe karakterler
    /// U+FFFD (EF BF BD) replacement char olarak yazılmış. Byte düzeyinde
    /// kurtarılamadığı için sabit isim listesi ile UPDATE.
    /// </summary>
    public class _2026_05_25_FixCorruptedPageNames : MigrationBase
    {
        public override string GetName() => "_2026_05_25_FixCorruptedPageNames";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
UPDATE `Page` SET `PageName` = 'Hakkımızda'              WHERE `PageID` = 1 AND `PageName` LIKE '%�%';
UPDATE `Page` SET `PageName` = 'Gizlilik Politikası'     WHERE `PageID` = 2 AND `PageName` LIKE '%�%';
UPDATE `Page` SET `PageName` = 'Mesafeli Satış Sözleşmesi' WHERE `PageID` = 3 AND `PageName` LIKE '%�%';
UPDATE `Page` SET `PageName` = 'Teslimat ve İade'        WHERE `PageID` = 4 AND `PageName` LIKE '%�%';";
        }
    }
}
