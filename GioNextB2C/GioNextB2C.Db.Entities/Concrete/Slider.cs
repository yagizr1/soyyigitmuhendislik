using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Anasayfa hero/banner slider (carousel) öğesi. 8 dil destekli başlık/buton/alt-yazı.
    /// </summary>
    public class Slider : IEntity
    {
        public int SliderId { get; set; }
        public string ImagePath { get; set; }
        public string MobileImagePath { get; set; }
        public string LinkUrl { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidUntil { get; set; }
        public string ThemeName { get; set; }
        public DateTime CreatedAt { get; set; }

        public string TitleTr { get; set; }
        public string TitleEn { get; set; }
        public string TitleAr { get; set; }
        public string TitleDe { get; set; }
        public string TitleFr { get; set; }
        public string TitleRu { get; set; }
        public string TitleEs { get; set; }
        public string TitleIt { get; set; }

        public string SubtitleTr { get; set; }
        public string SubtitleEn { get; set; }
        public string SubtitleAr { get; set; }
        public string SubtitleDe { get; set; }
        public string SubtitleFr { get; set; }
        public string SubtitleRu { get; set; }
        public string SubtitleEs { get; set; }
        public string SubtitleIt { get; set; }

        public string ButtonTextTr { get; set; }
        public string ButtonTextEn { get; set; }
        public string ButtonTextAr { get; set; }
        public string ButtonTextDe { get; set; }
        public string ButtonTextFr { get; set; }
        public string ButtonTextRu { get; set; }
        public string ButtonTextEs { get; set; }
        public string ButtonTextIt { get; set; }

        [NotMapped]
        public IFormFile ImageFile { get; set; }
        [NotMapped]
        public IFormFile MobileImageFile { get; set; }

        [NotMapped]
        public LocalizedString Title => LocalizedString.From(TitleTr, TitleEn, TitleAr, TitleDe, TitleFr, TitleRu, TitleEs, TitleIt);
        [NotMapped]
        public LocalizedString Subtitle => LocalizedString.From(SubtitleTr, SubtitleEn, SubtitleAr, SubtitleDe, SubtitleFr, SubtitleRu, SubtitleEs, SubtitleIt);
        [NotMapped]
        public LocalizedString ButtonText => LocalizedString.From(ButtonTextTr, ButtonTextEn, ButtonTextAr, ButtonTextDe, ButtonTextFr, ButtonTextRu, ButtonTextEs, ButtonTextIt);
    }
}
