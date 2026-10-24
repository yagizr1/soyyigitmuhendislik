using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Banner : IEntity
    {
        public int BannerID { get; set; }
        public string BannerTitle { get; set; }
        public string BannerUrl { get; set; }
        public int? BannerType { get; set; }
        public string BannerPath { get; set; }
        public string MobileImagePath { get; set; }
        public string ButtonText { get; set; }
        public bool IsActive { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string ThemeName { get; set; }
        public int? Position { get; set; }
        [NotMapped]
        public IFormFile BannerPathFile { get; set; }
        [NotMapped]
        public IFormFile MobileImageFile { get; set; }
    }
}
