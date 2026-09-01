using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Faz 5 — Bülten kayıt CTA. Şu an form submit no-op; subscribe endpoint Faz 6+'da.
    /// </summary>
    public class NewsletterCtaViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke() => View();
    }
}
