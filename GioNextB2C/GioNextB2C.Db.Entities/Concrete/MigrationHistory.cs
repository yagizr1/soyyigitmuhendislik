using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Migration bilgilerinin tutulduğu tablo
    /// </summary>
    public class MigrationHistory : IEntity
    {
        public MigrationHistory()
        {
            CreateDate = DateTime.Now;
        }

        /// <summary>
        /// Migration adı unique
        /// </summary>
        [Key]
        public string MigrationName { get; set; }

        /// <summary>
        /// Migration execute zaman bilgisi
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// Migration çalışma durumu (true= başarılı, false=başarısız)
        /// </summary>
        public bool IsExecuted { get; set; }

        /// <summary>
        /// Migration eğer başarısız oldu ise hata sebebi
        /// </summary>
        public string ErrorMessage { get; set; }
    }
}
