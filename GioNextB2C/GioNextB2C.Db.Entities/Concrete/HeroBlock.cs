using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Anasayfa hero alanı; tema-spesifik olabilir (ThemeName null ise tüm temalar için).
    /// </summary>
    public class HeroBlock : IEntity
    {
        public int HeroBlockId { get; set; }
        public string ThemeName { get; set; }
        public string ImagePath { get; set; }
        public string MobileImagePath { get; set; }
        public string VideoUrl { get; set; }
        public string CtaUrl { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public string HeadlineTr { get; set; }
        public string HeadlineEn { get; set; }
        public string HeadlineAr { get; set; }
        public string HeadlineDe { get; set; }
        public string HeadlineFr { get; set; }
        public string HeadlineRu { get; set; }
        public string HeadlineEs { get; set; }
        public string HeadlineIt { get; set; }

        public string SubHeadlineTr { get; set; }
        public string SubHeadlineEn { get; set; }
        public string SubHeadlineAr { get; set; }
        public string SubHeadlineDe { get; set; }
        public string SubHeadlineFr { get; set; }
        public string SubHeadlineRu { get; set; }
        public string SubHeadlineEs { get; set; }
        public string SubHeadlineIt { get; set; }

        public string CtaTextTr { get; set; }
        public string CtaTextEn { get; set; }
        public string CtaTextAr { get; set; }
        public string CtaTextDe { get; set; }
        public string CtaTextFr { get; set; }
        public string CtaTextRu { get; set; }
        public string CtaTextEs { get; set; }
        public string CtaTextIt { get; set; }

        [NotMapped]
        public IFormFile ImageFile { get; set; }
        [NotMapped]
        public IFormFile MobileImageFile { get; set; }

        [NotMapped]
        public LocalizedString Headline => LocalizedString.From(HeadlineTr, HeadlineEn, HeadlineAr, HeadlineDe, HeadlineFr, HeadlineRu, HeadlineEs, HeadlineIt);
        [NotMapped]
        public LocalizedString SubHeadline => LocalizedString.From(SubHeadlineTr, SubHeadlineEn, SubHeadlineAr, SubHeadlineDe, SubHeadlineFr, SubHeadlineRu, SubHeadlineEs, SubHeadlineIt);
        [NotMapped]
        public LocalizedString CtaText => LocalizedString.From(CtaTextTr, CtaTextEn, CtaTextAr, CtaTextDe, CtaTextFr, CtaTextRu, CtaTextEs, CtaTextIt);
    }
}
