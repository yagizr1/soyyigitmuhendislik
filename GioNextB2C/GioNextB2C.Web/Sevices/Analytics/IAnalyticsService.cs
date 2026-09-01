using System.Collections.Generic;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public interface IAnalyticsService
    {
        Task<KpiSummary> GetKpiSummaryAsync();
        Task<List<TimeseriesPoint>> GetSalesTimeseriesAsync(int months = 24);
        Task<List<CategorySharePoint>> GetCategoryShareAsync(int days = 90);
        Task<List<RfmSegmentRow>> GetRfmSegmentsAsync(int limit = 200);
        Task<List<GeoCityPoint>> GetGeoDistributionAsync(string metric = "revenue", int days = 90);
        Task<List<CustomerLite>> GetChurnRiskCustomersAsync(int limit = 20);
        Task<List<CustomerLite>> GetPurchaseLikelyCustomersAsync(int limit = 20);
    }
}
