using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models
{
    /// <summary>
    /// Viewlar için sayfalama modeli
    /// </summary>
    public class PaginationModel
    {
        /// <summary>
        /// Toplamn sayfa sayısı
        /// </summary>
        public int TotalPageCount { get; set; }

        /// <summary>
        /// Mevcut sayfa sayısı
        /// </summary>
        public int CurrentPage { get; set; }

        /// <summary>
        /// Toplam kayıt sayısı
        /// </summary>
        public int TotalItemCount { get; set; }

        /// <summary>
        /// Sayfa başına düşen kayıt sayısı
        /// </summary>
        public int ItemsPerPageCount { get; set; }

        /// <summary>
        /// Sonraki sayfa var mı?
        /// </summary>
        public bool HasNextPage { get { return TotalPageCount != 0 && CurrentPage < TotalPageCount; } }

        /// <summary>
        /// Önceki sayfa var mı
        /// </summary>
        public bool HasPreviousPage { get { return TotalPageCount > 1 && CurrentPage > 1; } }

        /// <summary>
        /// Kategori bilgisi
        /// </summary>
        public string CategoryId { get; set; }

        /// <summary>
        /// Kategori
        /// </summary>
        public string CategoryTitle { get; set; }

        /// <summary>
        /// Marka bilgisi
        /// </summary>
        public string Brand { get; set; }

        /// <summary>
        /// Araması yapılan text
        /// </summary>
        public string SearchKeyword { get; set; }

        /// <summary>
        /// Status :(
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// Sıralama sanırım :(
        /// </summary>
        public string Sort { get; set; }
    }
}
