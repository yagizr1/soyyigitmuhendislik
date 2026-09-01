using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Admin şifresini "admin" olarak resetler (V1 SHA1).
    /// Login akışı V1'i kabul edip ilk girişte V2'ye otomatik geçer.
    /// </summary>
    public class _2026_06_17_ResetAdminPassword : MigrationBase
    {
        public override string GetName() => "_2026_06_17_ResetAdminPassword";

        // SHA1("admin") = d033e22ae348aeb5660fc2140aec35850c4da997
        public override string GetQuery(NatraDbContext natraDbContext) => @"
UPDATE `User`
SET `UserPassword` = 'd033e22ae348aeb5660fc2140aec35850c4da997',
    `UserPasswordV2` = NULL,
    `PasswordSalt` = NULL
WHERE LOWER(`UserName`) = 'admin' OR LOWER(`UserEmail`) = 'admin@admin.com' OR `UserRole` = 1;
";
    }
}
