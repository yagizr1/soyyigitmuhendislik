using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Gönderilen maillerin tutulduğu tablo
    /// </summary>
    public class MailLog : IEntity
    {
        public MailLog()
        {
            CreateDate = DateTime.Now;
        }

        /// <summary>
        /// PK
        /// </summary>
        [Key]
        public int MailLogId { get; set; }

        /// <summary>
        /// Gönderen bilgisi
        /// </summary>
        public string From { get; set; }

        /// <summary>
        /// Alıcı bilgisi
        /// </summary>
        public string To { get; set; }

        /// <summary>
        /// Mail başlığı
        /// </summary>
        public string Subject { get; set; }

        /// <summary>
        /// Mail gövdesi
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// Oluşturulma Zamanı
        /// </summary>
        public DateTime CreateDate { get; set; }
    }
}
