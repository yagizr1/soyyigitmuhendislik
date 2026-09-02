using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace GioNextB2C.Web.Middleware
{
    /// <summary>
    /// Very simple in-memory IP-based rate limiter.
    /// Protects against basic abuse by limiting requests per IP per time window.
    /// NOTE: For web farm / multi-instance deployments, replace with a distributed solution (Redis, etc.).
    /// </summary>
    public class IpRateLimitingMiddleware
    {
        private readonly RequestDelegate _next;

        // Keeps count of requests per IP in the current time window.
        private static readonly ConcurrentDictionary<string, (int Count, DateTime WindowStart)> _counters
            = new ConcurrentDictionary<string, (int, DateTime)>();

        // Configure limits
        private readonly int _maxRequests;
        private readonly TimeSpan _window;

        public IpRateLimitingMiddleware(RequestDelegate next, int maxRequests = 120, int windowSeconds = 60)
        {
            _next = next;
            _maxRequests = maxRequests;
            _window = TimeSpan.FromSeconds(windowSeconds);
        }

        public async Task Invoke(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;

            // Skip rate limiting for static files and some common resources
            if (path.StartsWith("/Content", StringComparison.OrdinalIgnoreCase) ||
                // /uploads listede yoktu: ürün listeleme sayfası tek başına 30-60 görsel
                // isteği üretiyor, birkaç sayfa gezen ziyaretçi 120'lik limiti kendi
                // görselleriyle doldurup kendini boğuyordu.
                path.StartsWith("/uploads", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/css", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/js", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/images", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/favicon", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }

            var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var now = DateTime.UtcNow;

            var entry = _counters.GetOrAdd(ip, _ => (0, now));

            // Reset window if expired
            if (now - entry.WindowStart > _window)
            {
                entry = (0, now);
            }

            entry = (entry.Count + 1, entry.WindowStart);
            _counters[ip] = entry;

            if (entry.Count > _maxRequests)
            {
                // Too many requests from this IP in the current window.
                context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                context.Response.Headers["Retry-After"] = _window.TotalSeconds.ToString("F0");
                await context.Response.WriteAsync("Too many requests. Please try again later.");
                return;
            }

            await _next(context);
        }
    }
}


