using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class District : IEntity
    {
        public int DistrictID { get; set; }
        public int CityId { get; set; }
        public string DistrictName { get; set; }
    }
}
