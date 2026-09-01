using GioNextB2C.Web.Authorize;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Controllers.Api
{
    [AdminAuthorize]
    [Route("api/admin/image-upload")]
    public class ImageUploadController : Controller
    {
        private readonly IWebHostEnvironment _env;

        public ImageUploadController(IWebHostEnvironment env)
        {
            _env = env;
        }

        /// <summary>
        /// Cropper.js'den gelen kırpılmış JPEG'i kaydet.
        /// Multipart form: file (Blob) + folder (string, örn. "sliders", "banner").
        /// Dönüş: { url: "/uploads/<folder>/<guid>.jpg" }
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] string folder = "general")
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Dosya boş." });

            // Dosya boyutu güvenliği — 8MB üst limit (cropper çıktısı genelde <2MB)
            if (file.Length > 8 * 1024 * 1024)
                return BadRequest(new { error = "Dosya 8MB'tan büyük olamaz." });

            // Folder adı sanitize
            folder = string.IsNullOrWhiteSpace(folder) ? "general" : new string(folder.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray()).ToLowerInvariant();
            if (string.IsNullOrEmpty(folder)) folder = "general";

            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp" && ext != ".gif")
                ext = ".jpg";

            var fileName = $"{Guid.NewGuid():N}{ext}";
            var uploadDir = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads", folder);
            Directory.CreateDirectory(uploadDir);

            var fullPath = Path.Combine(uploadDir, fileName);
            using (var stream = System.IO.File.Create(fullPath))
            {
                await file.CopyToAsync(stream);
            }

            var url = $"/uploads/{folder}/{fileName}";
            return Json(new { url });
        }
    }
}
