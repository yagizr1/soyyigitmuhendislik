using System;
using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Üst menüdeki kategori panelinin (mega menü) tek veri kaynağı.
    ///
    /// Neden ortak: Frues teması kendi panelini, eski temalar ise
    /// <c>CategoryList</c> bileşenindeki hazır megamenu'yü çiziyor. Sorgu iki yere
    /// kopyalanırsa iki temada farklı kategoriler görünür.
    ///
    /// Kural: yalnızca <b>B2C kanalında ürünü olan</b> kategoriler listelenir. Boş bir
    /// kategoriye tıklayan müşteri "ürün bulunamadı" sayfasıyla karşılaşmasın diye.
    /// </summary>
    public static class MenuCategories
    {
        /// <summary>Menüde gösterilecek bir ana kategori ve (varsa) alt kategorileri.</summary>
        public sealed class Node
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string ImagePath { get; set; }
            public string Url { get; set; }
            public List<Node> Children { get; set; } = new();
        }

        // Uzak MySQL'e her sayfa çiziminde ürün sayımı sorgusu göndermemek için,
        // ThemeHelper'daki desenle aynı kısa ömürlü önbellek.
        private static IReadOnlyList<Node> _cache;
        private static DateTime _cacheUntil = DateTime.MinValue;
        private static readonly object _lock = new object();
        private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

        /// <summary>Ürün ya da kategori düzenlendiğinde menüyü tazelemek için.</summary>
        public static void InvalidateCache()
        {
            lock (_lock) { _cache = null; _cacheUntil = DateTime.MinValue; }
        }

        /// <summary>
        /// Menü kategorileri. Uygun kategori yoksa boş liste döner — çağıran o durumda
        /// paneli hiç çizmemeli, "Ürünler" düz bağlantı olarak kalmalı.
        /// </summary>
        public static IReadOnlyList<Node> Get(NatraDbContext db)
        {
            lock (_lock)
            {
                if (_cache != null && DateTime.UtcNow < _cacheUntil) return _cache;
            }

            List<Node> result;
            try
            {
                // ShowOnB2C süzgeci NatraDbContext'teki global query filter'dan otomatik geliyor.
                var all = db.Categories
                    .Where(c => c.Pr_parent == 0 || c.Pr_parent == null)
                    .OrderBy(c => c.Sira)
                    .ToList();

                // Bir kategoriye ürün dört ayrı sütundan bağlanabiliyor; yalnız AnaID'ye
                // bakmak kategorileri haksız yere boş gösterir (HomeController'daki süzgeç de böyle).
                // SelectMany SQL'e çevrilemediği için dört sütun projeksiyonla çekilip
                // bellekte düzleştiriliyor; satır başına yalnız dört int taşınır.
                var doluIdler = db.Products
                    .Where(p => p.B2C)
                    .Select(p => new { p.AnaID, p.AnaID2, p.AnaID3, p.AnaID4 })
                    .ToList()
                    .SelectMany(x => new[] { x.AnaID, x.AnaID2, x.AnaID3, x.AnaID4 })
                    .Where(id => id.HasValue)
                    .Select(id => id.Value)
                    .ToHashSet();

                var uygun = all.Where(c => doluIdler.Contains(c.ID)).ToList();

                // Alt kategoriler: bugün veride hiç yok (Pr_parent tüm satırlarda 0), ama
                // eklendiğinde panel kendiliğinden göstersin.
                var altlar = db.Categories
                    .Where(c => c.Pr_parent != null && c.Pr_parent != 0)
                    .OrderBy(c => c.Sira)
                    .ToList();

                result = uygun.Select(c => new Node
                {
                    Id = c.ID,
                    Name = c.Pr_name,
                    ImagePath = c.ImagePath,
                    Url = "/urunler?subcat=" + c.ID,
                    Children = altlar
                        .Where(a => a.Pr_parent == c.ID && doluIdler.Contains(a.ID))
                        .Select(a => new Node
                        {
                            Id = a.ID,
                            Name = a.Pr_name,
                            ImagePath = a.ImagePath,
                            Url = "/urunler?subcat=" + a.ID
                        })
                        .ToList()
                }).ToList();
            }
            catch
            {
                // Menü yüzünden sayfa patlamasın; panel çizilmez, düz bağlantı kalır.
                lock (_lock) { return _cache ?? new List<Node>(); }
            }

            lock (_lock)
            {
                _cache = result;
                _cacheUntil = DateTime.UtcNow.Add(CacheTtl);
                return _cache;
            }
        }

        /// <summary>Ayara göre kategori paneli açık mı. Boş ayar "açık" demektir.</summary>
        public static bool IsEnabled(Settings settings)
        {
            var raw = settings?.CategoryMegaMenu;
            if (string.IsNullOrWhiteSpace(raw)) return true;
            return !string.Equals(raw.Trim(), "off", StringComparison.OrdinalIgnoreCase);
        }
    }
}
