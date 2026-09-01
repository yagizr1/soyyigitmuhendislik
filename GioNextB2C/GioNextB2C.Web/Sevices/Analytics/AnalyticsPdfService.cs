using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Hosting;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace GioNextB2C.Web.Sevices.Analytics
{
    /// <summary>
    /// NatraAtik paterni — KPI + RFM + Hedef + Forecast + AI Yorum tek A4 PDF.
    /// </summary>
    public class AnalyticsPdfService : IAnalyticsPdfService
    {
        private readonly IAnalyticsService _analytics;
        private readonly IForecastService _forecast;
        private readonly ITargetService _targets;
        private readonly IAiInsightService _insights;
        private readonly IWebHostEnvironment _env;

        public AnalyticsPdfService(IAnalyticsService analytics, IForecastService forecast, ITargetService targets, IAiInsightService insights, IWebHostEnvironment env)
        {
            _analytics = analytics;
            _forecast = forecast;
            _targets = targets;
            _insights = insights;
            _env = env;
        }

        private byte[] LoadLogo(string logoPath)
        {
            if (string.IsNullOrWhiteSpace(logoPath)) return null;
            try
            {
                var trimmed = logoPath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar);
                var full = Path.Combine(_env.WebRootPath ?? "wwwroot", trimmed);
                if (File.Exists(full)) return File.ReadAllBytes(full);
            }
            catch { }
            return null;
        }

        public async Task<byte[]> GenerateFullReportAsync(int? year = null, int? month = null, bool includeAiInsight = true)
        {
            var y = year ?? DateTime.Today.Year;
            var m = month ?? DateTime.Today.Month;

            var kpi = await _analytics.GetKpiSummaryAsync();
            var forecast = await _forecast.ComputeFromTimeseriesAsync();
            var cats = await _analytics.GetCategoryShareAsync(90);
            var timeseries = await _analytics.GetSalesTimeseriesAsync(12);
            var rfm = await _analytics.GetRfmSegmentsAsync(500);
            var churn = await _analytics.GetChurnRiskCustomersAsync(10);
            var likely = await _analytics.GetPurchaseLikelyCustomersAsync(10);
            var targets = await _targets.GetTargetVsActualAsync(y, m);

            string aiInsight = "";
            if (includeAiInsight)
            {
                try { aiInsight = await _insights.GenerateBusinessInsightAsync(); }
                catch { aiInsight = "AI içgörüsü üretilemedi."; }
            }

            string companyName = "GioNextB2C";
            byte[] logoBytes = null;
            try
            {
                using var db = new NatraDbContext();
                var settings = db.Settings.FirstOrDefault();
                if (!string.IsNullOrEmpty(settings?.CompanyName)) companyName = settings.CompanyName;
                logoBytes = LoadLogo(settings?.Logo);
            }
            catch { }

            // Renkler — mor/mavi gradient (sidebar paletiyle uyumlu)
            string brand = "#667eea";
            string brandDark = "#5b21b6";
            string brandLight = "#ede9fe";
            string ink = "#1a1d24";
            string soft = "#64748b";
            string green = "#16a34a";
            string yellow = "#f59e0b";
            string red = "#dc2626";

            var rfmGroups = rfm.GroupBy(r => r.Segment ?? "Regular")
                .Select(g => new { Segment = g.Key, Count = g.Count(), TotalM = g.Sum(x => x.Monetary) })
                .OrderByDescending(g => g.TotalM)
                .ToList();

            var doc = Document.Create(c =>
            {
                c.Page(page =>
                {
                    page.Margin(28);
                    page.Size(PageSizes.A4);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(t => t.FontFamily("Helvetica").FontSize(9).FontColor(ink));

                    // ============ HEADER ============
                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            if (logoBytes is { Length: > 0 })
                            {
                                row.ConstantItem(58).AlignMiddle().Height(48).Image(logoBytes).FitArea();
                                row.ConstantItem(10);
                            }
                            row.RelativeItem().Column(cc =>
                            {
                                cc.Item().Text("ANALIZ RAPORU · BI ÖZET").FontSize(15).Bold().FontColor(brand);
                                cc.Item().Text($"{y}/{m:D2} Dönemi · {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(8).FontColor(soft);
                            });
                            row.ConstantItem(180).AlignRight().Column(cc =>
                            {
                                cc.Item().Text(companyName).FontSize(11).Bold().FontColor(brandDark);
                                cc.Item().Text("GioNext Analiz").FontSize(8).FontColor(soft);
                            });
                        });
                        col.Item().PaddingTop(6).BorderBottom(2).BorderColor(brand);
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.DefaultTextStyle(s => s.FontSize(8).FontColor(soft));
                        t.Span("Sayfa ");
                        t.CurrentPageNumber();
                        t.Span(" / ");
                        t.TotalPages();
                        t.Span($"  ·  {companyName}  ·  Powered by GioNext Analiz + Groq AI");
                    });

                    page.Content().PaddingVertical(8).Column(col =>
                    {
                        // ============ KPI KARTLARI ============
                        col.Item().Text("KPI ÖZETİ").Bold().FontSize(11).FontColor(brand);
                        col.Item().PaddingTop(4).Row(row =>
                        {
                            row.RelativeItem().Background(brandLight).Padding(8).Column(c1 =>
                            {
                                c1.Item().Text("BU AY CIRO").FontSize(7).Bold().FontColor(brandDark);
                                c1.Item().PaddingTop(2).Text($"₺{kpi.MonthRevenue:N0}").FontSize(13).Bold();
                                c1.Item().Text($"{kpi.OrderCount} sipariş · AOV ₺{kpi.AvgOrderValue:N0}").FontSize(7).FontColor(soft);
                            });
                            row.ConstantItem(4);
                            row.RelativeItem().Background(brandLight).Padding(8).Column(c1 =>
                            {
                                c1.Item().Text("MÜŞTERILER").FontSize(7).Bold().FontColor(brandDark);
                                c1.Item().PaddingTop(2).Text($"{kpi.CustomerCount:N0}").FontSize(13).Bold();
                                c1.Item().Text($"{kpi.NewCustomers30d} yeni (30g) · {kpi.ActiveCustomers90d} aktif").FontSize(7).FontColor(soft);
                            });
                            row.ConstantItem(4);
                            row.RelativeItem().Background(brandLight).Padding(8).Column(c1 =>
                            {
                                c1.Item().Text("BUGÜN").FontSize(7).Bold().FontColor(brandDark);
                                c1.Item().PaddingTop(2).Text($"₺{kpi.TodayRevenue:N0}").FontSize(13).Bold();
                                c1.Item().Text($"{kpi.PendingOrders} bekleyen · {kpi.LowStockCount} düşük stok").FontSize(7).FontColor(soft);
                            });
                            row.ConstantItem(4);
                            row.RelativeItem().Background("#fee2e2").Padding(8).Column(c1 =>
                            {
                                c1.Item().Text("CHURN RISKI").FontSize(7).Bold().FontColor(red);
                                c1.Item().PaddingTop(2).Text($"{kpi.ChurnRiskCount}").FontSize(13).Bold();
                                c1.Item().Text("müşteri kayıp riskinde").FontSize(7).FontColor(soft);
                            });
                        });

                        // ============ İSTATİSTİK GÖSTERGELERİ ============
                        col.Item().PaddingTop(14).Text("İSTATİSTİKSEL GÖSTERGELER (24 ay)").Bold().FontSize(11).FontColor(brand);
                        col.Item().PaddingTop(4).Table(t =>
                        {
                            t.ColumnsDefinition(cd =>
                            {
                                cd.RelativeColumn();
                                cd.RelativeColumn();
                                cd.RelativeColumn();
                                cd.RelativeColumn();
                                cd.RelativeColumn();
                                cd.RelativeColumn();
                            });
                            void Stat(string lbl, string val, string sub)
                            {
                                t.Cell().Border(0.5f).BorderColor("#e2e8f0").Padding(6).Column(c1 =>
                                {
                                    c1.Item().Text(lbl).FontSize(7).Bold().FontColor(soft);
                                    c1.Item().PaddingTop(2).Text(val).FontSize(10).Bold().FontColor(ink);
                                    c1.Item().Text(sub).FontSize(7).FontColor(soft);
                                });
                            }
                            Stat("TREND", forecast.TrendLabel, $"%{forecast.MonthlyChangePct:N1} aylık · R²={forecast.R2:N3}");
                            Stat("SONRAKI AY", $"₺{forecast.NextMonthForecast:N0}", "lineer regresyon");
                            Stat("YoY", $"{(forecast.YearOverYearPct > 0 ? "+" : "")}%{forecast.YearOverYearPct:N1}", "vs geçen yıl");
                            Stat("CV", forecast.Cv.ToString("N3"), forecast.Cv < 0.3 ? "düzenli" : forecast.Cv < 0.5 ? "değişken" : "yüksek");
                            Stat("HHI", forecast.Hhi.ToString("N0"), forecast.Hhi > 2500 ? "yüksek" : forecast.Hhi > 1500 ? "orta" : "düşük");
                            Stat("DSO", $"{forecast.DsoDays:N1}g", "tahsil süresi");
                        });

                        // ============ AYLIK CIRO TABLOSU ============
                        col.Item().PaddingTop(14).Text("AYLIK CIRO (son 12 ay)").Bold().FontSize(11).FontColor(brand);
                        col.Item().PaddingTop(4).Table(t =>
                        {
                            t.ColumnsDefinition(cd =>
                            {
                                cd.ConstantColumn(70);
                                cd.RelativeColumn();
                                cd.ConstantColumn(70);
                            });
                            t.Header(h =>
                            {
                                h.Cell().Background(brand).Padding(5).Text("AY").FontColor(Colors.White).Bold().FontSize(8);
                                h.Cell().Background(brand).Padding(5).Text("CIRO (₺)").FontColor(Colors.White).Bold().FontSize(8);
                                h.Cell().Background(brand).Padding(5).AlignRight().Text("SİPARİŞ").FontColor(Colors.White).Bold().FontSize(8);
                            });
                            var maxRev = timeseries.Any() ? Math.Max(1, (double)timeseries.Max(x => x.Revenue)) : 1;
                            foreach (var ts in timeseries.TakeLast(12))
                            {
                                t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).Text(ts.Period).FontSize(8);
                                t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).Text($"₺{ts.Revenue:N0}").FontSize(8);
                                t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).AlignRight().Text($"{ts.OrderCount}").FontSize(8);
                            }
                        });

                        // ============ KATEGORI ============
                        if (cats.Any())
                        {
                            col.Item().PaddingTop(14).Text("KATEGORI DAĞILIMI (90g, top 6)").Bold().FontSize(11).FontColor(brand);
                            col.Item().PaddingTop(4).Table(t =>
                            {
                                t.ColumnsDefinition(cd => { cd.RelativeColumn(); cd.ConstantColumn(90); cd.ConstantColumn(60); });
                                t.Header(h =>
                                {
                                    h.Cell().Background(brand).Padding(5).Text("KATEGORI").FontColor(Colors.White).Bold().FontSize(8);
                                    h.Cell().Background(brand).Padding(5).AlignRight().Text("CIRO").FontColor(Colors.White).Bold().FontSize(8);
                                    h.Cell().Background(brand).Padding(5).AlignRight().Text("PAY").FontColor(Colors.White).Bold().FontSize(8);
                                });
                                foreach (var cat in cats.Take(6))
                                {
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).Text(cat.Category ?? "—").FontSize(8);
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).AlignRight().Text($"₺{cat.Revenue:N0}").FontSize(8);
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).AlignRight().Text($"%{cat.Share * 100:N1}").FontSize(8);
                                }
                            });
                        }

                        // ============ RFM ============
                        if (rfmGroups.Any())
                        {
                            col.Item().PaddingTop(14).Text("MÜŞTERI SEGMENTASYONU (RFM)").Bold().FontSize(11).FontColor(brand);
                            col.Item().PaddingTop(4).Table(t =>
                            {
                                t.ColumnsDefinition(cd => { cd.RelativeColumn(); cd.ConstantColumn(80); cd.ConstantColumn(120); });
                                t.Header(h =>
                                {
                                    h.Cell().Background(brand).Padding(5).Text("SEGMENT").FontColor(Colors.White).Bold().FontSize(8);
                                    h.Cell().Background(brand).Padding(5).AlignRight().Text("MÜŞTERI").FontColor(Colors.White).Bold().FontSize(8);
                                    h.Cell().Background(brand).Padding(5).AlignRight().Text("TOPLAM ₺").FontColor(Colors.White).Bold().FontSize(8);
                                });
                                foreach (var g in rfmGroups)
                                {
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).Text(g.Segment).FontSize(8);
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).AlignRight().Text($"{g.Count}").FontSize(8);
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).AlignRight().Text($"₺{g.TotalM:N0}").FontSize(8);
                                }
                            });
                        }

                        // ============ HEDEF ============
                        if (targets.Any())
                        {
                            col.Item().PageBreak();
                            col.Item().PaddingTop(4).Text($"HEDEF VS GERÇEKLEŞEN — {y}/{m:D2}").Bold().FontSize(11).FontColor(brand);
                            col.Item().PaddingTop(4).Table(t =>
                            {
                                t.ColumnsDefinition(cd =>
                                {
                                    cd.RelativeColumn(2);
                                    cd.RelativeColumn();
                                    cd.RelativeColumn();
                                    cd.RelativeColumn();
                                    cd.ConstantColumn(60);
                                });
                                t.Header(h =>
                                {
                                    h.Cell().Background(brand).Padding(5).Text("KAPSAM").FontColor(Colors.White).Bold().FontSize(8);
                                    h.Cell().Background(brand).Padding(5).Text("TİP").FontColor(Colors.White).Bold().FontSize(8);
                                    h.Cell().Background(brand).Padding(5).AlignRight().Text("HEDEF").FontColor(Colors.White).Bold().FontSize(8);
                                    h.Cell().Background(brand).Padding(5).AlignRight().Text("GERÇEK").FontColor(Colors.White).Bold().FontSize(8);
                                    h.Cell().Background(brand).Padding(5).AlignRight().Text("%").FontColor(Colors.White).Bold().FontSize(8);
                                });
                                foreach (var tr in targets)
                                {
                                    var color = tr.Status == "green" ? green : tr.Status == "yellow" ? yellow : red;
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).Text(tr.ScopeLabel).FontSize(8);
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).Text(tr.TargetType).FontSize(8);
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).AlignRight().Text($"₺{tr.TargetAmount:N0}").FontSize(8);
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).AlignRight().Text($"₺{tr.ActualAmount:N0}").FontSize(8);
                                    t.Cell().BorderBottom(0.5f).BorderColor("#f1f5f9").Padding(4).AlignRight().Text($"%{tr.AchievementPct:N1}").FontSize(8).Bold().FontColor(color);
                                }
                            });
                        }

                        // ============ CHURN + LIKELY ============
                        col.Item().PaddingTop(14).Text("MÜŞTERI DAVRANIŞI").Bold().FontSize(11).FontColor(brand);
                        col.Item().PaddingTop(4).Row(row =>
                        {
                            row.RelativeItem().Column(c1 =>
                            {
                                c1.Item().Text("Çıkış Riski (top 10)").FontSize(9).Bold().FontColor(red);
                                c1.Item().PaddingTop(3).Table(t =>
                                {
                                    t.ColumnsDefinition(cd => { cd.RelativeColumn(); cd.ConstantColumn(40); cd.ConstantColumn(70); });
                                    foreach (var ch in churn)
                                    {
                                        t.Cell().Padding(2).Text(ch.Name ?? "—").FontSize(7);
                                        t.Cell().Padding(2).AlignRight().Text($"{ch.Recency}g").FontSize(7).FontColor(soft);
                                        t.Cell().Padding(2).AlignRight().Text($"₺{ch.Monetary:N0}").FontSize(7);
                                    }
                                });
                            });
                            row.ConstantItem(8);
                            row.RelativeItem().Column(c1 =>
                            {
                                c1.Item().Text("Satın Almaya Yatkın (top 10)").FontSize(9).Bold().FontColor(green);
                                c1.Item().PaddingTop(3).Table(t =>
                                {
                                    t.ColumnsDefinition(cd => { cd.RelativeColumn(); cd.ConstantColumn(40); cd.ConstantColumn(70); });
                                    foreach (var lk in likely)
                                    {
                                        t.Cell().Padding(2).Text(lk.Name ?? "—").FontSize(7);
                                        t.Cell().Padding(2).AlignRight().Text($"{lk.Recency}g").FontSize(7).FontColor(soft);
                                        t.Cell().Padding(2).AlignRight().Text($"₺{lk.Monetary:N0}").FontSize(7);
                                    }
                                });
                            });
                        });

                        // ============ AI YORUM ============
                        if (!string.IsNullOrEmpty(aiInsight))
                        {
                            col.Item().PaddingTop(14).Background(brandLight).Padding(10).Column(c1 =>
                            {
                                c1.Item().Text("🤖 AI BAĞIMSIZ DENETÇİ YORUMU").FontSize(10).Bold().FontColor(brandDark);
                                c1.Item().PaddingTop(4).Text(aiInsight).FontSize(8).FontColor(ink);
                            });
                        }
                    });
                });
            });

            return doc.GeneratePdf();
        }
    }
}
