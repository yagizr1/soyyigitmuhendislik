using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_13_CreateRolePermissionTables : MigrationBase
    {
        public override string GetName() => "_2026_05_13_CreateRolePermissionTables";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `Role` (
  `RoleId` INT NOT NULL AUTO_INCREMENT,
  `Name` VARCHAR(80) NOT NULL,
  `Description` VARCHAR(500) NULL,
  `IsSystem` TINYINT(1) NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`RoleId`),
  UNIQUE KEY `UQ_Role_Name` (`Name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
CREATE TABLE IF NOT EXISTS `Permission` (
  `PermissionId` INT NOT NULL AUTO_INCREMENT,
  `Code` VARCHAR(80) NOT NULL,
  `Description` VARCHAR(500) NULL,
  `Category` VARCHAR(80) NULL,
  PRIMARY KEY (`PermissionId`),
  UNIQUE KEY `UQ_Permission_Code` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
CREATE TABLE IF NOT EXISTS `RolePermission` (
  `RolePermissionId` INT NOT NULL AUTO_INCREMENT,
  `RoleId` INT NOT NULL,
  `PermissionId` INT NOT NULL,
  PRIMARY KEY (`RolePermissionId`),
  UNIQUE KEY `UQ_RolePermission` (`RoleId`,`PermissionId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
