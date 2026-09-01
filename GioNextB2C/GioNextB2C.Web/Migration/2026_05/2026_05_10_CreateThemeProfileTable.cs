using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_10_CreateThemeProfileTable : MigrationBase
    {
        public override string GetName() => "_2026_05_10_CreateThemeProfileTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `ThemeProfile` (
  `ThemeProfileId` INT NOT NULL AUTO_INCREMENT,
  `Code` VARCHAR(80) NOT NULL,
  `DisplayName` VARCHAR(200) NULL,
  `PrimaryColor` VARCHAR(20) NULL,
  `SecondaryColor` VARCHAR(20) NULL,
  `AccentColor` VARCHAR(20) NULL,
  `TextColor` VARCHAR(20) NULL,
  `BackgroundColor` VARCHAR(20) NULL,
  `FontFamily` VARCHAR(150) NULL,
  `ButtonStyle` VARCHAR(50) NULL,
  `HeaderStyle` VARCHAR(50) NULL,
  `FooterStyle` VARCHAR(50) NULL,
  `IsDark` TINYINT(1) NOT NULL DEFAULT 0,
  `ThumbnailPath` VARCHAR(500) NULL,
  `IsActive` TINYINT(1) NOT NULL DEFAULT 1,
  `SortOrder` INT NOT NULL DEFAULT 0,
  `CreatedAt` DATETIME NOT NULL DEFAULT NOW(),
  PRIMARY KEY (`ThemeProfileId`),
  UNIQUE KEY `UQ_ThemeProfile_Code` (`Code`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
