using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Bir tema = renk paleti + tipografi + bileşen davranışı paketi.
    /// Settings.ActiveThemeProfileId ile aktif tema seçilir; her tema kendi
    /// View dosyasını (Views/Home/<Code>.cshtml) ve wwwroot/themes/<Code>/ asset'ini kullanır.
    /// </summary>
    public class ThemeProfile : IEntity
    {
        public int ThemeProfileId { get; set; }
        public string Code { get; set; }
        public string DisplayName { get; set; }
        public string PrimaryColor { get; set; }
        public string SecondaryColor { get; set; }
        public string AccentColor { get; set; }
        public string TextColor { get; set; }
        public string BackgroundColor { get; set; }
        public string FontFamily { get; set; }
        public string ButtonStyle { get; set; }
        public string HeaderStyle { get; set; }
        public string FooterStyle { get; set; }
        public bool IsDark { get; set; }
        public string ThumbnailPath { get; set; }
        public bool IsActive { get; set; }
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        [NotMapped]
        public IFormFile ThumbnailFile { get; set; }
    }
}
