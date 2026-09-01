using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Settings tablosuna 8 dilli Firma Bilgileri alanları (retry — eski migration başarısız kayıtlı).
    /// </summary>
    public class _2026_06_17_AddCompanyMultiLang_v2 : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddCompanyMultiLang_v2";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            var sb = new System.Text.StringBuilder();
            var langs = new[] { "Tr", "En", "Ar", "De", "Fr", "Ru", "Es", "It" };
            var fields = new[] { "CompanyShortName", "CompanyFullName", "SiteTitle", "Address", "City", "District", "CompanyShortDescription" };
            foreach (var f in fields)
                foreach (var l in langs)
                {
                    var type = f == "CompanyShortDescription" || f == "Address" ? "TEXT" : "VARCHAR(255)";
                    sb.Append($"ALTER TABLE `Settings` ADD COLUMN IF NOT EXISTS `{f}{l}` {type} NULL;\n");
                }
            return sb.ToString();
        }
    }
}
