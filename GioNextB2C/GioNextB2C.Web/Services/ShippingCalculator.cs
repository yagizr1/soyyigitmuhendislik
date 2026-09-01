using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Services
{
    /// <summary>
    /// Faz D — Konum bazlı kargo fiyatı + ürün gönderim uygunluğu hesaplama.
    /// </summary>
    public class ShippingQuote
    {
        public bool CanShip { get; set; }
        public decimal? Price { get; set; }
        public int? DeliveryDays { get; set; }
        public string Reason { get; set; }   // gönderilemiyorsa neden
        public int? KargoId { get; set; }
        public string KargoName { get; set; }
    }

    public class ShippingCalculator
    {
        /// <summary>
        /// Tek bir ürün için verilen şehir/ilçeye kargo durumunu döner.
        /// Tarife hiyerarşisi: (KargoId × CityId × DistrictId) → (KargoId × CityId) → (KargoId × null × null = varsayılan).
        /// Önce ShippingExclusion kontrolü; varsa CanShip=false.
        /// </summary>
        public async Task<ShippingQuote> CalculateAsync(int productId, int? cityId, int? districtId, int? kargoId = null, decimal basketTotal = 0)
        {
            using var db = new NatraDbContext();

            // 1) Exclusion check
            if (cityId.HasValue)
            {
                var excluded = await db.ShippingExclusion
                    .Where(e => e.ProductId == productId && e.CityId == cityId.Value
                                && (e.DistrictId == null || e.DistrictId == districtId))
                    .FirstOrDefaultAsync();
                if (excluded != null)
                {
                    var cityName = (await db.City.FirstOrDefaultAsync(c => c.CityID == cityId.Value))?.CityName ?? "Bu il";
                    return new ShippingQuote
                    {
                        CanShip = false,
                        Reason = !string.IsNullOrEmpty(excluded.Reason) ? excluded.Reason : $"{cityName}'e bu ürün gönderilemiyor."
                    };
                }
            }

            // 2) Tarife seç (en spesifikten en geneli)
            var rates = db.ShippingRate.Where(r => r.IsActive);
            if (kargoId.HasValue) rates = rates.Where(r => r.KargoId == kargoId.Value);

            ShippingRate match = null;
            if (cityId.HasValue && districtId.HasValue)
                match = await rates.Where(r => r.CityId == cityId.Value && r.DistrictId == districtId.Value).FirstOrDefaultAsync();
            if (match == null && cityId.HasValue)
                match = await rates.Where(r => r.CityId == cityId.Value && r.DistrictId == null).FirstOrDefaultAsync();
            if (match == null)
                match = await rates.Where(r => r.CityId == null).FirstOrDefaultAsync();

            // Hiç tarife yoksa Kargo tablosundaki sabit fiyatı kullan
            decimal price;
            int? days = match?.DeliveryDays;
            int? quoteKargoId = match?.KargoId;
            string quoteKargoName = null;

            if (match != null)
            {
                price = match.Price;
                if (match.FreeAbove.HasValue && basketTotal >= match.FreeAbove.Value) price = 0;
                var k = await db.Kargo.FirstOrDefaultAsync(x => x.KargoID == match.KargoId);
                quoteKargoName = k?.KargoName;
            }
            else
            {
                // Fallback: aktif kargo'nun sabit fiyatı
                var k = await db.Kargo.Where(x => x.Aktif == 1).FirstOrDefaultAsync();
                price = k?.KargoFiyat ?? 0;
                quoteKargoId = k?.KargoID;
                quoteKargoName = k?.KargoName;
            }

            return new ShippingQuote
            {
                CanShip = true,
                Price = price,
                DeliveryDays = days,
                KargoId = quoteKargoId,
                KargoName = quoteKargoName
            };
        }

        /// <summary>
        /// Sepetteki birden fazla ürün için toplu hesap. Bir ürün gönderilemiyorsa CanShip=false sonuç döner.
        /// </summary>
        public async Task<ShippingQuote> CalculateForBasketAsync(IEnumerable<int> productIds, int? cityId, int? districtId, decimal basketTotal = 0)
        {
            using var db = new NatraDbContext();
            decimal maxPrice = 0;
            int? maxDays = null;
            ShippingQuote result = new ShippingQuote { CanShip = true };

            foreach (var pid in productIds)
            {
                var q = await CalculateAsync(pid, cityId, districtId, null, basketTotal);
                if (!q.CanShip)
                {
                    return q; // ilk yasakta dur
                }
                if (q.Price.HasValue && q.Price.Value > maxPrice) maxPrice = q.Price.Value;
                if (q.DeliveryDays.HasValue && (!maxDays.HasValue || q.DeliveryDays.Value > maxDays.Value)) maxDays = q.DeliveryDays;
                result.KargoId = q.KargoId;
                result.KargoName = q.KargoName;
            }

            result.Price = maxPrice;
            result.DeliveryDays = maxDays;
            return result;
        }
    }
}
