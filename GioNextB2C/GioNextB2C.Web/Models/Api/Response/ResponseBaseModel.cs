using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Models.Api.Response
{
    /// <summary>
    /// Response modelleri base sınıfı
    /// </summary>
    public class ResponseBaseModel
    {
        public ResponseBaseModel()
        {
            ResponseMessages = new List<ResponseMessage>();
        }

        /// <summary>
        /// Request başaralı mı
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Var ise hata mesajı
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Geri dönülecek mesaj listesi
        /// </summary>
        public List<ResponseMessage> ResponseMessages { get; set; }
    }

    /// <summary>
    /// Response mesaj sınıfı
    /// </summary>
    public class ResponseMessage
    {
        /// <summary>
        /// Gönderilen unique key bilgisi
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// İşlem başarılı mı
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Varsa hata mesajı
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// Varsa bilgi mesajı
        /// </summary>
        public string InfoMessage { get; set; }
    }
}
