using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Settings tablosuna 8 dilli Firma Bilgileri alanları (CompanyShortName, CompanyFullName, SiteTitle, Address, City, District, CompanyShortDescription).
    /// </summary>
    public class _2026_06_17_AddCompanyMultiLang : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddCompanyMultiLang";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("ALTER TABLE `Settings`");
            var langs = new[] { "Tr", "En", "Ar", "De", "Fr", "Ru", "Es", "It" };
            var fields = new[] { "CompanyShortName", "CompanyFullName", "SiteTitle", "Address", "City", "District", "CompanyShortDescription" };
            var parts = new System.Collections.Generic.List<string>();
            foreach (var f in fields)
                foreach (var l in langs)
                {
                    var type = f == "CompanyShortDescription" || f == "Address" ? "TEXT" : "VARCHAR(255)";
                    parts.Add($"\n  ADD COLUMN IF NOT EXISTS `{f}{l}` {type} NULL");
                }
            sb.Append(string.Join(",", parts));
            sb.Append(";");
            return sb.ToString();
        }
    }
}
