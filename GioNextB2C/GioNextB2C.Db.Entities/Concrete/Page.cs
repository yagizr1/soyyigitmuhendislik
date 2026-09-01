using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Page : IEntity
    {
        public int PageID { get; set; }
        public string PageName { get; set; }    // TR (varsayılan)
        public string PageContent { get; set; } // TR (varsayılan)
        public string Slug { get; set; }
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }
        public string CoverImagePath { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedDate { get; set; }

        // Çoklu dil — 7 ek dil için ad ve içerik
        public string PageNameEn { get; set; } public string PageContentEn { get; set; }
        public string PageNameAr { get; set; } public string PageContentAr { get; set; }
        public string PageNameDe { get; set; } public string PageContentDe { get; set; }
        public string PageNameIt { get; set; } public string PageContentIt { get; set; }
        public string PageNameEs { get; set; } public string PageContentEs { get; set; }
        public string PageNameFr { get; set; } public string PageContentFr { get; set; }
        public string PageNameRu { get; set; } public string PageContentRu { get; set; }

        [NotMapped]
        public IFormFile CoverImageFile { get; set; }
    }
}
