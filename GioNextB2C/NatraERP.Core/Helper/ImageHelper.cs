using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace NatraERP.Core.Helper
{
    /// <summary>
    /// Resim işlemleri yardımcı sınıfı
    /// </summary>
    public static class ImageHelper
    {
        /// <summary>
        /// Resmin 64 halini getirir
        /// </summary>
        /// <param name="stockCode"></param>
        /// <returns></returns>
        //public static string GetImageBase64(string stockCode)
        //{
        //    Image image = Image.FromFile(Ayarlar.GetImagePath + "/" + stockCode + ".jpg");

        //    if (image.Size.Height > 250 || image.Size.Width > 250)
        //    {
        //        image = (Image)(new Bitmap(image, new Size(250, 250)));
        //    }

        //    using (MemoryStream m = new MemoryStream())
        //    {
        //        image.Save(m, ImageFormat.Jpeg);
        //        byte[] imageBytes = m.ToArray();

        //        // Convert byte[] to Base64 String
        //        string base64String = Convert.ToBase64String(imageBytes);
        //        return base64String;
        //    }
        //}
    }
}
