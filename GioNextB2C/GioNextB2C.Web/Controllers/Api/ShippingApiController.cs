using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Models;
using GioNextB2C.Web.Sevices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Controllers.Api
{
    /// <summary>
    /// Faz D — Frontend için konum bazlı kargo hesap API'si.
    /// </summary>
    [Route("api/shipping")]
    public class ShippingApiController : Controller
    {
        private readonly Services.ShippingCalculator _calc;
        private readonly IBasketSessionService _basketSession;

        public ShippingApiController(Services.ShippingCalculator calc, IBasketSessionService basketSession)
        {
            _calc = calc;
            _basketSession = basketSession;
        }

        /// <summary>
        /// Sepetteki ürünler için seçili şehir/ilçeye göre kargo fiyatı ve gönderim durumu.
        /// GET /api/shipping/quote?cityId=34&districtId=5
        /// </summary>
        [HttpGet("quote")]
        public async Task<IActionResult> Quote(int? cityId, int? districtId)
        {
            var basket = _basketSession.GetBasket();
            if (basket == null || basket.Basketlines == null || !basket.Basketlines.Any())
            {
                return Json(new { canShip = true, price = 0m, deliveryDays = (int?)null, reason = (string)null, basketEmpty = true });
            }

            var productIds = basket.Basketlines.Select(b => b.ProductsBasket.ID).Distinct();
            var quote = await _calc.CalculateForBasketAsync(productIds, cityId, districtId, basket.Total);

            return Json(new
            {
                canShip = quote.CanShip,
                price = quote.Price ?? 0m,
                priceFormatted = GioNextB2C.Web.Helpers.StringHelper.GetDecimalAsTRYCurrency(quote.Price ?? 0m),
                deliveryDays = quote.DeliveryDays,
                reason = quote.Reason,
                kargoId = quote.KargoId,
                kargoName = quote.KargoName
            });
        }

        /// <summary>
        /// Tek ürün için kargo + gönderim uygunluğu (Product Detail sayfasındaki "İlinize kargo" widget'ı için).
        /// GET /api/shipping/product?productId=42&cityId=34
        /// </summary>
        [HttpGet("product")]
        public async Task<IActionResult> ForProduct(int productId, int? cityId, int? districtId)
        {
            var quote = await _calc.CalculateAsync(productId, cityId, districtId);
            return Json(new
            {
                canShip = quote.CanShip,
                price = quote.Price ?? 0m,
                priceFormatted = GioNextB2C.Web.Helpers.StringHelper.GetDecimalAsTRYCurrency(quote.Price ?? 0m),
                deliveryDays = quote.DeliveryDays,
                reason = quote.Reason,
                kargoName = quote.KargoName
            });
        }
    }
}
