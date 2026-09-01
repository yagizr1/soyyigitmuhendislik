using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public class ForecastService : IForecastService
    {
        private readonly IAnalyticsService _analytics;
        public ForecastService(IAnalyticsService analytics) { _analytics = analytics; }

        /// <summary>Lineer regresyon + CV + HHI bileşimi (B2B.Blazor port).</summary>
        public ForecastResult ComputeForSeries(IList<decimal> values)
        {
            var result = new ForecastResult { TrendLabel = "Sabit" };
            if (values == null || values.Count < 2) return result;

            int n = values.Count;
            var xs = Enumerable.Range(0, n).Select(i => (double)i).ToArray();
            var ys = values.Select(v => (double)v).ToArray();
            double xMean = xs.Average(), yMean = ys.Average();

            double num = 0, denX = 0;
            for (int i = 0; i < n; i++) { num += (xs[i] - xMean) * (ys[i] - yMean); denX += (xs[i] - xMean) * (xs[i] - xMean); }
            double slope = denX > 0 ? num / denX : 0;
            double intercept = yMean - slope * xMean;

            double ssRes = 0, ssTot = 0;
            for (int i = 0; i < n; i++)
            {
                double predicted = slope * xs[i] + intercept;
                ssRes += Math.Pow(ys[i] - predicted, 2);
                ssTot += Math.Pow(ys[i] - yMean, 2);
            }
            double r2 = ssTot > 0 ? 1.0 - (ssRes / ssTot) : 0;

            double monthlyPct = yMean > 0 ? (slope / yMean) * 100 : 0;
            string label = Math.Abs(monthlyPct) < 2 ? "Sabit" : (monthlyPct > 0 ? "Artış" : "Azalış");
            decimal next = (decimal)(slope * n + intercept);
            if (next < 0) next = 0;

            // Year-over-year
            decimal yoy = 0;
            if (n >= 13)
            {
                decimal cur = values[n - 1];
                decimal lastYear = values[n - 13];
                yoy = lastYear > 0 ? (cur - lastYear) / lastYear * 100 : 0;
            }

            // CV
            double stddev = Math.Sqrt(ys.Select(y => Math.Pow(y - yMean, 2)).Sum() / n);
            double cv = yMean > 0 ? stddev / yMean : 0;

            result.Slope = slope;
            result.Intercept = intercept;
            result.R2 = Math.Round(r2, 3);
            result.TrendLabel = label;
            result.MonthlyChangePct = Math.Round(monthlyPct, 2);
            result.NextMonthForecast = next;
            result.YearOverYearPct = Math.Round(yoy, 2);
            result.Cv = Math.Round(cv, 3);
            return result;
        }

        public async Task<ForecastResult> ComputeFromTimeseriesAsync()
        {
            var series = await _analytics.GetSalesTimeseriesAsync(24);
            var values = series.Select(s => s.Revenue).ToList();
            var result = ComputeForSeries(values);

            // HHI: kategori payları
            var cats = await _analytics.GetCategoryShareAsync(90);
            result.Hhi = ComputeHhi(cats.Select(c => c.Share).ToList());

            // DSO: ortalama tahsil süresi (OrderH.Status=1 olma süresi, Status=1 atılan kayıtlar)
            using var db = new NatraDbContext();
            var completed = db.OrderH.Where(o => o.Status == 1).OrderByDescending(o => o.Id).Take(200).ToList();
            if (completed.Any())
            {
                // Status değişme tarihi yok, sadece RecDate var — DSO yaklaşık değer
                var avg = completed.Average(o => (DateTime.Now - o.RecDate).TotalDays);
                result.DsoDays = Math.Round(avg, 1);
            }
            return result;
        }

        public double ComputeHhi(IList<double> shares)
        {
            if (shares == null || !shares.Any()) return 0;
            return Math.Round(shares.Sum(s => s * s) * 10000, 1);
        }
    }
}
