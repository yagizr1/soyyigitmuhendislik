using System;
using System.Collections.Generic;
using System.Text;

namespace NatraERP.Core.Models.Response
{
    /// <summary>
    /// ResponseBase
    /// </summary>
    public class ResponseBase
    {
        /// <summary>
        /// Hata var mı
        /// </summary>
        public bool HasError { get; set; }

        /// <summary>
        /// Sonraki sayfa var mı
        /// </summary>
        public bool HasNextPage { get; set; }

        /// <summary>
        /// Kayıt sayısı
        /// </summary>
        public int ItemCount { get; set; }

        /// <summary>
        /// Var ise hata mesajı
        /// </summary>
        public string ErrorMessage { get; set; }

    }
}
