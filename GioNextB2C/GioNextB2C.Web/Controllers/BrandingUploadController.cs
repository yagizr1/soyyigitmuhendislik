using System;
using System.IO;
using System.Threading.Tasks;
using GioNextB2C.Web.Authorize;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Admin marka kimliği (Logo + Favicon + ikincil logo) yükleme endpoint'i.
    /// Dosyayı wwwroot/Content/branding/ altına kaydeder, /Content/branding/{guid}.{ext} URL'i döner.
    /// </summary>
    [AdminAuthorize]
    public class BrandingUploadController : Controller
    {
        private readonly IWebHostEnvironment _env;
        public BrandingUploadController(IWebHostEnvironment env) { _env = env; }

        private static readonly string[] AllowedExt = new[] { ".png", ".jpg", ".jpeg", ".gif", ".svg", ".webp", ".ico" };

        [HttpPost]
        [Route("admin/upload-branding")]
        [RequestSizeLimit(8_000_000)]
        public async Task<IActionResult> Upload(IFormFile file, string kind = "logo")
        {
            if (file == null || file.Length == 0) return Json(new { success = false, message = "Dosya boş" });
            var ext = (Path.GetExtension(file.FileName) ?? "").ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || Array.IndexOf(AllowedExt, ext) < 0)
                return Json(new { success = false, message = "Desteklenmeyen format. PNG/JPG/SVG/ICO/WEBP/GIF yükleyin." });

            try
            {
                var dir = Path.Combine(_env.WebRootPath, "Content", "branding");
                Directory.CreateDirectory(dir);

                var safeKind = (kind ?? "logo").ToLowerInvariant().Replace("/", "").Replace("..", "");
                var fileName = $"{safeKind}-{Guid.NewGuid():N}{ext}";
                var fullPath = Path.Combine(dir, fileName);
                using (var fs = new FileStream(fullPath, FileMode.Create))
                {
                    await file.CopyToAsync(fs);
                }

                var url = $"/Content/branding/{fileName}";
                return Json(new { success = true, url, size = file.Length });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}
