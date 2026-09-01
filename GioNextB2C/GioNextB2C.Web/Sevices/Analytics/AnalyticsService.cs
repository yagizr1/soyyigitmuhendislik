using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public class AnalyticsService : IAnalyticsService
    {
        public Task<KpiSummary> GetKpiSummaryAsync()
        {
            using var db = new NatraDbContext();
            var today = DateTime.Today;
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var yearStart = new DateTime(today.Year, 1, 1);

            var orders = db.Order.Where(o => o.AddedDate >= yearStart.AddYears(-1)).ToList();
            var users = db.User.ToList();

            var todayRev = orders.Where(o => o.AddedDate.Date == today).Sum(o => o.Price * o.Quantiy);
            var monthRev = orders.Where(o => o.AddedDate >= monthStart).Sum(o => o.Price * o.Quantiy);
            var yearRev = orders.Where(o => o.AddedDate >= yearStart).Sum(o => o.Price * o.Quantiy);

            var customerOrders = orders.GroupBy(o => o.UserID).ToList();
            var newCust30 = users.Where(u =>
            {
                if (string.IsNullOrEmpty(u.AddedDate)) return false;
                return DateTime.TryParse(u.AddedDate, out var d) && d >= today.AddDays(-30);
            }).Count();
            var activeCust90 = customerOrders.Count(g => g.Any(o => o.AddedDate >= today.AddDays(-90)));
            var churnRisk = customerOrders.Count(g =>
            {
                var lastOrder = g.Max(o => o.AddedDate);
                var count = g.Count();
                var spent = g.Sum(o => o.Price * o.Quantiy);
                return (today - lastOrder).TotalDays > 90 && count >= 3 && spent >= 500;
            });

            var lowStock = db.Products.Count(p => p.B2C && p.StokBakiye < 5);
            var pending = db.OrderH.Count(o => o.Status == 0);
            var orderCount = orders.Count(o => o.AddedDate >= monthStart);
            var aov = orderCount > 0 ? monthRev / orderCount : 0;

            return Task.FromResult(new KpiSummary
            {
                TodayRevenue = todayRev,
                MonthRevenue = monthRev,
                YearRevenue = yearRev,
                AvgOrderValue = aov,
                OrderCount = orderCount,
                CustomerCount = users.Count,
                NewCustomers30d = newCust30,
                ActiveCustomers90d = activeCust90,
                ChurnRiskCount = churnRisk,
                LowStockCount = lowStock,
                PendingOrders = pending
            });
        }

        public Task<List<TimeseriesPoint>> GetSalesTimeseriesAsync(int months = 24)
        {
            using var db = new NatraDbContext();
            var since = DateTime.Today.AddMonths(-months);
            var orders = db.Order.Where(o => o.AddedDate >= since).ToList();

            var grouped = orders
                .GroupBy(o => new { o.AddedDate.Year, o.AddedDate.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new TimeseriesPoint
                {
                    Period = $"{g.Key.Year:D4}-{g.Key.Month:D2}",
                    Revenue = g.Sum(o => o.Price * o.Quantiy),
                    OrderCount = g.Count()
                }).ToList();

            // Eksik ayları 0 ile doldur
            var result = new List<TimeseriesPoint>();
            var cursor = new DateTime(since.Year, since.Month, 1);
            var end = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            while (cursor <= end)
            {
                var key = $"{cursor.Year:D4}-{cursor.Month:D2}";
                var existing = grouped.FirstOrDefault(g => g.Period == key);
                result.Add(existing ?? new TimeseriesPoint { Period = key, Revenue = 0, OrderCount = 0 });
                cursor = cursor.AddMonths(1);
            }
            return Task.FromResult(result);
        }

        public Task<List<CategorySharePoint>> GetCategoryShareAsync(int days = 90)
        {
            using var db = new NatraDbContext();
            var since = DateTime.Today.AddDays(-days);
            var orders = db.Order.Where(o => o.AddedDate >= since).ToList();
            var products = db.Products.Select(p => new { p.ID, p.KategoriAdi }).ToList();

            var joined = orders.Join(products, o => o.ProductID, p => p.ID,
                (o, p) => new { Category = p.KategoriAdi ?? "Diğer", Revenue = o.Price * o.Quantiy });
            var grouped = joined.GroupBy(x => x.Category).Select(g => new CategorySharePoint
            {
                Category = g.Key,
                Revenue = g.Sum(x => x.Revenue)
            }).OrderByDescending(c => c.Revenue).ToList();

            var total = grouped.Sum(c => c.Revenue);
            if (total > 0) foreach (var c in grouped) c.Share = (double)(c.Revenue / total);
            return Task.FromResult(grouped);
        }

        public Task<List<RfmSegmentRow>> GetRfmSegmentsAsync(int limit = 200)
        {
            using var db = new NatraDbContext();
            // CustomerSegment'ten oku, yoksa anlık hesapla
            var segments = db.CustomerSegment.OrderByDescending(s => s.MonetaryAmount).Take(limit).ToList();
            if (!segments.Any())
            {
                return Task.FromResult(new List<RfmSegmentRow>());
            }
            var userIds = segments.Select(s => s.UserId).ToList();
            var users = db.User.Where(u => userIds.Contains(u.ID)).ToList();
            var rows = segments.Select(s =>
            {
                var u = users.FirstOrDefault(x => x.ID == s.UserId);
                return new RfmSegmentRow
                {
                    UserId = s.UserId,
                    UserName = u?.UserName ?? $"#{s.UserId}",
                    UserEmail = u?.UserEmail,
                    Recency = s.RecencyDays,
                    Frequency = s.FrequencyCount,
                    Monetary = s.MonetaryAmount,
                    R = s.RScore, F = s.FScore, M = s.MScore,
                    Segment = s.Segment
                };
            }).ToList();
            return Task.FromResult(rows);
        }

        public Task<List<GeoCityPoint>> GetGeoDistributionAsync(string metric = "revenue", int days = 90)
        {
            using var db = new NatraDbContext();
            var since = DateTime.Today.AddDays(-days);

            var orders = db.Order.Where(o => o.AddedDate >= since).ToList();
            var userIds = orders.Select(o => o.UserID).Distinct().ToList();
            var users = db.User.Where(u => userIds.Contains(u.ID)).ToList();
            var cities = db.City.ToList();

            var rows = orders.Join(users, o => o.UserID, u => u.ID, (o, u) => new
            {
                CityId = u.UserILId,
                Revenue = o.Price * o.Quantiy,
                UserId = u.ID
            })
            .Where(x => x.CityId.HasValue)
            .GroupBy(x => x.CityId.Value)
            .Select(g =>
            {
                var city = cities.FirstOrDefault(c => c.CityID == g.Key);
                return new GeoCityPoint
                {
                    CityId = g.Key,
                    CityName = city?.CityName ?? $"#{g.Key}",
                    PlateCode = city?.CityID.ToString("D2"),
                    Value = metric switch
                    {
                        "orders" => g.Count(),
                        "customers" => g.Select(x => x.UserId).Distinct().Count(),
                        _ => g.Sum(x => x.Revenue)
                    },
                    CustomerCount = g.Select(x => x.UserId).Distinct().Count(),
                    OrderCount = g.Count()
                };
            }).OrderByDescending(x => x.Value).ToList();
            return Task.FromResult(rows);
        }

        public Task<List<CustomerLite>> GetChurnRiskCustomersAsync(int limit = 20)
        {
            using var db = new NatraDbContext();
            var today = DateTime.Today;
            var orders = db.Order.OrderByDescending(o => o.AddedDate).Take(20000).ToList();
            var users = db.User.ToList();

            var grouped = orders.GroupBy(o => o.UserID).Select(g => new
            {
                UserId = g.Key,
                LastOrder = g.Max(o => o.AddedDate),
                Frequency = g.Count(),
                Monetary = g.Sum(o => o.Price * o.Quantiy)
            }).ToList();

            var median = grouped.Any() ? grouped.OrderBy(x => x.Monetary).ElementAt(grouped.Count / 2).Monetary : 0;
            var rows = grouped
                .Where(g => (today - g.LastOrder).TotalDays > 90 && g.Frequency >= 3 && g.Monetary >= median)
                .OrderByDescending(g => g.Monetary)
                .Take(limit)
                .Select(g =>
                {
                    var u = users.FirstOrDefault(x => x.ID == g.UserId);
                    return new CustomerLite
                    {
                        UserId = g.UserId,
                        Name = u?.UserName ?? $"#{g.UserId}",
                        Email = u?.UserEmail,
                        Recency = (int)(today - g.LastOrder).TotalDays,
                        Frequency = g.Frequency,
                        Monetary = g.Monetary,
                        Segment = "AtRisk",
                        Reason = $"{(int)(today - g.LastOrder).TotalDays} gün sipariş yok, geçmişte {g.Frequency} sipariş"
                    };
                }).ToList();
            return Task.FromResult(rows);
        }

        public Task<List<CustomerLite>> GetPurchaseLikelyCustomersAsync(int limit = 20)
        {
            using var db = new NatraDbContext();
            var today = DateTime.Today;
            var orders = db.Order.Where(o => o.AddedDate >= today.AddDays(-60)).ToList();
            var users = db.User.ToList();
            var wishlists = db.Wishlist.GroupBy(w => w.UserId).Select(g => new { UserId = g.Key, Count = g.Count() }).ToList();

            var grouped = orders.GroupBy(o => o.UserID).Select(g => new
            {
                UserId = g.Key,
                LastOrder = g.Max(o => o.AddedDate),
                Frequency = g.Count(),
                Monetary = g.Sum(o => o.Price * o.Quantiy)
            }).ToList();

            var rows = grouped
                .Where(g => (today - g.LastOrder).TotalDays <= 30)
                .Select(g =>
                {
                    var u = users.FirstOrDefault(x => x.ID == g.UserId);
                    var wishlistCount = wishlists.FirstOrDefault(w => w.UserId == g.UserId)?.Count ?? 0;
                    return new
                    {
                        Row = new CustomerLite
                        {
                            UserId = g.UserId,
                            Name = u?.UserName ?? $"#{g.UserId}",
                            Email = u?.UserEmail,
                            Recency = (int)(today - g.LastOrder).TotalDays,
                            Frequency = g.Frequency,
                            Monetary = g.Monetary,
                            Segment = "Potential",
                            Reason = wishlistCount > 0 ? $"Wishlist'te {wishlistCount} ürün + son {(int)(today - g.LastOrder).TotalDays} günde aktif" : $"Son {(int)(today - g.LastOrder).TotalDays} günde aktif"
                        },
                        Score = (wishlistCount * 10 + (decimal)g.Monetary / 100 + g.Frequency)
                    };
                })
                .OrderByDescending(x => x.Score)
                .Take(limit)
                .Select(x => x.Row)
                .ToList();
            return Task.FromResult(rows);
        }
    }
}
