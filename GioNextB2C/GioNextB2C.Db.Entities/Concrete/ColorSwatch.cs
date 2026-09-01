using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Faz 9 — Renk paleti grubu (örn. "Klasik Tonlar", "RAL Endüstriyel").
    /// </summary>
    public class ColorSwatchGroup : IEntity
    {
        public int ColorSwatchGroupId { get; set; }
        public string Code { get; set; }
        public string NameTr { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string NameDe { get; set; }
        public string NameFr { get; set; }
        public string NameRu { get; set; }
        public string NameEs { get; set; }
        public string NameIt { get; set; }

        /// <summary>Metal, Ahsap, Doseme — GioWeb pattern</summary>
        public string MaterialType { get; set; }

        /// <summary>SuniDeri, DosemelikKumas vs. (nullable)</summary>
        public string SubType { get; set; }

        /// <summary>Grup kapak görseli</summary>
        public string ImageUrl { get; set; }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        [NotMapped]
        public LocalizedString Name => LocalizedString.From(NameTr, NameEn, NameAr, NameDe, NameFr, NameRu, NameEs, NameIt);
    }

    /// <summary>
    /// Faz 9 — Renk paleti öğesi. ProductVariant.ColorSwatchId bu tabloya FK.
    /// </summary>
    public class ColorSwatch : IEntity
    {
        public int ColorSwatchId { get; set; }
        public int? ColorSwatchGroupId { get; set; }

        public string Code { get; set; }              // RAL 9016, PMS 286C, vs.
        public string HexValue { get; set; }           // #FFFFFF
        public string ImagePath { get; set; }          // Doku/numune resmi
        public string Description { get; set; }

        // 8 dilli ad
        public string NameTr { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string NameDe { get; set; }
        public string NameFr { get; set; }
        public string NameRu { get; set; }
        public string NameEs { get; set; }
        public string NameIt { get; set; }

        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }

        [NotMapped]
        public IFormFile ImageFile { get; set; }
        [NotMapped]
        public LocalizedString Name => LocalizedString.From(NameTr, NameEn, NameAr, NameDe, NameFr, NameRu, NameEs, NameIt);
    }
}
