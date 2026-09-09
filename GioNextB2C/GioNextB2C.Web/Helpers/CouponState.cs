using System;
using System.Linq;
using Microsoft.AspNetCore.Http;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Uygulanan kuponun tek karar noktası: Session'daki kodu okur, veritabanından
    /// yeniden doğrular ve indirimi hesaplar.
    ///
    /// Neden ayrı yardımcı: bu mantık sepet ÇEKMECESİNİN view component'ine gömülüydü,
    /// sepet SAYFASI ise kuponu hiç bilmiyordu. Müşteri çekmecede kupon uygulayıp
    /// /cart'a geçtiğinde indirimsiz bir toplam görüyordu — aynı sepet için iki
    /// yüzeyde iki farklı tutar. Aynı desen ShippingProgress ve PriceDisplay'de de
    /// kullanılıyor: gösterim ve hesap tek yerde.
    ///
    /// Doğrulama okuma anında tekrar yapılıyor, çünkü kupon Session'a yazıldıktan
    /// sonra süresi dolabilir, kullanım limiti dolabilir ya da sepet tutarı asgari
    /// tutarın altına düşebilir. Geçersizse Session'dan da düşürülür.
    /// </summary>
    public static class CouponState
    {
        public const string SessionKey = "applied_coupon";

        /// <summary>Kupon yoksa Code null, Discount 0 döner.</summary>
        public readonly struct Result
        {
            public Result(string code, decimal discount) { Code = code; Discount = discount; }
            public string Code { get; }
            public decimal Discount { get; }
            public bool HasCoupon => !string.IsNullOrWhiteSpace(Code);
        }

        public static Result Resolve(ISession session, NatraDbContext db, decimal basketTotal)
        {
            if (session == null || db == null) return default;

            try
            {
                var json = session.GetString(SessionKey);
                if (string.IsNullOrWhiteSpace(json)) return default;

                var snap = Newtonsoft.Json.JsonConvert.DeserializeObject<dynamic>(json);
                string code = snap?.Code;
                if (string.IsNullOrWhiteSpace(code)) return default;

                var c = db.Coupon.FirstOrDefault(x => x.Code.ToLower() == code.ToLower() && x.IsActive);
                var now = DateTime.Now;
                bool valid = c != null
                    && (c.ValidFrom == default || c.ValidFrom <= now)
                    && (c.ValidUntil == default || c.ValidUntil >= now)
                    && (c.UsageLimit == 0 || c.UsedCount < c.UsageLimit)
                    && basketTotal >= c.MinBasketTotal;

                if (!valid)
                {
                    session.Remove(SessionKey);
                    return default;
                }

                // DiscountType 0 = yüzde, aksi hâlde tutar
                decimal disc = (c.DiscountType == 0) ? basketTotal * (c.DiscountValue / 100m) : c.DiscountValue;
                if (c.MaxDiscount > 0 && disc > c.MaxDiscount) disc = c.MaxDiscount;
                if (disc > basketTotal) disc = basketTotal;

                return new Result(c.Code, disc);
            }
            catch
            {
                // Kupon okunamıyorsa sepet yine görünsün — burada patlamak sepeti kilitler.
                return default;
            }
        }
    }
}
