using System;
using System.Collections.Generic;
using System.Text;

namespace NatraERP.Db.Entities.Concrete
{
    /// <summary>
    /// Natra siparis_d tablosu
    /// </summary>
    public class OrderDEntity
    {
        /// <summary>
        /// evrakNo
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// kalemTipi
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string StockType { get; set; }

        /// <summary>
        /// hesapKodu
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string CustomerCode { get; set; }

        /// <summary>
        /// stokKodu
        /// </summary>
        public string StockCode { get; set; }

        /// <summary>
        /// stokAciklamasi
        /// </summary>
        public string StockDescription { get; set; }

        /// <summary>
        /// miktar
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// kalan
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal RemainingQuantity { get; set; }

        /// <summary>
        /// birimFiyat
        /// </summary>
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// netBirimFiyat
        /// </summary>
        public decimal NetUnitPrice { get; set; }

        /// <summary>
        /// dovizBirimFiyat
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal CurrencyUnitPrice { get; set; }

        /// <summary>
        /// siparisDurumu
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string OrderStatus { get; set; }

        /// <summary>
        /// carpan
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public int Multiplier { get; set; }

        /// <summary>
        /// DovizKuru
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal CurrencyRate { get; set; }

        /// <summary>
        /// siraNo
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public int QueueNo { get; set; }

        /// <summary>
        /// KDV
        /// </summary>
        public decimal VATRate { get; set; }

        /// <summary>
        /// netTutar
        /// </summary>
        public decimal NetAmount { get; set; }

        /// <summary>
        /// BrutTutar
        /// </summary>
        public decimal GrossAmount { get; set; }

        /// <summary>
        /// BrutTutarDvz
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal CurrencyGrossAmount { get; set; }

        /// <summary>
        /// olcuBirimi
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string MeasurementUnit { get; set; }

        /// <summary>
        /// olcuBirimi1
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string MeasurementUnit1 { get; set; }

        /// <summary>
        /// siparisTipi
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string OrderType { get; set; }

        /// <summary>
        /// recDate
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime RecDate { get; set; }

        /// <summary>
        /// user
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string UserCode { get; set; }

    }
}
