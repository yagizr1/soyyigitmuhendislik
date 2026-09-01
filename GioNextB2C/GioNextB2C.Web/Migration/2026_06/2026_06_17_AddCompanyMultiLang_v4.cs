using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// v4: Her field için ayrı try-catch ile ALTER TABLE.
    /// </summary>
    public class _2026_06_17_AddCompanyMultiLang_v4 : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddCompanyMultiLang_v4";

        public override string GetQuery(NatraDbContext natraDbContext) => "SELECT 1;"; // no-op

        public override void DoAction(NatraDbContext db)
        {
            var langs = new[] { "Tr", "En", "Ar", "De", "Fr", "Ru", "Es", "It" };
            var fields = new[] { "CompanyShortName", "CompanyFullName", "SiteTitle", "Address", "City", "District", "CompanyShortDescription" };
            foreach (var f in fields)
                foreach (var l in langs)
                {
                    var col = f + l;
                    var type = (f == "CompanyShortDescription" || f == "Address") ? "TEXT" : "VARCHAR(255)";
                    try { db.Database.ExecuteSqlRaw($"ALTER TABLE `Settings` ADD COLUMN `{col}` {type} NULL;"); }
                    catch { /* sütun zaten var */ }
                }
        }
    }
}
