using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    public class _2026_05_12_CreateRecommendationLogTable : MigrationBase
    {
        public override string GetName() => "_2026_05_12_CreateRecommendationLogTable";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            return @"
CREATE TABLE IF NOT EXISTS `RecommendationLog` (
  `RecommendationLogId` INT NOT NULL AUTO_INCREMENT,
  `UserId` INT NULL,
  `SessionId` VARCHAR(80) NULL,
  `ProductId` INT NOT NULL,
  `Score` DECIMAL(10,6) NOT NULL DEFAULT 0,
  `Reason` VARCHAR(40) NULL,
  `Source` VARCHAR(40) NULL,
  `ShownAt` DATETIME NOT NULL DEFAULT NOW(),
  `Clicked` TINYINT(1) NOT NULL DEFAULT 0,
  `ClickedAt` DATETIME NULL,
  PRIMARY KEY (`RecommendationLogId`),
  KEY `IX_RecommendationLog_User` (`UserId`,`ShownAt`),
  KEY `IX_RecommendationLog_Product` (`ProductId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
        }
    }
}
