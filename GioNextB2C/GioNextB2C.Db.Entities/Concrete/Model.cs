using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Core.Entities;
using Newtonsoft.Json;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Model : IEntity
    {
        public int ID { get; set; }
        [JsonProperty("ModelCode")]
        public string ModelKodu { get; set; }
        [JsonProperty("BrandCode")]
        public string MarkaKodu { get; set; }
        [JsonProperty("ModelType")]
        public string ModelTipi { get; set; }
    }
}
