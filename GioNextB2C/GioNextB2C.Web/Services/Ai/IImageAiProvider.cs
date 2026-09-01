using System.Threading;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Services.Ai
{
    /// <summary>
    /// Faz E — Görsel AI sağlayıcı abstraksiyonu.
    /// Try-on (giysi), Room Placement (mobilya), Recolor (ürün rengi değişimi).
    /// </summary>
    public interface IImageAiProvider
    {
        bool IsConfigured { get; }
        string Name { get; }

        /// <summary>Giysi/ayakkabı try-on: model fotoğrafı + ürün fotoğrafı → giyilmiş hali.</summary>
        Task<ImageAiResult> TryOnAsync(string humanImageUrl, string garmentImageUrl, string description = null, CancellationToken ct = default);

        /// <summary>Mobilya/dekor: oda fotoğrafı + ürün fotoğrafı → odaya yerleştirilmiş.</summary>
        Task<ImageAiResult> RoomPlacementAsync(string roomImageUrl, string productImageUrl, string position = null, CancellationToken ct = default);

        /// <summary>Ürün görselini hex kodu/swatch ile renklendir (recolor).</summary>
        Task<ImageAiResult> RecolorAsync(string imageUrl, string hexColor, string maskUrl = null, CancellationToken ct = default);
    }

    public class ImageAiResult
    {
        public bool Success { get; set; }
        public string OutputUrl { get; set; }
        public string Error { get; set; }
        public long DurationMs { get; set; }
        public string Provider { get; set; }
        public string ModelVersion { get; set; }
    }
}
