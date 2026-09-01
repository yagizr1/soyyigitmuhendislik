using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace NatraERP.Db.Entities.Concrete
{
    /// <summary>
    /// Natra siparis_h tablosu
    /// </summary>
    public class OrderHEntity
    {
        /// <summary>
        /// EvrakNo
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Tipi
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string Type { get; set; }

        /// <summary>
        /// Seri
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string SerialNumber { get; set; }

        /// <summary>
        /// HesapKodu
        /// </summary>
        public string CustomerCode { get; set; }

        /// <summary>
        /// Hesap Aciklamasi
        /// </summary>
        public string CustomerDescription { get; set; }

        /// <summary>
        /// Durumu
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string Status { get; set; }

        /// <summary>
        /// Aciklama
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// BelgeTuru
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string DocumentType { get; set; }

        /// <summary>
        /// BelgeNo
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string CertificateNo { get; set; }

        /// <summary>
        /// Adres
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// Il
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// Ilce
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// DovizKuru
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal CurrencyRate { get; set; }

        /// <summary>
        /// GenelToplam
        /// </summary>
        public decimal GrandTotal { get; set; }

        /// <summary>
        /// AraToplam
        /// </summary>
        public decimal SubTotal { get; set; }

        /// <summary>
        /// BrutTutar
        /// </summary>
        public decimal GrossAmount { get; set; }

        /// <summary>
        /// KDVToplam
        /// </summary>
        public decimal VATTotal { get; set; }

        /// <summary>
        /// KDV (Dahil-Haric)
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string VATStatus { get; set; }

        /// <summary>
        /// BelgeTarihi
        /// </summary>
        public DateTime DocumentDate { get; set; }

        /// <summary>
        /// VadeTarihi
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime ExpriyDate { get; set; }

        /// <summary>
        /// BelgeSaati
        /// </summary>
        public string DocumentTime { get; set; }

        /// <summary>
        /// YedekParcaToplam
        /// </summary>
        public decimal SparePartsTotal { get; set; }

        /// <summary>
        /// KDVToplamDvz
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal CurrencyVATTotal { get; set; }

        /// <summary>
        /// AraToplamDvz
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal CurrencySubTotal { get; set; }

        /// <summary>
        /// GenelToplamDvz
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal CurrencyGrandTotal { get; set; }

        /// <summary>
        /// BrutTutarDvz
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public decimal CurrencyGrossAmount { get; set; }

        /// <summary>
        /// SiparisHUUID
        /// </summary>
        public string OrderUUID { get; set; }

        /// <summary>
        /// InternetSatis
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string FromOnline { get; set; }

        /// <summary>
        /// TeslimatTarihi
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime DeliveryDate { get; set; }

        /// <summary>
        /// DepoKodu
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string StoreCode { get; set; }

        /// <summary>
        /// TCKN no
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string IdentificationNumber { get; set; }

        /// <summary>
        /// PazarYeriSiparisNo
        /// </summary>
        public string MarketPlaceOrderNo { get; set; }

        /// <summary>
        /// PazarYeriTuru
        /// MarketPlaceType enum sınıfı
        /// </summary>
        public int MarketPlaceType { get; set; }

        /// <summary>
        /// User
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public string UserCode { get; set; }

        /// <summary>
        /// RecDate
        /// </summary>
        [System.Text.Json.Serialization.JsonIgnore]
        public DateTime RecDate { get; set; }
    }
}
