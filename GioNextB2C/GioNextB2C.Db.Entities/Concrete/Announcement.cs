using GioNextB2C.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Site geneli duyuru. AnnouncementType: 0=Info, 1=Warning, 2=Promo.
    /// DisplayLocation: 0=TopBar, 1=Modal, 2=Inline.
    /// </summary>
    public class Announcement : IEntity
    {
        public int AnnouncementId { get; set; }
        public int AnnouncementType { get; set; }
        public int DisplayLocation { get; set; }
        public string LinkUrl { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }

        public string TitleTr { get; set; }
        public string TitleEn { get; set; }
        public string TitleAr { get; set; }
        public string TitleDe { get; set; }
        public string TitleFr { get; set; }
        public string TitleRu { get; set; }
        public string TitleEs { get; set; }
        public string TitleIt { get; set; }

        public string BodyTr { get; set; }
        public string BodyEn { get; set; }
        public string BodyAr { get; set; }
        public string BodyDe { get; set; }
        public string BodyFr { get; set; }
        public string BodyRu { get; set; }
        public string BodyEs { get; set; }
        public string BodyIt { get; set; }

        [NotMapped]
        public LocalizedString Title => LocalizedString.From(TitleTr, TitleEn, TitleAr, TitleDe, TitleFr, TitleRu, TitleEs, TitleIt);
        [NotMapped]
        public LocalizedString Body => LocalizedString.From(BodyTr, BodyEn, BodyAr, BodyDe, BodyFr, BodyRu, BodyEs, BodyIt);
    }
}
