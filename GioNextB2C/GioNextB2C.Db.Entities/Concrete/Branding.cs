using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Core.Entities;
using Newtonsoft.Json;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Branding : IEntity
    {
        public string MarkaID { get; set; }
        public int ID { get; set; }
        [JsonProperty("BrandCode")]
        public string MarkaKodu { get; set; }
        [JsonProperty("IsActive")]
        public string Aktif { get; set; }
        [JsonProperty("Type")]
        public string MarkaTipi { get; set; }
        /// <summary>
        /// Marka logosu URL (örn: /Content/images/branding/xxx.jpg)
        /// </summary>
        public string MarkaLogo { get; set; }
    }
}
