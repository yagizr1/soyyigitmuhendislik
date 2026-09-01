using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Authorize;
using GioNextB2C.Web.Sevices.Analytics;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// /analiz/api/* — Analytics modu için JSON endpoint'ler.
    /// </summary>
    [AdminAuthorize]
    public class AnalyticsController : Controller
    {
        private readonly IAnalyticsService _analytics;
        private readonly IForecastService _forecast;
        private readonly ITargetService _targets;
        private readonly ICustomerSegmentJobService _segmentJob;
        private readonly IAiInsightService _insights;
        private readonly IAnalyticsPdfService _pdf;

        public AnalyticsController(
            IAnalyticsService analytics,
            IForecastService forecast,
            ITargetService targets,
            ICustomerSegmentJobService segmentJob,
            IAiInsightService insights,
            IAnalyticsPdfService pdf)
        {
            _analytics = analytics;
            _forecast = forecast;
            _targets = targets;
            _segmentJob = segmentJob;
            _insights = insights;
            _pdf = pdf;
        }

        [HttpGet, Route("analiz/api/export-pdf")]
        public async Task<IActionResult> ExportPdf(int? year = null, int? month = null, bool ai = true)
        {
            var bytes = await _pdf.GenerateFullReportAsync(year, month, ai);
            var fname = $"gionext-analiz-{(year ?? System.DateTime.Today.Year)}-{(month ?? System.DateTime.Today.Month):D2}.pdf";
            // inline → tarayıcıda popup'ta açılır, ek pencere için JS window.open kullanır
            Response.Headers["Content-Disposition"] = $"inline; filename=\"{fname}\"";
            return File(bytes, "application/pdf");
        }

        [HttpGet, Route("analiz/api/kpi")]
        public async Task<IActionResult> Kpi() => Json(await _analytics.GetKpiSummaryAsync());

        [HttpGet, Route("analiz/api/timeseries")]
        public async Task<IActionResult> Timeseries(int months = 24)
            => Json(await _analytics.GetSalesTimeseriesAsync(months));

        [HttpGet, Route("analiz/api/category-share")]
        public async Task<IActionResult> CategoryShare(int days = 90)
            => Json(await _analytics.GetCategoryShareAsync(days));

        [HttpGet, Route("analiz/api/rfm")]
        public async Task<IActionResult> Rfm(int limit = 200)
            => Json(await _analytics.GetRfmSegmentsAsync(limit));

        [HttpGet, Route("analiz/api/geo")]
        public async Task<IActionResult> Geo(string metric = "revenue", int days = 90)
            => Json(await _analytics.GetGeoDistributionAsync(metric, days));

        [HttpGet, Route("analiz/api/churn-risk")]
        public async Task<IActionResult> ChurnRisk(int limit = 20)
            => Json(await _analytics.GetChurnRiskCustomersAsync(limit));

        [HttpGet, Route("analiz/api/purchase-likely")]
        public async Task<IActionResult> PurchaseLikely(int limit = 20)
            => Json(await _analytics.GetPurchaseLikelyCustomersAsync(limit));

        [HttpGet, Route("analiz/api/forecast")]
        public async Task<IActionResult> Forecast()
            => Json(await _forecast.ComputeFromTimeseriesAsync());

        [HttpGet, Route("analiz/api/targets")]
        public async Task<IActionResult> Targets(int year, int? month = null)
            => Json(await _targets.GetTargetsAsync(year, month));

        [HttpPost, Route("analiz/api/target-save")]
        public async Task<IActionResult> TargetSave([FromForm] SalesTarget target)
        {
            var r = await _targets.UpsertAsync(target);
            return Json(new { success = r.ok, id = r.id, message = r.msg });
        }

        [HttpPost, Route("analiz/api/target-delete")]
        public async Task<IActionResult> TargetDelete(int id)
        {
            var ok = await _targets.DeleteAsync(id);
            return Json(new { success = ok });
        }

        [HttpGet, Route("analiz/api/target-vs-actual")]
        public async Task<IActionResult> TargetVsActual(int year, int month)
            => Json(await _targets.GetTargetVsActualAsync(year, month));

        [HttpPost, Route("analiz/api/recompute-segments")]
        public async Task<IActionResult> RecomputeSegments()
        {
            var r = await _segmentJob.RecomputeAllAsync();
            return Json(new { success = r.ok, count = r.count, message = r.msg });
        }

        [HttpPost, Route("analiz/api/insight-business")]
        public async Task<IActionResult> InsightBusiness()
            => Json(new { markdown = await _insights.GenerateBusinessInsightAsync() });

        [HttpPost, Route("analiz/api/insight-target")]
        public async Task<IActionResult> InsightTarget(int year, int month)
            => Json(new { markdown = await _insights.GenerateTargetDeviationCommentAsync(year, month) });

        [HttpPost, Route("analiz/api/insight-customer")]
        public async Task<IActionResult> InsightCustomer()
            => Json(new { markdown = await _insights.GenerateCustomerBehaviorInsightAsync() });

        [HttpPost, Route("analiz/api/coach-ask")]
        public async Task<IActionResult> CoachAsk(string question)
            => Json(new { answer = await _insights.AskCoachAsync(question) });
    }
}
