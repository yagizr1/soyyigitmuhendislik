using Microsoft.EntityFrameworkCore;
using GioWeb.Data;
using GioWeb.Models;
using System.Text.Json;

namespace GioWeb.Services;

public class AnalyticsService
{
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;
    private readonly IHttpClientFactory _httpClientFactory;

    public AnalyticsService(IDbContextFactory<GioWebDbContext> dbFactory, IHttpClientFactory httpClientFactory)
    {
        _dbFactory = dbFactory;
        _httpClientFactory = httpClientFactory;
    }

    public async Task LogVisitAsync(string ip, string url, string? referrer, string? userAgent, string sessionId)
    {
        try
        {
            var log = new VisitorLog
            {
                IpAddress = ip,
                PageUrl = url,
                Referrer = referrer,
                UserAgent = userAgent,
                SessionId = sessionId,
                Timestamp = DateTime.UtcNow
            };

            // Lokasyon bul (IP-API.com - Free for non-commerical)
            if (ip != "::1" && ip != "127.0.0.1")
            {
                try
                {
                    var client = _httpClientFactory.CreateClient();
                    var response = await client.GetAsync($"http://ip-api.com/json/{ip}");
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(json);
                        var root = doc.RootElement;
                        if (root.GetProperty("status").GetString() == "success")
                        {
                            log.Country = root.GetProperty("country").GetString();
                            log.City = root.GetProperty("city").GetString();
                        }
                    }
                }
                catch { /* Ignore ip-api errors */ }
            }
            else
            {
                log.Country = "Yerel";
                log.City = "Geliştirme Modu";
            }

            using var db = await _dbFactory.CreateDbContextAsync();
            db.VisitorLogs.Add(log);
            await db.SaveChangesAsync();
            Console.WriteLine($"📊 Ziyaret Loglandı: {log.PageUrl} | IP: {log.IpAddress} | Lokasyon: {log.City}, {log.Country}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Analytics Log Hatası: {ex.Message}");
        }
    }


    public async Task UpdateStayDurationAsync(string sessionId, string url, int seconds)
    {
        try
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            var lastLog = await db.VisitorLogs
                .Where(x => x.SessionId == sessionId && x.PageUrl == url)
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
}
