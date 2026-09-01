using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// AI'ın ürettiği taslak içerikler (ürün açıklaması, blog özeti, çeviri vs.).
    /// EntityType: "Product", "BlogPost", "Page", "Slider", "Announcement".
    /// </summary>
    public class AiContentSuggestion : IEntity
    {
        public int AiContentSuggestionId { get; set; }
        public string EntityType { get; set; }
        public int EntityId { get; set; }
        public string Field { get; set; }
        public string SourceLanguage { get; set; }
        public string TargetLanguage { get; set; }
        public string Suggestion { get; set; }
        public string Prompt { get; set; }
        public string Model { get; set; }
        public bool IsAccepted { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? CreatedByUserId { get; set; }
    }
}
