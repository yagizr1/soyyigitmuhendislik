using NatraERP.Core.Models.DTO;
using NatraERP.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace NatraERP.Core.Models.Response
{
    /// <summary>
    /// Stok response sınıfı
    /// </summary>
    public class StockResponse : ResponseBase
    {
        /// <summary>
        /// 
        /// </summary>
        public StockResponse()
        {
            Stock = new List<StockDTO>();
        }

        /// <summary>
        /// Stoklar
        /// </summary>
        public List<StockDTO> Stock { get; set; }
    }
}
