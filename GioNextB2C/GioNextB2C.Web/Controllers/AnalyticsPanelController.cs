using GioNextB2C.Web.Authorize;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// /analiz — Ayrı BI/Raporlama modu, kendi layout'unu kullanır (_analiz.cshtml).
    /// </summary>
    [AdminAuthorize]
    public class AnalyticsPanelController : Controller
    {
        [Route("analiz")]
        public IActionResult Index() => View();

        [Route("analiz/insights")]
        public IActionResult Insights() => View();

        [Route("analiz/map")]
        public IActionResult Map() => View();

        [Route("analiz/targets")]
        public IActionResult Targets() => View();

        [Route("analiz/ai-coach")]
        public IActionResult AiCoach() => View();
    }
}
