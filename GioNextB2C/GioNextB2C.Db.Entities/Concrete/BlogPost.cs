using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class BlogPost : IEntity
    {
        public int BlogPostId { get; set; }
        public string Slug { get; set; }
        public string CoverImagePath { get; set; }
        public int? AuthorUserId { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? PublishedDate { get; set; }
        public bool IsPublished { get; set; }
        public int ViewCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string TitleTr { get; set; }
        public string TitleEn { get; set; }
        public string TitleAr { get; set; }
        public string TitleDe { get; set; }
        public string TitleFr { get; set; }
        public string TitleRu { get; set; }
        public string TitleEs { get; set; }
        public string TitleIt { get; set; }

        public string ExcerptTr { get; set; }
        public string ExcerptEn { get; set; }
        public string ExcerptAr { get; set; }
        public string ExcerptDe { get; set; }
        public string ExcerptFr { get; set; }
        public string ExcerptRu { get; set; }
        public string ExcerptEs { get; set; }
        public string ExcerptIt { get; set; }

        public string BodyTr { get; set; }
        public string BodyEn { get; set; }
        public string BodyAr { get; set; }
        public string BodyDe { get; set; }
        public string BodyFr { get; set; }
        public string BodyRu { get; set; }
        public string BodyEs { get; set; }
        public string BodyIt { get; set; }

        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }

        [NotMapped]
        public IFormFile CoverImageFile { get; set; }

        [NotMapped]
        public LocalizedString Title => LocalizedString.From(TitleTr, TitleEn, TitleAr, TitleDe, TitleFr, TitleRu, TitleEs, TitleIt);
        [NotMapped]
        public LocalizedString Excerpt => LocalizedString.From(ExcerptTr, ExcerptEn, ExcerptAr, ExcerptDe, ExcerptFr, ExcerptRu, ExcerptEs, ExcerptIt);
        [NotMapped]
        public LocalizedString Body => LocalizedString.From(BodyTr, BodyEn, BodyAr, BodyDe, BodyFr, BodyRu, BodyEs, BodyIt);

        [NotMapped]
        public List<BlogTag> Tags { get; set; }
    }
}
