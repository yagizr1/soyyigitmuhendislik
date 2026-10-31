using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using GioWeb.Data;
using GioWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace GioWeb.Services;

public record AnalyticsDateRange(DateTime From, DateTime To, string Label);
public record AnalyticsKpis(
    int Sessions, int PageViews, int UniquePages, double AvgStaySeconds,
    int QuoteClicks, int WhatsAppClicks, int LiveSupportClicks,
    int ProductViews, int CategoryViews);

public record AnalyticsStats(
    double PagesPerSession,
    double BounceRatePct,
    double EngagementRatePct,
    double QuoteCvrPct,
    double WhatsAppCvrPct,
    double SupportCvrPct,
    double CtaCvrPct,
    int PeakHour,
    int PeakHourViews,
    string TopDevice,
    string TopBrowser,
    string TopCity,
    string TopPage,
    string TopProduct,
    double MedianStaySeconds,
    int MobileSharePct,
    int DesktopSharePct);
public record NamedCount(string Name, int Count);
public record TrendPoint(string Label, int Current, int Previous);
public record VisitorDetailRow(
    int Id, DateTime Timestamp, string? SessionId, string? PageUrl, string EventType,
    string? DeviceOs, string? Browser, string? City, string? Country, string? IpAddress,
    int StayDurationSeconds, int? ProductId, int? CategoryId, string? EventLabel, string? ProductName, string? CategoryName);

public class AnalyticsService
{
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;
    private readonly IHttpClientFactory _httpClientFactory;

    public AnalyticsService(IDbContextFactory<GioWebDbContext> dbFactory, IHttpClientFactory httpClientFactory)
    {
        _dbFactory = dbFactory;
        _httpClientFactory = httpClientFactory;
    }

    public static AnalyticsDateRange ResolveRange(string preset, DateTime? customFrom = null, DateTime? customTo = null)
    {
        var now = DateTime.Now;
        var today = now.Date;
        return preset switch
        {
            "yesterday" => new(today.AddDays(-1), today, "Dün"),
            "this_week" => new(StartOfWeek(today), today.AddDays(1), "Bu hafta"),
            "last_week" => new(StartOfWeek(today).AddDays(-7), StartOfWeek(today), "Geçen hafta"),
            "this_month" => new(new DateTime(today.Year, today.Month, 1), today.AddDays(1), "Bu ay"),
            "last_month" => new(
                new DateTime(today.Year, today.Month, 1).AddMonths(-1),
                new DateTime(today.Year, today.Month, 1),
                "Geçen ay"),
            "this_quarter" => new(StartOfQuarter(today), today.AddDays(1), "Bu çeyrek"),
            "last_6_months" => new(today.AddMonths(-6), today.AddDays(1), "Son 6 ay"),
            "this_year" => new(new DateTime(today.Year, 1, 1), today.AddDays(1), "Bu yıl"),
            "custom" when customFrom.HasValue && customTo.HasValue =>
                new(customFrom.Value.Date, customTo.Value.Date.AddDays(1), "Özel aralık"),
            _ => new(today, today.AddDays(1), "Bugün") // today
        };
    }

    public static (AnalyticsDateRange Current, AnalyticsDateRange Previous) ResolveWithComparison(
        string preset, DateTime? customFrom = null, DateTime? customTo = null)
    {
        var cur = ResolveRange(preset, customFrom, customTo);
        var span = cur.To - cur.From;
        var prev = new AnalyticsDateRange(cur.From - span, cur.From, "Önceki dönem");
        return (cur, prev);
    }

    public async Task LogAsync(
        string ip, string url, string? referrer, string? userAgent, string sessionId,
        string eventType = VisitorLog.EventPageView, int? productId = null, int? categoryId = null,
        string? eventLabel = null, int staySeconds = 0)
    {
        try
        {
            var (os, browser) = ParseUserAgent(userAgent);
            var (country, city) = await ResolveLocationAsync(ip);

            // URL'den ürün/kategori çıkar (verilmediyse)
            if (productId == null || categoryId == null)
                (productId, categoryId) = await ResolveIdsFromUrlAsync(url, productId, categoryId);

            await using var db = await _dbFactory.CreateDbContextAsync();
            db.VisitorLogs.Add(new VisitorLog
            {
                IpAddress = Truncate(ip, 50),
                PageUrl = Truncate(url, 500),
                Referrer = Truncate(referrer, 500),
                UserAgent = Truncate(userAgent, 500),
                SessionId = Truncate(sessionId, 50),
                Timestamp = DateTime.UtcNow,
                EventType = string.IsNullOrWhiteSpace(eventType) ? VisitorLog.EventPageView : eventType,
                DeviceOs = os,
                Browser = browser,
                Country = country,
                City = city,
                ProductId = productId,
                CategoryId = categoryId,
                EventLabel = Truncate(eventLabel, 200),
                StayDurationSeconds = Math.Max(0, staySeconds)
            });
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Analytics Log Hatası: {ex.Message}");
        }
    }

