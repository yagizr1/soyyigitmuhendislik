using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Admin şifresi "admin" — SHA1 UPPERCASE format (HashHelper.GetSHA1Hash X2 ile uyumlu).
    /// </summary>
    public class _2026_06_17_ResetAdminPassword_Fix : MigrationBase
    {
        public override string GetName() => "_2026_06_17_ResetAdminPassword_Fix";

        // SHA1("admin") uppercase = D033E22AE348AEB5660FC2140AEC35850C4DA997
        public override string GetQuery(NatraDbContext natraDbContext) => @"
UPDATE `User`
SET `UserPassword` = 'D033E22AE348AEB5660FC2140AEC35850C4DA997',
    `UserPasswordV2` = NULL,
    `PasswordSalt` = NULL,
    `IsActive` = 1
WHERE LOWER(`UserName`) = 'admin' OR LOWER(`UserEmail`) = 'admin@admin.com' OR `UserRole` = 1;
";
    }
}
