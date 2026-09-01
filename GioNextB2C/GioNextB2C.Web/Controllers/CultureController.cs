using System;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 6 — Dil seçici. Cookie ile kalıcı dil; geri yönlendirme returnUrl'e.
    /// </summary>
    public class CultureController : Controller
    {
        [Route("culture/set")]
        public IActionResult Set(string culture, string returnUrl = "/")
        {
            culture = string.IsNullOrWhiteSpace(culture) ? "tr" : culture.ToLowerInvariant();
            // 2 harfli kod → tam culture (Startup'taki SupportedCultures ile eşleşmesi gerek)
            var map = new System.Collections.Generic.Dictionary<string, string>
            {
                ["tr"] = "tr-TR", ["en"] = "en-US", ["ar"] = "ar",
                ["de"] = "de-DE", ["fr"] = "fr-FR", ["ru"] = "ru-RU",
                ["es"] = "es-ES", ["it"] = "it-IT"
            };
            if (!map.TryGetValue(culture, out var full)) full = "tr-TR";

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(full)),
                new Microsoft.AspNetCore.Http.CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true }
            );

            return LocalRedirect(string.IsNullOrEmpty(returnUrl) ? "/" : returnUrl);
        }
    }
}
