using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class SearchKeywordMap : IEntity
    {
        /// <summary>
        /// Araması yapılacak orjinal kelime
        /// </summary>
        [Key]
        public string SearchKeywordKey { get; set; }

        /// <summary>
        /// Eşleştirilen kelime
        /// </summary>
        [Key]
        public string SearchKeywordValue { get; set; }

        /// <summary>
        /// Kayıt aktiflik durumu
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Kayıt oluşturulma tarihi
        /// </summary>
        public DateTime RecDate { get; set; }

        /// <summary>
        /// Kayıt güncellenme tarihi
        /// </summary>
        public DateTime? MRecDate { get; set; }
    }
}
