using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Faz 9 — Ürün koleksiyonu (sezon/tema bazlı gruplama).
    /// Kategori'den farklı: koleksiyon sezonsal/pazarlama amaçlıdır.
    /// </summary>
    public class Collection : IEntity
    {
        public int CollectionId { get; set; }
        public string Code { get; set; }
        public string Slug { get; set; }
        public string CoverImagePath { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }

        // 8 dilli ad
        public string NameTr { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string NameDe { get; set; }
        public string NameFr { get; set; }
        public string NameRu { get; set; }
        public string NameEs { get; set; }
        public string NameIt { get; set; }

        // 8 dilli açıklama
        public string DescriptionTr { get; set; }
        public string DescriptionEn { get; set; }
        public string DescriptionAr { get; set; }
        public string DescriptionDe { get; set; }
        public string DescriptionFr { get; set; }
        public string DescriptionRu { get; set; }
        public string DescriptionEs { get; set; }
        public string DescriptionIt { get; set; }

        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }

        [NotMapped]
        public IFormFile CoverImageFile { get; set; }
        [NotMapped]
        public LocalizedString Name => LocalizedString.From(NameTr, NameEn, NameAr, NameDe, NameFr, NameRu, NameEs, NameIt);
        [NotMapped]
        public LocalizedString Description => LocalizedString.From(DescriptionTr, DescriptionEn, DescriptionAr, DescriptionDe, DescriptionFr, DescriptionRu, DescriptionEs, DescriptionIt);
    }

    /// <summary>
    /// Faz 9 — Ürün ↔ Koleksiyon many-to-many (bir ürün birden çok koleksiyonda olabilir).
    /// </summary>
    public class ProductCollection : IEntity
    {
        public int ProductCollectionId { get; set; }
        public int ProductId { get; set; }
        public int CollectionId { get; set; }
        public int SortOrder { get; set; }
    }
}
