using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Services.Ai
{
    /// <summary>
    /// Faz 7.D — Semantic search:
    /// - Ürün için kombine metni (stok kodu + açıklama + kategori + marka) embed et, ProductEmbedding'e yaz
    /// - Sorgu metnini embed et, cosine similarity ile en yakın N ürünü dön
    /// </summary>
    public interface ISemanticSearchService
    {
        Task<int> EmbedNewOrChangedProductsAsync(int batchSize = 50);
        Task<List<SemanticHit>> SearchAsync(string query, int topN = 12);
    }

    public class SemanticHit
    {
        public int ProductId { get; set; }
        public double Score { get; set; }
    }

    public class SemanticSearchService : ISemanticSearchService
    {
        private readonly IAiRouter _ai;
        private readonly NatraDbContext _db;

        public SemanticSearchService(IAiRouter ai, NatraDbContext db) { _ai = ai; _db = db; }

        public async Task<int> EmbedNewOrChangedProductsAsync(int batchSize = 50)
        {
            if (!_ai.IsEmbedReady()) return 0;

            // ProductEmbedding'i olmayan veya stale (mrecdate > GeneratedAt) ürünleri al
            var existing = _db.ProductEmbedding.Select(e => new { e.ProductId, e.GeneratedAt }).ToDictionary(e => e.ProductId, e => e.GeneratedAt);
            var candidates = _db.Products.Where(p => p.B2C).OrderByDescending(p => p.mrecdate).Take(batchSize * 4).ToList();

            int processed = 0;
            foreach (var p in candidates)
            {
                if (processed >= batchSize) break;
                if (existing.TryGetValue(p.ID, out var gen) && (p.mrecdate ?? p.recdate) <= gen)
                    continue; // up to date

                var text = BuildProductText(p);
                var vec = await _ai.EmbedAsync(text);
                if (vec == null || vec.Length == 0) continue;

                var json = JsonSerializer.Serialize(vec);

                var existingRow = _db.ProductEmbedding.FirstOrDefault(e => e.ProductId == p.ID);
                if (existingRow != null)
                {
                    existingRow.EmbeddingVector = json;
                    existingRow.SourceText = text;
                    existingRow.GeneratedAt = DateTime.Now;
                    existingRow.Dimensions = vec.Length;
                    existingRow.Model = "text-embedding-3-small";
                }
                else
                {
                    _db.ProductEmbedding.Add(new ProductEmbedding
                    {
                        ProductId = p.ID,
                        EmbeddingVector = json,
                        SourceText = text,
                        Model = "text-embedding-3-small",
                        Dimensions = vec.Length,
                        GeneratedAt = DateTime.Now
                    });
                }
                processed++;
            }
            try { await _db.SaveChangesAsync(); } catch { }
            return processed;
        }

        public async Task<List<SemanticHit>> SearchAsync(string query, int topN = 12)
        {
            var hits = new List<SemanticHit>();
            if (string.IsNullOrWhiteSpace(query) || !_ai.IsEmbedReady()) return hits;

            var qvec = await _ai.EmbedAsync(query);
            if (qvec == null) return hits;

            // Tüm embedding'leri bellek üzerinde puanla (max 5000 ürün için OK; daha büyük için faiss/pgvector gerekir)
            var rows = _db.ProductEmbedding.Take(5000).Select(e => new { e.ProductId, e.EmbeddingVector }).ToList();
            foreach (var r in rows)
            {
                try
                {
                    var v = JsonSerializer.Deserialize<float[]>(r.EmbeddingVector);
                    if (v == null || v.Length != qvec.Length) continue;
                    var score = CosineSimilarity(qvec, v);
                    hits.Add(new SemanticHit { ProductId = r.ProductId, Score = score });
                }
                catch { /* corrupted vector — skip */ }
            }
            return hits.OrderByDescending(h => h.Score).Take(topN).ToList();
        }

        private static string BuildProductText(Products p)
        {
            return $"{p.stokKodu} {p.stokAciklamasi} {p.marka} {p.KategoriAdi} {p.KategoriAdi2} {p.urunCinsi} {p.Aciklama}";
        }

        private static double CosineSimilarity(float[] a, float[] b)
        {
            double dot = 0, normA = 0, normB = 0;
            for (int i = 0; i < a.Length; i++)
            {
                dot += a[i] * b[i];
                normA += a[i] * a[i];
                normB += b[i] * b[i];
            }
            if (normA == 0 || normB == 0) return 0;
            return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
        }
    }
}
