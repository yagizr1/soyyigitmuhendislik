using System;
using System.Collections.Generic;
using System.Text;

namespace NatraERP.Db.Entities.Concrete
{
    /// <summary>
    /// Stok tablosu
    /// </summary>
    public class StockEntity
    {
        /// <summary>
        /// Stok kodu
        /// </summary>
        public string StockCode { get; set; }

        /// <summary>
        /// Stok açıklaması
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Stok uuid bilgisi
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// Satış KDV oranı
        /// </summary>
        public decimal SalesVATRate { get; set; }

        ///// <summary>
        ///// Resim durumu
        ///// </summary>
        //public bool HasImage { get; set; }

        ///// <summary>
        ///// Resim dosyasının base64 hali
        ///// </summary>
        //public string ImageBase64 { get; set; }

        ///// <summary>
        ///// Resim dosyasının url bilgisi
        ///// </summary>
        //public string ImageUrl { get; set; }

        /// <summary>
        /// Bakiye bilgisi
        /// </summary>
        public int Balance { get; set; }

        /// <summary>
        /// Satış fiyatı
        /// </summary>
        public decimal SalesPrice { get; set; }

        /// <summary>
        /// Barkod
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// ölçü birimi
        /// </summary>
        public string MeasurementUnit { get; set; }
    }
}
