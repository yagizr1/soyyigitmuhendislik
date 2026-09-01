using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public class TargetService : ITargetService
    {
        public Task<List<SalesTarget>> GetTargetsAsync(int year, int? month = null)
        {
            using var db = new NatraDbContext();
            var q = db.SalesTarget.Where(t => t.Year == year);
            if (month.HasValue) q = q.Where(t => t.Month == month.Value);
            return Task.FromResult(q.OrderBy(t => t.Month).ThenBy(t => t.Scope).ToList());
        }

        public async Task<(bool ok, string msg, int id)> UpsertAsync(SalesTarget target)
        {
            if (target == null) return (false, "Hedef boş", 0);
            if (target.Year < 2020 || target.Month < 1 || target.Month > 12) return (false, "Yıl/ay geçersiz", 0);
            if (string.IsNullOrEmpty(target.Scope)) return (false, "Kapsam zorunlu", 0);
            if (string.IsNullOrEmpty(target.TargetType)) return (false, "Tip zorunlu", 0);
            if (target.TargetAmount <= 0) return (false, "Tutar > 0 olmalı", 0);

            using var db = new NatraDbContext();
            if (target.Id > 0)
            {
                var existing = await db.SalesTarget.FindAsync(target.Id);
                if (existing == null) return (false, "Hedef bulunamadı", 0);
                existing.Year = target.Year;
                existing.Month = target.Month;
                existing.Scope = target.Scope;
                existing.ScopeRef = target.ScopeRef;
                existing.TargetType = target.TargetType;
                existing.TargetAmount = target.TargetAmount;
                existing.Notes = target.Notes;
                await db.SaveChangesAsync();
                return (true, "OK", existing.Id);
            }
            else
            {
                target.CreatedAt = DateTime.Now;
                db.SalesTarget.Add(target);
                await db.SaveChangesAsync();
                return (true, "OK", target.Id);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var db = new NatraDbContext();
            var t = await db.SalesTarget.FindAsync(id);
            if (t == null) return false;
            db.SalesTarget.Remove(t);
            await db.SaveChangesAsync();
            return true;
        }

        public async Task<List<TargetVsActualRow>> GetTargetVsActualAsync(int year, int month)
        {
            using var db = new NatraDbContext();
            var targets = await GetTargetsAsync(year, month);
            var monthStart = new DateTime(year, month, 1);
            var monthEnd = monthStart.AddMonths(1);

            var orders = db.Order.Where(o => o.AddedDate >= monthStart && o.AddedDate < monthEnd).ToList();
            var products = db.Products.Select(p => new { p.ID, p.KategoriAdi, p.marka, p.KategoriID }).ToList();
            var users = db.User.Where(u =>
                u.AddedDate != null).ToList();

            var rows = new List<TargetVsActualRow>();
            foreach (var t in targets)
            {
                decimal actual = 0;
                var scoped = orders.AsEnumerable();
                if (t.Scope == "Category" && !string.IsNullOrEmpty(t.ScopeRef))
                {
                    scoped = scoped.Join(products, o => o.ProductID, p => p.ID, (o, p) => new { o, p })
                        .Where(x => x.p.KategoriID?.ToString() == t.ScopeRef || x.p.KategoriAdi == t.ScopeRef)
                        .Select(x => x.o);
                }
                else if (t.Scope == "Brand" && !string.IsNullOrEmpty(t.ScopeRef))
                {
                    scoped = scoped.Join(products, o => o.ProductID, p => p.ID, (o, p) => new { o, p })
                        .Where(x => x.p.marka == t.ScopeRef)
                        .Select(x => x.o);
                }

                var scopedList = scoped.ToList();
                actual = t.TargetType switch
                {
                    "OrderCount" => scopedList.Count,
                    "AvgBasket" => scopedList.Any() ? scopedList.Average(o => o.Price * o.Quantiy) : 0,
                    "NewCustomer" => users.Count(u =>
                    {
                        if (string.IsNullOrEmpty(u.AddedDate)) return false;
                        return DateTime.TryParse(u.AddedDate, out var d) && d >= monthStart && d < monthEnd;
                    }),
                    _ => scopedList.Sum(o => o.Price * o.Quantiy)
                };

                var pct = t.TargetAmount > 0 ? (double)(actual / t.TargetAmount) * 100 : 0;
                var status = pct >= 100 ? "green" : (pct >= 70 ? "yellow" : "red");
                rows.Add(new TargetVsActualRow
                {
                    TargetId = t.Id,
                    Scope = t.Scope,
                    ScopeLabel = string.IsNullOrEmpty(t.ScopeRef) ? t.Scope : $"{t.Scope}: {t.ScopeRef}",
                    TargetType = t.TargetType,
                    TargetAmount = t.TargetAmount,
                    ActualAmount = actual,
                    AchievementPct = Math.Round(pct, 1),
                    Status = status
                });
            }
            return rows;
        }
    }
}
