using System;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public class CustomerSegmentJobService : ICustomerSegmentJobService
    {
        public async Task<(bool ok, int count, string msg)> RecomputeAllAsync()
        {
            try
            {
                using var db = new NatraDbContext();
                var today = DateTime.Today;
                var orders = db.Order.OrderByDescending(o => o.AddedDate).Take(100000).ToList();

                var stats = orders.GroupBy(o => o.UserID).Select(g => new
                {
                    UserId = g.Key,
                    Recency = (int)(today - g.Max(o => o.AddedDate)).TotalDays,
                    Frequency = g.Count(),
                    Monetary = g.Sum(o => o.Price * o.Quantiy)
                }).ToList();

                if (!stats.Any()) return (true, 0, "Sipariş verisi yok");

                // NTILE 5 quintile (R: küçük=iyi, F/M: büyük=iyi)
                var rSorted = stats.OrderBy(s => s.Recency).ToList();    // küçük → iyi
                var fSorted = stats.OrderByDescending(s => s.Frequency).ToList();
                var mSorted = stats.OrderByDescending(s => s.Monetary).ToList();
                int n = stats.Count;
                int q = Math.Max(1, n / 5);

                byte ScoreOf(int rank) => (byte)Math.Min(5, Math.Max(1, 5 - rank / q));

                // Mevcut CustomerSegment kayıtlarını sil ve yeniden oluştur
                var existing = db.CustomerSegment.ToList();
                db.CustomerSegment.RemoveRange(existing);

                foreach (var s in stats)
                {
                    var rRank = rSorted.IndexOf(rSorted.First(x => x.UserId == s.UserId));
                    var fRank = fSorted.IndexOf(fSorted.First(x => x.UserId == s.UserId));
                    var mRank = mSorted.IndexOf(mSorted.First(x => x.UserId == s.UserId));
                    byte r = ScoreOf(rRank);
                    byte f = ScoreOf(fRank);
                    byte m = ScoreOf(mRank);
                    string segment = ClassifySegment(r, f, m);

                    db.CustomerSegment.Add(new CustomerSegment
                    {
                        UserId = s.UserId,
                        RecencyDays = s.Recency,
                        FrequencyCount = s.Frequency,
                        MonetaryAmount = s.Monetary,
                        RScore = r, FScore = f, MScore = m,
                        Segment = segment,
                        ComputedAt = DateTime.Now
                    });
                }

                await db.SaveChangesAsync();
                return (true, stats.Count, $"{stats.Count} müşteri segmente edildi");
            }
            catch (Exception ex)
            {
                return (false, 0, ex.Message);
            }
        }

        private static string ClassifySegment(byte r, byte f, byte m)
        {
            if (r >= 4 && f >= 4 && m >= 4) return "Champions";
            if (r >= 3 && f >= 3 && m >= 3) return "Loyal";
            if (r >= 4 && f <= 2) return "Potential";
            if (r <= 2 && f >= 3) return "AtRisk";
            if (r <= 2 && f <= 2) return "Lost";
            return "Regular";
        }
    }
}
