using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GioNextB2C.Web.Services.Ai;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public class AiInsightService : IAiInsightService
    {
        private readonly IAnalyticsService _analytics;
        private readonly IForecastService _forecast;
        private readonly ITargetService _targets;
        private readonly IAiRouter _ai;

        public AiInsightService(IAnalyticsService analytics, IForecastService forecast, ITargetService targets, IAiRouter ai)
        {
            _analytics = analytics;
            _forecast = forecast;
            _targets = targets;
            _ai = ai;
        }

        public async Task<string> GenerateBusinessInsightAsync()
        {
            var kpi = await _analytics.GetKpiSummaryAsync();
            var f = await _forecast.ComputeFromTimeseriesAsync();
            var cats = await _analytics.GetCategoryShareAsync(90);
            var system = "Sen GioNextB2C için bağımsız denetçi ve satış danışmanısın. SADECE verilen veriyi kullan, uydurma. Türkçe yanıt ver. Markdown başlık (#, ##) KULLANMA — **kalın** olabilir. 4-6 paragraf analiz + 3-5 madde eyleme dönük aksiyon öner. Riskleri ve fırsatları net belirt.";
            var user = BuildBusinessContext(kpi, f, cats);
            return await Call(system, user);
        }

        public async Task<string> GenerateTargetDeviationCommentAsync(int year, int month)
        {
            var rows = await _targets.GetTargetVsActualAsync(year, month);
            if (!rows.Any()) return "Bu ay için hedef tanımlı değil. Hedef Analiz sayfasından ekleyebilirsiniz.";
            var system = "Sen satış yöneticisinin bağımsız denetçisisin. SADECE verilen hedef/gerçekleşen verisini kullan. Markdown başlık YOK. 3-4 paragraf + 3 somut aksiyon önerisi.";
            var sb = new StringBuilder();
            sb.AppendLine($"Hedef vs Gerçekleşen — {year}/{month:D2}:");
            foreach (var r in rows)
            {
                sb.AppendLine($"- {r.ScopeLabel} / {r.TargetType}: Hedef ₺{r.TargetAmount:N0}, Gerçek ₺{r.ActualAmount:N0}, Başarı %{r.AchievementPct:N1} ({r.Status})");
            }
            return await Call(system, sb.ToString());
        }

        public async Task<string> GenerateCustomerBehaviorInsightAsync()
        {
            var rfm = await _analytics.GetRfmSegmentsAsync(200);
            var churn = await _analytics.GetChurnRiskCustomersAsync(10);
            var likely = await _analytics.GetPurchaseLikelyCustomersAsync(10);
            var system = "Sen müşteri davranış analistisin. SADECE verilen RFM ve müşteri verisini kullan. 4-5 paragraf + 3-5 somut aksiyon önerisi. Türkçe, markdown başlık YOK.";
            var sb = new StringBuilder();
            sb.AppendLine($"RFM Segment Dağılımı (top 200):");
            foreach (var grp in rfm.GroupBy(r => r.Segment))
            {
                sb.AppendLine($"- {grp.Key}: {grp.Count()} müşteri, toplam M=₺{grp.Sum(g => g.Monetary):N0}");
            }
            sb.AppendLine();
            sb.AppendLine($"Çıkış riski: {churn.Count} müşteri (M ortalama ₺{(churn.Any() ? churn.Average(c => c.Monetary) : 0):N0})");
            sb.AppendLine($"Satın almaya yatkın: {likely.Count} müşteri");
            return await Call(system, sb.ToString());
        }

        public async Task<string> AskCoachAsync(string question)
        {
            if (string.IsNullOrWhiteSpace(question)) return "Sorunuzu boş bıraktınız.";
            var kpi = await _analytics.GetKpiSummaryAsync();
            var f = await _forecast.ComputeFromTimeseriesAsync();
            var cats = await _analytics.GetCategoryShareAsync(90);
            var rfm = await _analytics.GetRfmSegmentsAsync(50);
            var system = "Sen GioNextB2C için bağımsız denetçi, satış ve operasyon danışmanısın. SADECE verilen veriyi kullan, uydurma. Türkçe yanıt ver. Markdown başlık (#, ##) YOK — **kalın** OK. Soruya doğrudan, 2-4 paragraf, ardından 3-5 madde eyleme dönük aksiyon öner. Riskleri ve fırsatları net belirt.";
            var ctx = new StringBuilder();
            ctx.AppendLine("=== VERİ ÖZETİ ===");
            ctx.AppendLine(BuildBusinessContext(kpi, f, cats));
            ctx.AppendLine();
            ctx.AppendLine("RFM (top 50 müşteri):");
            foreach (var grp in rfm.GroupBy(r => r.Segment))
            {
                ctx.AppendLine($"  {grp.Key}: {grp.Count()} müşteri, M={grp.Sum(g => g.Monetary):N0}₺");
            }
            ctx.AppendLine();
            ctx.AppendLine($"KULLANICININ SORUSU: {question}");
            return await Call(system, ctx.ToString());
        }

        private static string BuildBusinessContext(KpiSummary kpi, ForecastResult f, List<CategorySharePoint> cats)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"KPI'lar:");
            sb.AppendLine($"- Bugün Ciro: ₺{kpi.TodayRevenue:N2}");
            sb.AppendLine($"- Bu Ay Ciro: ₺{kpi.MonthRevenue:N2} ({kpi.OrderCount} sipariş, AOV ₺{kpi.AvgOrderValue:N2})");
            sb.AppendLine($"- Yıl Ciro: ₺{kpi.YearRevenue:N2}");
            sb.AppendLine($"- Toplam Müşteri: {kpi.CustomerCount}, Son 30 günde yeni: {kpi.NewCustomers30d}, Aktif (R≤90g): {kpi.ActiveCustomers90d}");
            sb.AppendLine($"- Churn Riski: {kpi.ChurnRiskCount} müşteri");
            sb.AppendLine($"- Düşük Stok: {kpi.LowStockCount} ürün");
            sb.AppendLine($"- Bekleyen Sipariş: {kpi.PendingOrders}");
            sb.AppendLine();
            sb.AppendLine($"İstatistiksel Göstergeler (24 ay):");
            sb.AppendLine($"- Trend: {f.TrendLabel} (% {f.MonthlyChangePct:N1} aylık), R²={f.R2:N3}");
            sb.AppendLine($"- YoY: %{f.YearOverYearPct:N1}");
            sb.AppendLine($"- Sonraki Ay Tahmini: ₺{f.NextMonthForecast:N0}");
            sb.AppendLine($"- CV (Düzenlilik): {f.Cv:N3} ({(f.Cv < 0.3 ? "düzenli" : f.Cv < 0.5 ? "değişken" : "yüksek değişken")})");
            sb.AppendLine($"- HHI (Kategori yoğunlaşma): {f.Hhi:N0} ({(f.Hhi > 2500 ? "yüksek" : f.Hhi > 1500 ? "orta" : "düşük")})");
            sb.AppendLine($"- DSO (Tahsil süresi): {f.DsoDays:N1} gün");
            sb.AppendLine();
            sb.AppendLine($"Kategori payları (son 90g, top 5):");
            foreach (var c in cats.Take(5))
            {
                sb.AppendLine($"  - {c.Category}: ₺{c.Revenue:N0} (%{c.Share * 100:N1})");
            }
            return sb.ToString();
        }

        private async Task<string> Call(string system, string user)
        {
            try
            {
                var messages = new List<AiChatMessage>
                {
                    new AiChatMessage { Role = "system", Content = system },
                    new AiChatMessage { Role = "user", Content = user }
                };
                var result = await _ai.ChatAsync(messages);
                return result?.Content ?? "(AI yanıtı boş)";
            }
            catch (System.Exception ex)
            {
                return $"AI bağlantı hatası: {ex.Message}. AI Ayarları'ndan Groq/OpenAI yapılandırın.";
            }
        }
    }
}
