using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Semantic search için ürün vektör temsili. EmbeddingVector JSON dizi
    /// (örn. [0.034, -0.121, 0.555, ...]) — varbinary alternatif gelecekte.
    /// Model: "text-embedding-3-small", "text-embedding-3-large", "groq-..." vs.
    /// </summary>
    public class ProductEmbedding : IEntity
    {
        public int ProductEmbeddingId { get; set; }
        public int ProductId { get; set; }
        public string EmbeddingVector { get; set; }
        public string Model { get; set; }
        public int Dimensions { get; set; }
        public string SourceText { get; set; }
        public DateTime GeneratedAt { get; set; }
    }
}
