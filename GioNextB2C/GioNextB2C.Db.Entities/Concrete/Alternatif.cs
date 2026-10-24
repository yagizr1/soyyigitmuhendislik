using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Core.Entities;
using Newtonsoft.Json;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Alternatif : IEntity
    {
        [JsonProperty("Id")]
        public int ID { get; set; }
        [JsonProperty("StockCode")]
        public string StokKodu { get; set; }
        [JsonProperty("TechnicalType")]
        public string TeknikTip { get; set; }
        [JsonProperty("SpecialCode1")]
        public string OzelKod1 { get; set; }
        [JsonProperty("SpecialCode2")]
        public string OzelKod2 { get; set; }
        [JsonProperty("CaseType")]
        public string KasaTipi { get; set; }
        [JsonProperty("Type")]
        public int? Tipi { get; set; }
        [JsonProperty("Brand")]
        public string Marka { get; set; }
        [JsonProperty("Model")]
        public string Model { get; set; }
        [JsonProperty("UUID")]
        public string UUID { get; set; }
        [JsonProperty("FirstYear")]
        public string IlkYil { get; set; }
        [JsonProperty("LastYear")]
        public string SonYil { get; set; }
        [JsonProperty("OEMNoDescription")]
        public string OEMNoAciklama { get; set; }
        [JsonProperty("OEMNo")]
        public string OEMNo { get; set; }
        [JsonProperty("HorsePower")]
        public string BeygirGucu { get; set; }
        [JsonProperty("Case")]
        public string Kasa { get; set; }
        [JsonProperty("Fuel")]
        public string Yakit { get; set; }
        [JsonProperty("EngineCapacity")]
        public string MotorHacmi { get; set; }
        [JsonProperty("Gear")]
        public string Vites { get; set; }
        [JsonProperty("AlternativeStockCode")]
        public string AlternatifStokKodu { get; set; }
    }
}
