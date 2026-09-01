using System.Collections.Generic;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public class KpiSummary
    {
        public decimal TodayRevenue { get; set; }
        public decimal MonthRevenue { get; set; }
        public decimal YearRevenue { get; set; }
        public decimal AvgOrderValue { get; set; }
        public int OrderCount { get; set; }
        public int CustomerCount { get; set; }
        public int NewCustomers30d { get; set; }
        public int ActiveCustomers90d { get; set; }
        public int ChurnRiskCount { get; set; }
        public int LowStockCount { get; set; }
        public int PendingOrders { get; set; }
    }

    public class TimeseriesPoint
    {
        public string Period { get; set; }       // "2026-06"
        public decimal Revenue { get; set; }
        public int OrderCount { get; set; }
    }

    public class CategorySharePoint
    {
        public string Category { get; set; }
        public decimal Revenue { get; set; }
        public double Share { get; set; }
    }

    public class RfmSegmentRow
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public int Recency { get; set; }
        public int Frequency { get; set; }
        public decimal Monetary { get; set; }
        public byte R { get; set; }
        public byte F { get; set; }
        public byte M { get; set; }
        public string Segment { get; set; }
    }

    public class GeoCityPoint
    {
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string PlateCode { get; set; }     // 01-81
        public decimal Value { get; set; }
        public int CustomerCount { get; set; }
        public int OrderCount { get; set; }
    }

    public class CustomerLite
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Recency { get; set; }
        public int Frequency { get; set; }
        public decimal Monetary { get; set; }
        public string Segment { get; set; }
        public string Reason { get; set; }
    }

    public class ForecastResult
    {
        public double Slope { get; set; }
        public double Intercept { get; set; }
        public double R2 { get; set; }
        public string TrendLabel { get; set; }         // "Artış" | "Azalış" | "Sabit"
        public double MonthlyChangePct { get; set; }
        public decimal NextMonthForecast { get; set; }
        public decimal YearOverYearPct { get; set; }
        public double Cv { get; set; }                 // coefficient of variation
        public double Hhi { get; set; }                // kategori yoğunlaşma
        public double DsoDays { get; set; }            // tahsil süresi
    }

    public class TargetVsActualRow
    {
        public int TargetId { get; set; }
        public string Scope { get; set; }
        public string ScopeLabel { get; set; }
        public string TargetType { get; set; }
        public decimal TargetAmount { get; set; }
        public decimal ActualAmount { get; set; }
        public double AchievementPct { get; set; }     // (Actual/Target)*100
        public string Status { get; set; }             // green | yellow | red
    }
}
