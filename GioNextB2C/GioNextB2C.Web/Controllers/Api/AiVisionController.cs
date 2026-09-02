using GioNextB2C.Web.Services.Ai;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Controllers.Api
{
    /// <summary>
    /// Faz E — Görsel AI endpoint'leri (try-on, room placement, recolor).
    /// </summary>
    [Route("api/ai-vision")]
    public class AiVisionController : Controller
    {
        private readonly IImageAiProvider _provider;
        private readonly IWebHostEnvironment _env;
        private readonly GioNextB2C.Web.Services.RateLimiter _limiter;

        public AiVisionController(IImageAiProvider provider, IWebHostEnvironment env,
                                  GioNextB2C.Web.Services.RateLimiter limiter)
        {
            _provider = provider;
            _env = env;
            _limiter = limiter;
        }

        /// <summary>
        /// Görsel üretimi para harcayan bir iş ve bu uçlar kimlik doğrulamasız; hız sınırı olmadan
        /// bir betik Replicate faturasını tüketebilir. Sınıra takılanlar 429 alır.
        /// </summary>
        private IActionResult RateLimited()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "anon";
            if (_limiter.Allow("vision", ip, limit: 8, window: System.TimeSpan.FromHours(1))) return null;
            return StatusCode(429, new { error = "Çok fazla görsel isteği gönderdiniz. Lütfen bir süre sonra tekrar deneyin." });
        }

        public class TryOnRequest
        {
            public string HumanImageUrl { get; set; }
            public string GarmentImageUrl { get; set; }
            public string Description { get; set; }
        }

        [HttpPost("try-on")]
        public async Task<IActionResult> TryOn([FromBody] TryOnRequest req)
        {
            var limited = RateLimited(); if (limited != null) return limited;
            if (req == null || string.IsNullOrEmpty(req.GarmentImageUrl))
                return BadRequest(new { error = "garmentImageUrl zorunlu." });
            var humanUrl = await ResolveAbsoluteUrlAsync(req.HumanImageUrl);
            var garmUrl = await ResolveAbsoluteUrlAsync(req.GarmentImageUrl);
            var result = await _provider.TryOnAsync(humanUrl, garmUrl, req.Description);
            return Json(result);
        }

        public class RoomPlacementRequest
        {
            public string RoomImageUrl { get; set; }
            public string ProductImageUrl { get; set; }
            public string Position { get; set; }
        }

        [HttpPost("room-placement")]
        public async Task<IActionResult> RoomPlacement([FromBody] RoomPlacementRequest req)
        {
            var limited = RateLimited(); if (limited != null) return limited;
            if (req == null || string.IsNullOrEmpty(req.RoomImageUrl) || string.IsNullOrEmpty(req.ProductImageUrl))
                return BadRequest(new { error = "roomImageUrl ve productImageUrl zorunlu." });
            var roomUrl = await ResolveAbsoluteUrlAsync(req.RoomImageUrl);
            var prodUrl = await ResolveAbsoluteUrlAsync(req.ProductImageUrl);
            var result = await _provider.RoomPlacementAsync(roomUrl, prodUrl, req.Position);
            return Json(result);
        }

        public class RecolorRequest
        {
            public string ImageUrl { get; set; }
            public string HexColor { get; set; }
            public string MaskUrl { get; set; }
        }

        [HttpPost("recolor")]
        public async Task<IActionResult> Recolor([FromBody] RecolorRequest req)
        {
            var limited = RateLimited(); if (limited != null) return limited;
            if (req == null || string.IsNullOrEmpty(req.ImageUrl) || string.IsNullOrEmpty(req.HexColor))
                return BadRequest(new { error = "imageUrl ve hexColor zorunlu." });
            var url = await ResolveAbsoluteUrlAsync(req.ImageUrl);
            var maskUrl = await ResolveAbsoluteUrlAsync(req.MaskUrl);
            var result = await _provider.RecolorAsync(url, req.HexColor, maskUrl);
            return Json(result);
        }

        /// <summary>Müşterinin fotoğrafını yükle (try-on için human image).</summary>
        [HttpPost("upload-photo")]
        public async Task<IActionResult> UploadPhoto([FromForm] IFormFile file)
        {
            var limited = RateLimited(); if (limited != null) return limited;
            if (file == null || file.Length == 0) return BadRequest(new { error = "Dosya yok." });
            if (file.Length > 8 * 1024 * 1024) return BadRequest(new { error = "Dosya 8MB'tan büyük." });
            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp") ext = ".jpg";
            var fname = $"{Guid.NewGuid():N}{ext}";
            var dir = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", "ai-vision");
            Directory.CreateDirectory(dir);
            var fullPath = Path.Combine(dir, fname);
            using (var s = System.IO.File.Create(fullPath)) await file.CopyToAsync(s);
            return Json(new { url = $"/uploads/ai-vision/{fname}" });
        }

        /// <summary>Provider durumu (configured?, name).</summary>
        [HttpGet("status")]
        public IActionResult Status()
            => Json(new { provider = _provider.Name, configured = _provider.IsConfigured });

        // /uploads/...  → http://host/uploads/...
        private Task<string> ResolveAbsoluteUrlAsync(string urlOrPath)
        {
            if (string.IsNullOrEmpty(urlOrPath)) return Task.FromResult<string>(null);
            if (urlOrPath.StartsWith("http://") || urlOrPath.StartsWith("https://")) return Task.FromResult(urlOrPath);
            var req = HttpContext.Request;
            var host = $"{req.Scheme}://{req.Host}";
            if (!urlOrPath.StartsWith("/")) urlOrPath = "/" + urlOrPath;
            return Task.FromResult(host + urlOrPath);
        }
    }
}
