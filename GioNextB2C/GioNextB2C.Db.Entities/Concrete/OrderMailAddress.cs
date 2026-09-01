using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Oluşan siparişlerin mail olarak iletecek adresleri tutar
    /// </summary>
    public class OrderMailAddress : IEntity
    {
        /// <summary>
        /// PK
        /// </summary>
        [Key]
        public int OrderMailId { get; set; }

        /// <summary>
        /// Mail adresi
        /// </summary>
        public string MailAddress { get; set; }

        /// <summary>
        /// Aktif-pasif bilgisi
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Oluşturulma Tarihi
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// Güncellenme Tarihi
        /// </summary>
        public DateTime? ModifyDate { get; set; }
    }
}
