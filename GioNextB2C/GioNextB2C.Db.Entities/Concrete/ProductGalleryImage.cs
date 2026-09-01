using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Ürün detay sayfasının zoom/swipe/lightbox galerisi için.
    /// Mevcut ProductImages'dan farklı: zenginleştirilmiş alt-text + sıra; fotoğraf detay slider'ı için.
    /// </summary>
    public class ProductGalleryImage : IEntity
    {
        public int ProductGalleryImageId { get; set; }
        public int ProductId { get; set; }
        public string ImagePath { get; set; }
        public string Alt { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }

        [NotMapped]
        public IFormFile ImageFile { get; set; }
    }
}
