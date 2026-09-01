using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_15_SeedRolesAndAdminRole : MigrationBase
    {
        public override string GetName() => "_2026_05_15_SeedRolesAndAdminRole";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
INSERT INTO `Role` (`Name`, `Description`, `IsSystem`)
SELECT 'Admin', 'Tüm yetkilere sahip', 1 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `Role` WHERE `Name`='Admin');
INSERT INTO `Role` (`Name`, `Description`, `IsSystem`)
SELECT 'Manager', 'İçerik ve sipariş yönetimi', 1 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `Role` WHERE `Name`='Manager');
INSERT INTO `Role` (`Name`, `Description`, `IsSystem`)
SELECT 'Editor', 'Yalnızca içerik düzenleme', 1 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `Role` WHERE `Name`='Editor');
INSERT INTO `Role` (`Name`, `Description`, `IsSystem`)
SELECT 'Customer', 'Müşteri', 1 FROM dual WHERE NOT EXISTS (SELECT 1 FROM `Role` WHERE `Name`='Customer');
UPDATE `User` SET `RoleId` = (SELECT `RoleId` FROM `Role` WHERE `Name`='Admin' LIMIT 1) WHERE `UserRole`=1 AND `RoleId` IS NULL;
UPDATE `User` SET `RoleId` = (SELECT `RoleId` FROM `Role` WHERE `Name`='Customer' LIMIT 1) WHERE (`UserRole` IS NULL OR `UserRole`<>1) AND `RoleId` IS NULL;";
        }
    }
}
