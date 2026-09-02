using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GioNextB2C.Web.Services
{
    /// <summary>
    /// Kimlik doğrulaması olmayan halka açık uçlar için basit bir hız sınırı.
    ///
    /// <c>POST /api/chat/public</c>, <c>/api/ai-vision/*</c> ve <c>/teklif-iste</c> uçlarında
    /// kimlik doğrulama yok — bu bilinçli, müşteri giriş yapmadan da sorabilsin/talep
    /// gönderebilsin diye. Ama sınır da yoktu: bir betik bu uçları döngüye alıp sitenin AI
    /// kotasını tüketebilir ya da teklif tablosunu doldurabilirdi.
    ///
    /// Kayan pencere, bellekte, IP başına. Tek örnekli kurulumda yeterli; süreç yeniden
    /// başlarsa sayaç sıfırlanır. Amaç kötüye kullanımı yavaşlatmak, kusursuz muhasebe değil.
    /// </summary>
    public class RateLimiter
    {
        private readonly ConcurrentDictionary<string, List<DateTime>> _hits = new();
        private DateTime _lastSweep = DateTime.UtcNow;

        /// <summary>
        /// İstek kabul edilsin mi. <paramref name="bucket"/> uç adı ("chat", "vision"),
        /// <paramref name="key"/> genelde istemci IP'si.
        /// </summary>
        public bool Allow(string bucket, string key, int limit, TimeSpan window)
        {
            if (limit <= 0) return true;

            var now = DateTime.UtcNow;
            Sweep(now, window);

            var id = bucket + "|" + (string.IsNullOrWhiteSpace(key) ? "anon" : key);
            var list = _hits.GetOrAdd(id, _ => new List<DateTime>());

            lock (list)
            {
                list.RemoveAll(t => now - t > window);
                if (list.Count >= limit) return false;
                list.Add(now);
                return true;
            }
        }

        /// <summary>Uzun süredir dokunulmamış girdileri ara sıra temizle — sözlük şişmesin.</summary>
        private void Sweep(DateTime now, TimeSpan window)
        {
            if (now - _lastSweep < TimeSpan.FromMinutes(10)) return;
            _lastSweep = now;

            foreach (var kv in _hits.ToArray())
            {
                lock (kv.Value)
                {
                    kv.Value.RemoveAll(t => now - t > window);
                    if (kv.Value.Count == 0) _hits.TryRemove(kv.Key, out _);
                }
            }
        }
    }
}
