using NatraERP.Core.Models.DTO;
using NatraERP.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace NatraERP.Core.Models.Request
{
    /// <summary>
    /// Şipariş ekleme sınıfı
    /// </summary>
    public class OrderRequest : OrderDTO
    {
        /// <summary>
        /// Müşteri eposta adresi
        /// </summary>
        public string CustomerEmail { get; set; }

        /// <summary>
        /// Müşteri telefon numarası
        /// </summary>
        public string CustomerPhoneNumber { get; set; }

        /// <summary>
        /// Müşteri adı
        /// </summary>
        public string CustomerName { get; set; }

        /// <summary>
        /// Müşteri soyadı
        /// </summary>
        public string CustomerSurname { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public OrderRequest()
        {
            OrderDetailList = new List<OrderDetailDTO>();
        }

        /// <summary>
        /// Sipariş kalemleri
        /// </summary>
        public List<OrderDetailDTO> OrderDetailList { get; set; }
    }
}