    public Task LogVisitAsync(string ip, string url, string? referrer, string? userAgent, string sessionId)
        => LogAsync(ip, url, referrer, userAgent, sessionId);

    public async Task UpdateStayDurationAsync(string sessionId, string url, int seconds)
    {
        if (seconds <= 0 || string.IsNullOrWhiteSpace(sessionId)) return;
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var lastLog = await db.VisitorLogs
                .Where(x => x.SessionId == sessionId
                            && x.PageUrl == url
                            && x.EventType == VisitorLog.EventPageView)
                .OrderByDescending(x => x.Timestamp)
                .FirstOrDefaultAsync();

            if (lastLog != null)
            {
                lastLog.StayDurationSeconds += seconds;
                await db.SaveChangesAsync();
            }
        }
        catch { }
    }

    public async Task<AnalyticsKpis> GetKpisAsync(DateTime from, DateTime to)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var q = db.VisitorLogs.AsNoTracking().Where(x => x.Timestamp >= from.ToUniversalTime() && x.Timestamp < to.ToUniversalTime());

        var pageViews = await q.CountAsync(x => x.EventType == VisitorLog.EventPageView || x.EventType == null || x.EventType == "");
        var sessions = await q.Select(x => x.SessionId).Distinct().CountAsync();
        var uniquePages = await q.Where(x => x.EventType == VisitorLog.EventPageView || x.EventType == null || x.EventType == "")
            .Select(x => x.PageUrl).Distinct().CountAsync();
        var avgStay = await q.Where(x => x.EventType == VisitorLog.EventPageView || x.EventType == null || x.EventType == "")
            .AverageAsync(x => (double?)x.StayDurationSeconds) ?? 0;
        var quotes = await q.CountAsync(x => x.EventType == VisitorLog.EventQuote);
        var wa = await q.CountAsync(x => x.EventType == VisitorLog.EventWhatsApp);
        var support = await q.CountAsync(x => x.EventType == VisitorLog.EventLiveSupport);
        var productViews = await q.CountAsync(x => x.ProductId != null && (x.EventType == VisitorLog.EventPageView || x.EventType == null || x.EventType == ""));
        var categoryViews = await q.CountAsync(x => x.CategoryId != null && (x.EventType == VisitorLog.EventPageView || x.EventType == null || x.EventType == ""));

        return new AnalyticsKpis(sessions, pageViews, uniquePages, Math.Round(avgStay, 1),
            quotes, wa, support, productViews, categoryViews);
    }

    public async Task<AnalyticsStats> GetStatsAsync(DateTime from, DateTime to)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var fromUtc = from.ToUniversalTime();
        var toUtc = to.ToUniversalTime();
        var q = db.VisitorLogs.AsNoTracking().Where(x => x.Timestamp >= fromUtc && x.Timestamp < toUtc);
        var pageQ = q.Where(x => x.EventType == VisitorLog.EventPageView || x.EventType == null || x.EventType == "");

        var sessions = await q.Select(x => x.SessionId).Distinct().CountAsync();
        var pageViews = await pageQ.CountAsync();
        var pagesPerSession = sessions == 0 ? 0 : Math.Round((double)pageViews / sessions, 2);

        // Tek sayfa görüntüleyen oturum oranı (yaklaşık bounce)
        var sessionPageCounts = await pageQ
            .GroupBy(x => x.SessionId)
            .Select(g => g.Count())
            .ToListAsync();
        var bounce = sessionPageCounts.Count == 0 ? 0
            : Math.Round(100.0 * sessionPageCounts.Count(c => c <= 1) / sessionPageCounts.Count, 1);
        var engagement = Math.Round(Math.Max(0, 100 - bounce), 1);

        var quotes = await q.CountAsync(x => x.EventType == VisitorLog.EventQuote);
        var wa = await q.CountAsync(x => x.EventType == VisitorLog.EventWhatsApp);
        var support = await q.CountAsync(x => x.EventType == VisitorLog.EventLiveSupport);
        double Cvr(int n) => sessions == 0 ? 0 : Math.Round(100.0 * n / sessions, 2);

        // Peak hour + device/browser: client-side (MySQL/EF AddHours & coalesce GroupBy kırılgan)
        var pageMeta = await pageQ.Select(x => new { x.Timestamp, x.PageUrl, x.StayDurationSeconds }).ToListAsync();
        var hours = pageMeta
            .GroupBy(x => x.Timestamp.ToLocalTime().Hour)
            .Select(g => new { Hour = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .FirstOrDefault();

        var deviceRaw = await q.Select(x => x.DeviceOs).ToListAsync();
        var devices = deviceRaw
            .GroupBy(x => string.IsNullOrEmpty(x) ? "Bilinmiyor" : x!)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).ToList();
        var browserRaw = await q.Select(x => x.Browser).ToListAsync();
        var browsers = browserRaw
            .GroupBy(x => string.IsNullOrEmpty(x) ? "Bilinmiyor" : x!)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).ToList();
        var cityRaw = await q.Where(x => x.City != null && x.City != "").Select(x => x.City!).ToListAsync();
        var cities = cityRaw
            .GroupBy(x => x)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).FirstOrDefault();
        var topPage = pageMeta
            .GroupBy(x => x.PageUrl)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).FirstOrDefault();

        var productIds = await q.Where(x => x.ProductId != null).Select(x => x.ProductId!.Value).ToListAsync();
        var topProductId = productIds
            .GroupBy(x => x)
            .Select(g => new { Id = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count).FirstOrDefault();
        string topProduct = "—";
        if (topProductId != null)
        {
            topProduct = await db.Products.IgnoreQueryFilters().AsNoTracking()
                .Where(p => p.Id == topProductId.Id)
                .Select(p => p.NameTr ?? ("#" + p.Id))
                .FirstOrDefaultAsync() ?? $"#{topProductId.Id}";
        }

        var stays = pageMeta.Where(x => x.StayDurationSeconds > 0).Select(x => x.StayDurationSeconds).OrderBy(x => x).ToList();
        double median = 0;
        if (stays.Count > 0)
            median = stays.Count % 2 == 1
                ? stays[stays.Count / 2]
                : (stays[stays.Count / 2 - 1] + stays[stays.Count / 2]) / 2.0;

        var totalDev = devices.Sum(d => d.Count);
        var mobile = devices.Where(d => d.Name is "iOS" or "Android").Sum(d => d.Count);
        var desktop = devices.Where(d => d.Name is "Windows" or "Mac OS" or "Linux").Sum(d => d.Count);

        return new AnalyticsStats(
            pagesPerSession,
            bounce,
            engagement,
            Cvr(quotes),
            Cvr(wa),
            Cvr(support),
            Cvr(quotes + wa + support),
            hours?.Hour ?? 0,
            hours?.Count ?? 0,
            devices.FirstOrDefault()?.Name ?? "—",
            browsers.FirstOrDefault()?.Name ?? "—",
            cities?.Name ?? "—",
            ShortPath(topPage?.Name),
            topProduct,
            Math.Round(median, 1),
            totalDev == 0 ? 0 : (int)Math.Round(100.0 * mobile / totalDev),
            totalDev == 0 ? 0 : (int)Math.Round(100.0 * desktop / totalDev)
        );
    }

    public string BuildAiContext(AnalyticsDateRange range, AnalyticsKpis kpis, AnalyticsStats stats,
        AnalyticsKpis? prev, IEnumerable<NamedCount> topPages, IEnumerable<NamedCount> topProducts,
        IEnumerable<NamedCount> devices, IEnumerable<NamedCount> events)
    {
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Dönem: {range.Label} ({range.From:dd.MM.yyyy} – {range.To.AddDays(-1):dd.MM.yyyy})");
        sb.AppendLine($"Oturum: {kpis.Sessions}, Sayfa görüntüleme: {kpis.PageViews}, Ort. süre: {kpis.AvgStaySeconds}sn");
        sb.AppendLine($"Sayfa/oturum: {stats.PagesPerSession}, Bounce: %{stats.BounceRatePct}, Etkileşim: %{stats.EngagementRatePct}");
        sb.AppendLine($"Teklif: {kpis.QuoteClicks} (CVR %{stats.QuoteCvrPct}), WhatsApp: {kpis.WhatsAppClicks} (%{stats.WhatsAppCvrPct}), Destek: {kpis.LiveSupportClicks} (%{stats.SupportCvrPct})");
        sb.AppendLine($"Toplam CTA CVR: %{stats.CtaCvrPct}, Ürün ziyareti: {kpis.ProductViews}, Kategori: {kpis.CategoryViews}");
        sb.AppendLine($"Yoğun saat: {stats.PeakHour}:00 ({stats.PeakHourViews} görüntüleme)");
        sb.AppendLine($"Mobil %{stats.MobileSharePct} / Masaüstü %{stats.DesktopSharePct}, Top OS: {stats.TopDevice}, Top tarayıcı: {stats.TopBrowser}");
        sb.AppendLine($"Top şehir: {stats.TopCity}, Top sayfa: {stats.TopPage}, Top ürün: {stats.TopProduct}, Medyan süre: {stats.MedianStaySeconds}sn");
        if (prev != null)
        {
            sb.AppendLine($"Önceki dönem — Oturum: {prev.Sessions}, Sayfa: {prev.PageViews}, Teklif: {prev.QuoteClicks}, WA: {prev.WhatsAppClicks}");
        }
        sb.AppendLine("Top sayfalar: " + string.Join("; ", topPages.Take(5).Select(x => $"{ShortPath(x.Name)}={x.Count}")));
        sb.AppendLine("Top ürünler: " + string.Join("; ", topProducts.Take(5).Select(x => $"{x.Name}={x.Count}")));
        sb.AppendLine("Cihazlar: " + string.Join("; ", devices.Take(5).Select(x => $"{x.Name}={x.Count}")));
        sb.AppendLine("Olaylar: " + string.Join("; ", events.Select(x => $"{x.Name}={x.Count}")));
        return sb.ToString();
    }

    private static string ShortPath(string? url)
    {
        if (string.IsNullOrEmpty(url)) return "/";
        try
        {
            if (url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                return new Uri(url).PathAndQuery;
        }
        catch { }
        return url.Length > 60 ? url[..60] + "…" : url;
    }

    public async Task<List<NamedCount>> GetTopPagesAsync(DateTime from, DateTime to, int take = 10)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var rows = await PageViewQuery(db, from, to)
            .GroupBy(x => x.PageUrl)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(take)
            .ToListAsync();
        return rows.Select(r => new NamedCount(r.Name ?? "/", r.Count)).ToList();
    }

    public async Task<List<NamedCount>> GetTopLocationsAsync(DateTime from, DateTime to, int take = 10)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var rows = await RangeQuery(db, from, to)
            .Select(x => new { x.City, x.Country })
            .ToListAsync();
        return rows
            .Select(x =>
            {
                if (string.IsNullOrEmpty(x.City) && string.IsNullOrEmpty(x.Country)) return "Bilinmiyor";
                if (string.IsNullOrEmpty(x.City)) return x.Country!;
                if (string.IsNullOrEmpty(x.Country)) return x.City!;
                return $"{x.City}, {x.Country}";
            })
            .GroupBy(x => x)
            .Select(g => new NamedCount(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .Take(take)
            .ToList();
    }

    public async Task<List<NamedCount>> GetDeviceOsAsync(DateTime from, DateTime to)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var rows = await RangeQuery(db, from, to).Select(x => x.DeviceOs).ToListAsync();
        return rows
            .GroupBy(x => string.IsNullOrEmpty(x) ? "Bilinmiyor" : x!)
            .Select(g => new NamedCount(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();
    }

    public async Task<List<NamedCount>> GetBrowsersAsync(DateTime from, DateTime to)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var rows = await RangeQuery(db, from, to).Select(x => x.Browser).ToListAsync();
        return rows
            .GroupBy(x => string.IsNullOrEmpty(x) ? "Bilinmiyor" : x!)
            .Select(g => new NamedCount(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();
    }

    public async Task<List<NamedCount>> GetTopProductsAsync(DateTime from, DateTime to, int take = 10)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var rows = await RangeQuery(db, from, to)
            .Where(x => x.ProductId != null)
            .GroupBy(x => x.ProductId!.Value)
            .Select(g => new { ProductId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(take)
            .ToListAsync();

        var ids = rows.Select(r => r.ProductId).ToList();
        var names = await db.Products.IgnoreQueryFilters().AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .Select(p => new { p.Id, p.NameTr })
            .ToListAsync();
        var map = names.ToDictionary(x => x.Id, x => x.NameTr ?? $"#{x.Id}");

        return rows.Select(r => new NamedCount(map.TryGetValue(r.ProductId, out var n) ? n! : $"#{r.ProductId}", r.Count)).ToList();
    }

    public async Task<List<NamedCount>> GetTopCategoriesAsync(DateTime from, DateTime to, int take = 10)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var rows = await RangeQuery(db, from, to)
            .Where(x => x.CategoryId != null)
            .GroupBy(x => x.CategoryId!.Value)
            .Select(g => new { CategoryId = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(take)
            .ToListAsync();

        var ids = rows.Select(r => r.CategoryId).ToList();
        var names = await db.Categories.IgnoreQueryFilters().AsNoTracking()
            .Where(c => ids.Contains(c.Id))
            .Select(c => new { c.Id, c.NameTr })
            .ToListAsync();
        var map = names.ToDictionary(x => x.Id, x => x.NameTr ?? $"#{x.Id}");

        return rows.Select(r => new NamedCount(map.TryGetValue(r.CategoryId, out var n) ? n! : $"#{r.CategoryId}", r.Count)).ToList();
    }

    public async Task<List<NamedCount>> GetEventBreakdownAsync(DateTime from, DateTime to)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var rows = await RangeQuery(db, from, to).Select(x => x.EventType).ToListAsync();
        return rows
            .GroupBy(x => string.IsNullOrEmpty(x) ? VisitorLog.EventPageView : x)
            .Select(g => new NamedCount(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .ToList();
    }

    public async Task<List<TrendPoint>> GetDailyTrendAsync(DateTime from, DateTime to, DateTime prevFrom, DateTime prevTo)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var curTs = await PageViewQuery(db, from, to).Select(x => x.Timestamp).ToListAsync();
        var prevTs = await PageViewQuery(db, prevFrom, prevTo).Select(x => x.Timestamp).ToListAsync();

        var cur = curTs
            .GroupBy(x => x.ToLocalTime().Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .ToList();
        var prev = prevTs
            .GroupBy(x => x.ToLocalTime().Date)
            .Select(g => new { Day = g.Key, Count = g.Count() })
            .OrderBy(x => x.Day)
            .ToList();

        var curMap = cur.ToDictionary(x => x.Day, x => x.Count);
        var prevList = prev.Select(x => x.Count).ToList();
        var points = new List<TrendPoint>();
        var days = (int)Math.Ceiling((to - from).TotalDays);
        for (var i = 0; i < days; i++)
        {
            var d = from.Date.AddDays(i);
            if (d >= to.Date) break;
            curMap.TryGetValue(d, out var c);
            var p = i < prevList.Count ? prevList[i] : 0;
            points.Add(new TrendPoint(d.ToString("dd/MM", CultureInfo.InvariantCulture), c, p));
        }
        return points;
    }

    public async Task<List<TrendPoint>> GetMonthlyComparisonAsync(int year)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var from = new DateTime(year, 1, 1).ToUniversalTime();
        var to = new DateTime(year + 1, 1, 1).ToUniversalTime();
        var prevFrom = new DateTime(year - 1, 1, 1).ToUniversalTime();
        var prevTo = from;

        var curTs = await PageViewQueryUtc(db, from, to).Select(x => x.Timestamp).ToListAsync();
        var prevTs = await PageViewQueryUtc(db, prevFrom, prevTo).Select(x => x.Timestamp).ToListAsync();
        var cur = curTs.GroupBy(x => x.ToLocalTime().Month).Select(g => new { Month = g.Key, Count = g.Count() }).ToList();
        var prev = prevTs.GroupBy(x => x.ToLocalTime().Month).Select(g => new { Month = g.Key, Count = g.Count() }).ToList();

        var curMap = cur.ToDictionary(x => x.Month, x => x.Count);
        var prevMap = prev.ToDictionary(x => x.Month, x => x.Count);
        var names = new[] { "Oca", "Şub", "Mar", "Nis", "May", "Haz", "Tem", "Ağu", "Eyl", "Eki", "Kas", "Ara" };
        return Enumerable.Range(1, 12).Select(m =>
            new TrendPoint(names[m - 1], curMap.GetValueOrDefault(m), prevMap.GetValueOrDefault(m))).ToList();
    }

    public async Task<(List<VisitorDetailRow> Rows, int Total)> GetDetailsAsync(
        DateTime from, DateTime to, string? eventFilter, string? search, int skip, int take)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var q = RangeQuery(db, from, to);
        if (!string.IsNullOrWhiteSpace(eventFilter) && eventFilter != "all")
            q = q.Where(x => x.EventType == eventFilter);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(x =>
                (x.PageUrl != null && x.PageUrl.Contains(s)) ||
                (x.City != null && x.City.Contains(s)) ||
                (x.IpAddress != null && x.IpAddress.Contains(s)) ||
                (x.SessionId != null && x.SessionId.Contains(s)) ||
                (x.EventLabel != null && x.EventLabel.Contains(s)));
        }

        var total = await q.CountAsync();
        var logs = await q.OrderByDescending(x => x.Timestamp).Skip(skip).Take(take).ToListAsync();

        var pIds = logs.Where(x => x.ProductId.HasValue).Select(x => x.ProductId!.Value).Distinct().ToList();
        var cIds = logs.Where(x => x.CategoryId.HasValue).Select(x => x.CategoryId!.Value).Distinct().ToList();
        var pNames = pIds.Count == 0 ? new Dictionary<int, string>() :
            await db.Products.IgnoreQueryFilters().AsNoTracking()
                .Where(p => pIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.NameTr ?? $"#{p.Id}");
        var cNames = cIds.Count == 0 ? new Dictionary<int, string>() :
            await db.Categories.IgnoreQueryFilters().AsNoTracking()
                .Where(c => cIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, c => c.NameTr ?? $"#{c.Id}");

        var rows = logs.Select(x => new VisitorDetailRow(
            x.Id, x.Timestamp.ToLocalTime(), x.SessionId, x.PageUrl,
            string.IsNullOrEmpty(x.EventType) ? VisitorLog.EventPageView : x.EventType,
            x.DeviceOs, x.Browser, x.City, x.Country, x.IpAddress, x.StayDurationSeconds,
            x.ProductId, x.CategoryId, x.EventLabel,
            x.ProductId.HasValue && pNames.TryGetValue(x.ProductId.Value, out var pn) ? pn : null,
            x.CategoryId.HasValue && cNames.TryGetValue(x.CategoryId.Value, out var cn) ? cn : null
        )).ToList();

        return (rows, total);
    }

    public static (string Os, string Browser) ParseUserAgent(string? ua)
    {
        if (string.IsNullOrWhiteSpace(ua)) return ("Bilinmiyor", "Bilinmiyor");
        var u = ua;

        string os =
            u.Contains("Android", StringComparison.OrdinalIgnoreCase) ? "Android" :
            u.Contains("iPhone", StringComparison.OrdinalIgnoreCase) || u.Contains("iPad", StringComparison.OrdinalIgnoreCase) || u.Contains("iOS", StringComparison.OrdinalIgnoreCase) ? "iOS" :
            u.Contains("Windows", StringComparison.OrdinalIgnoreCase) ? "Windows" :
            u.Contains("Mac OS", StringComparison.OrdinalIgnoreCase) || u.Contains("Macintosh", StringComparison.OrdinalIgnoreCase) ? "Mac OS" :
            u.Contains("Linux", StringComparison.OrdinalIgnoreCase) || u.Contains("X11", StringComparison.OrdinalIgnoreCase) ? "Linux" :
            "Diğer";

        string browser =
            u.Contains("Edg/", StringComparison.OrdinalIgnoreCase) || u.Contains("Edge/", StringComparison.OrdinalIgnoreCase) ? "Edge" :
            u.Contains("OPR/", StringComparison.OrdinalIgnoreCase) || u.Contains("Opera", StringComparison.OrdinalIgnoreCase) ? "Opera" :
            u.Contains("Chrome/", StringComparison.OrdinalIgnoreCase) && !u.Contains("Edg/", StringComparison.OrdinalIgnoreCase) ? "Chrome" :
            u.Contains("Safari/", StringComparison.OrdinalIgnoreCase) && !u.Contains("Chrome/", StringComparison.OrdinalIgnoreCase) ? "Safari" :
            u.Contains("Firefox/", StringComparison.OrdinalIgnoreCase) ? "Firefox" :
            "Diğer";

        return (os, browser);
    }

    private async Task<(string? Country, string? City)> ResolveLocationAsync(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip) || ip is "::1" or "127.0.0.1" || ip.StartsWith("192.168.") || ip.StartsWith("10."))
            return ("Yerel", "Geliştirme");

        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(3);
            var response = await client.GetAsync($"http://ip-api.com/json/{ip}?fields=status,country,city");
            if (!response.IsSuccessStatusCode) return (null, null);
            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.GetProperty("status").GetString() != "success") return (null, null);
            return (root.GetProperty("country").GetString(), root.GetProperty("city").GetString());
        }
        catch
        {
            return (null, null);
        }
    }

    private async Task<(int? ProductId, int? CategoryId)> ResolveIdsFromUrlAsync(string? url, int? productId, int? categoryId)
    {
        if (string.IsNullOrWhiteSpace(url)) return (productId, categoryId);
        try
        {
            var uri = url.StartsWith("http", StringComparison.OrdinalIgnoreCase)
                ? new Uri(url)
                : new Uri("https://local.invalid" + (url.StartsWith('/') ? url : "/" + url));

            var path = uri.AbsolutePath.TrimEnd('/');
            if (categoryId == null)
            {
                var catMatch = Regex.Match(uri.Query, @"[?&][Cc]at=(\d+)");
                if (catMatch.Success && int.TryParse(catMatch.Groups[1].Value, out var catId))
                    categoryId = catId;
            }

            if (productId == null && path.StartsWith("/urunler/", StringComparison.OrdinalIgnoreCase))
            {
                var slug = path["/urunler/".Length..];
                if (!string.IsNullOrWhiteSpace(slug) && !slug.Contains('/'))
                {
                    await using var db = await _dbFactory.CreateDbContextAsync();
                    var p = await db.Products.IgnoreQueryFilters().AsNoTracking()
                        .Where(x => x.Slug == slug)
                        .Select(x => new { x.Id, x.CategoryId })
                        .FirstOrDefaultAsync();
                    if (p != null)
                    {
                        productId = p.Id;
                        categoryId ??= p.CategoryId;
                    }
                }
            }
        }
        catch { }

        return (productId, categoryId);
    }

    private static IQueryable<VisitorLog> RangeQuery(GioWebDbContext db, DateTime from, DateTime to)
        => db.VisitorLogs.AsNoTracking()
            .Where(x => x.Timestamp >= from.ToUniversalTime() && x.Timestamp < to.ToUniversalTime());

    private static IQueryable<VisitorLog> PageViewQuery(GioWebDbContext db, DateTime from, DateTime to)
        => RangeQuery(db, from, to)
            .Where(x => x.EventType == VisitorLog.EventPageView || x.EventType == null || x.EventType == "");

    private static IQueryable<VisitorLog> PageViewQueryUtc(GioWebDbContext db, DateTime fromUtc, DateTime toUtc)
        => db.VisitorLogs.AsNoTracking()
            .Where(x => x.Timestamp >= fromUtc && x.Timestamp < toUtc
                        && (x.EventType == VisitorLog.EventPageView || x.EventType == null || x.EventType == ""));

    private static DateTime StartOfWeek(DateTime d)
    {
        var diff = (7 + (d.DayOfWeek - DayOfWeek.Monday)) % 7;
        return d.AddDays(-diff).Date;
    }

    private static DateTime StartOfQuarter(DateTime d)
    {
        var q = (d.Month - 1) / 3;
        return new DateTime(d.Year, q * 3 + 1, 1);
    }

    private static string? Truncate(string? v, int max)
        => string.IsNullOrEmpty(v) ? v : (v.Length <= max ? v : v[..max]);
}
