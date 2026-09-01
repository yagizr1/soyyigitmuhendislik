using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Helper
{
    public static class ImageHelper
    {
        /// <summary>
        /// Ürüne ait resim dosyasını kaydeder
        /// </summary>
        /// <param name="base64"></param>
        public static void AddImageFromBase64String(string base64, string filePath)
        {
            try
            {
                base64 = base64.Substring(base64.IndexOf(',') + 1);
                base64 = base64.Trim('\0');

                var base64Bytes = Convert.FromBase64String(base64);
                using (var imageFile = new FileStream(filePath, FileMode.Create))
                {
                    imageFile.Write(base64Bytes, 0, base64Bytes.Length);
                    imageFile.Flush();
                }
            }
            catch (Exception ex)
            {
                //TODO log tablosu yapılacak dosya okuma yazma işlemleri yavas calısıyor olabilir
                var errorPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "error.txt");
                using (System.IO.StreamWriter file = new System.IO.StreamWriter(System.IO.File.Create(errorPath)))
                {
                    file.WriteLine(ex.ToString());
                }
            }
        }

    }
}
