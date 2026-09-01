using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// İnteraktif lookbook — büyük görsel üzerinde ürün spotları. LookbookItem ile ürünler
    /// X/Y koordinatlı yerleştirilir (frontend'de hover ile ürün kartı açılır).
    /// </summary>
    public class Lookbook : IEntity
    {
        public int LookbookId { get; set; }
        public string CoverImagePath { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }

        public string NameTr { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string NameDe { get; set; }
        public string NameFr { get; set; }
        public string NameRu { get; set; }
        public string NameEs { get; set; }
        public string NameIt { get; set; }

        [NotMapped]
        public IFormFile CoverImageFile { get; set; }

        [NotMapped]
        public List<LookbookItem> Items { get; set; }

        [NotMapped]
        public LocalizedString Name => LocalizedString.From(NameTr, NameEn, NameAr, NameDe, NameFr, NameRu, NameEs, NameIt);
    }

    public class LookbookItem : IEntity
    {
        public int LookbookItemId { get; set; }
        public int LookbookId { get; set; }
        public int ProductId { get; set; }
        public decimal PositionX { get; set; }
        public decimal PositionY { get; set; }
        public int SortOrder { get; set; }

        public string CaptionTr { get; set; }
        public string CaptionEn { get; set; }
        public string CaptionAr { get; set; }
        public string CaptionDe { get; set; }
        public string CaptionFr { get; set; }
        public string CaptionRu { get; set; }
        public string CaptionEs { get; set; }
        public string CaptionIt { get; set; }

        [NotMapped]
        public LocalizedString Caption => LocalizedString.From(CaptionTr, CaptionEn, CaptionAr, CaptionDe, CaptionFr, CaptionRu, CaptionEs, CaptionIt);
    }
}
