using System.Collections.Generic;
using System.Linq;
using GioAnaWeb.Core.Media;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Ürün görselini bulmanın tek yolu.
    ///
    /// Öncesinde her tema kendi zincirini kuruyordu ve üçü de farklıydı: kimi
    /// <c>ProductImages</c>'a hiç bakmıyor, kimi placeholder olarak var olmayan bir dosyayı
    /// gösteriyor, biri de <c>/uploads/products/{stokKodu}.jpg</c> diye hiç var olmayan bir yol
    /// uyduruyordu (yükleyicilerin hiçbiri stok koduyla adlandırma yapmaz — hepsi GUID).
    /// </summary>
    public static class ProductMedia
    {
        /// <summary>Görsel bulunamadığında gösterilecek dosya. Diskte gerçekten var.</summary>
        public const string Placeholder = "/Content/assets-frontend/images/image-not-available.png";

        /// <summary>
        /// Ürünün kapak görseli; sırayla <c>resim</c>, kurumsal sitenin <c>ImageUrl</c>'i,
        /// sonra galerinin ilk kullanılabilir karesi. Hiçbiri yoksa <c>null</c> —
        /// çağıran isterse kendi boş durumunu çizer.
        /// </summary>
        /// <remarks>
        /// Sıra bilinçli olarak <b>kapak önce</b>: galeri uzun süre boş olduğu için bu metot
        /// fiilen hep kapağa düşüyordu. Mağaza kurumsal sitenin galerisini de okumaya
        /// başlayınca (bkz. <c>ProductImagesManager.GetByStockCode</c>) galeri-önce sıralama
        /// 145 ürünün kart görselini sessizce değiştirirdi. Kurumsal sitenin kendi sırası da
        /// kapak-önce (<c>GioWeb/.../ProductDetail.razor</c>, <c>allImages</c> kurulumu).
        /// </remarks>
        public static string Find(Products p)
        {
            if (p == null) return null;

            var cover = MediaPath.FirstUsable(p.resim, p.ImageUrl);
            if (cover != null) return cover;

            // SeqNumber'a göre sıralanmalı: panelden "kapak yap" denince sıra numarası
            // değişiyor, EF'in döndürdüğü ham sıra değil. Sıralanmazsa kapak seçimi
            // vitrinde rastgele bir görsele düşer.
            var gallery = p.ProductImages?
                .Where(i => i != null)
                .OrderBy(i => i.SeqNumber).ThenBy(i => i.Id)
                .Select(i => i.ImageUrl)
                .ToArray() ?? new string[0];

            foreach (var g in gallery)
            {
                var normalized = MediaPath.Normalize(g);
                if (normalized != null) return normalized;
            }

            return null;
        }

        /// <summary>Doğrudan <c>src</c>'ye yazılabilir; görsel yoksa placeholder döner.</summary>
        public static string ImageOf(Products p) => Find(p) ?? Placeholder;

        /// <summary>Ürünün gösterilebilir bir görseli var mı.</summary>
        public static bool HasImage(Products p) => Find(p) != null;

        /// <summary>
        /// Galeri: ana görsel başta, ardından tekrar etmeyen diğerleri.
        /// Ürün detay karuselinin ihtiyacı.
        /// </summary>
        public static IReadOnlyList<string> Gallery(Products p)
        {
            var list = new List<string>();
            if (p == null) return list;

            // Kapak başta — <see cref="Find"/> ile aynı sıra; kartın gösterdiği görsel
            // galerinin de ilk karesi olsun.
            foreach (var candidate in new[] { p.resim, p.ImageUrl })
            {
                var normalized = MediaPath.Normalize(candidate);
                if (normalized != null && !list.Contains(normalized)) list.Add(normalized);
            }

            foreach (var candidate in (p.ProductImages ?? new List<ProductImages>())
                         .Where(i => i != null)
                         .OrderBy(i => i.SeqNumber).ThenBy(i => i.Id)
                         .Select(i => i.ImageUrl))
            {
                var normalized = MediaPath.Normalize(candidate);
                if (normalized != null && !list.Contains(normalized)) list.Add(normalized);
            }

            return list;
        }
    }
}
