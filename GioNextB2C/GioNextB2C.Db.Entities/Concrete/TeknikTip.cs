using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Core.Entities;
using Newtonsoft.Json;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class TeknikTip : IEntity
    {
        public int ID { get; set; }
        [JsonProperty("TechnicalTypeCode")]
        public string TeknikTipKodu { get; set; }
        [JsonProperty("BrandCode")]
        public string MarkaKodu { get; set; }
        [JsonProperty("ModelCode")]
        public string ModelKodu { get; set; }
        public string Aciklama { get; set; }
        public string OturumUUID { get; set; }
        public string MUSER { get; set; }
        public string RECDATE { get; set; }
        public string MRECDATE { get; set; }
        [JsonProperty("FirstYear")]
        public int? IlkYil { get; set; }
        [JsonProperty("LastYear")]
        public int? SonYil { get; set; }
        [JsonProperty("HorsePower")]
        public int? BeygirGucu { get; set; }
        [JsonProperty("CaseType")]
        public string KasaTipi { get; set; }
        public int Kapi { get; set; }
        [JsonProperty("Fuel")]
        public string Yakit { get; set; }
        [JsonProperty("EngineCapacity")]
        public string MotorHacmi { get; set; }
        [JsonProperty("Gear")]
        public string Vites { get; set; }
        [JsonProperty("Type")]
        public string Tipi { get; set; }
    }
}
