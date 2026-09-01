using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models.Api.Response
{
    /// <summary>
    /// Sipariş bilgisi modeli
    /// </summary>
    public class OrderResponseModel : ResponseBaseModel
    {
        public OrderResponseModel()
        {
            OrderLines = new List<OrderLine>();
        }

        /// <summary>
        /// Sipariş no
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// Sipariş adresi
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Sipariş ili
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Sipariş ilçesi
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// Müşteri no
        /// </summary>
        public int CustomerId { get; set; }

        /// <summary>
        /// Müşteri adı-soyadı
        /// </summary>
        public string CustomerNameSurname { get; set; }

        /// <summary>
        /// Müşteri e-posta adresi
        /// </summary>
        public string EMail { get; set; }

        /// <summary>
        /// TCKN bilgisi
        /// </summary>
        public string TcIdentityNumber { get; set; }

        /// <summary>
        /// Sipariş Tarihi
        /// </summary>
        public DateTime OrderDate { get; set; }

        /// <summary>
        /// Ödeme tipi
        /// </summary>
        public int PaymentType { get; set; }

        /// <summary>
        /// Sipariş kalemleri
        /// </summary>
        public List<OrderLine> OrderLines { get; set; }
    }

    /// <summary>
    /// Sipariş kalemleri
    /// </summary>
    public class OrderLine
    {
        /// <summary>
        /// Barkod bilgisi
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// Stok bilgisi
        /// </summary>
        public string StockCode { get; set; }

        /// <summary>
        /// Mikar
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Fiyat
        /// </summary>
        public decimal Price { get; set; }
    }
}
