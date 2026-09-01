using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_06
{
    /// <summary>
    /// Analiz/raporlama altyapısı: SalesTarget (hedef tanımları) + CustomerSegment (RFM cache).
    /// </summary>
    public class _2026_06_17_AddAnalyticsSystem : MigrationBase
    {
        public override string GetName() => "_2026_06_17_AddAnalyticsSystem";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
CREATE TABLE IF NOT EXISTS `SalesTarget` (
  `Id` INT AUTO_INCREMENT PRIMARY KEY,
  `Year` INT NOT NULL,
  `Month` INT NOT NULL,
  `Scope` VARCHAR(20) NOT NULL,
  `ScopeRef` VARCHAR(80) NULL,
  `TargetType` VARCHAR(20) NOT NULL,
  `TargetAmount` DECIMAL(18,2) NOT NULL,
  `Notes` VARCHAR(500) NULL,
  `CreatedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
  UNIQUE KEY uq_target (`Year`, `Month`, `Scope`, `ScopeRef`, `TargetType`)
);

CREATE TABLE IF NOT EXISTS `CustomerSegment` (
  `UserId` INT PRIMARY KEY,
  `RecencyDays` INT NOT NULL,
  `FrequencyCount` INT NOT NULL,
  `MonetaryAmount` DECIMAL(18,2) NOT NULL,
  `RScore` TINYINT NOT NULL,
  `FScore` TINYINT NOT NULL,
  `MScore` TINYINT NOT NULL,
  `Segment` VARCHAR(40) NOT NULL,
  `ComputedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
  INDEX idx_segment (`Segment`)
);
";
    }
}
