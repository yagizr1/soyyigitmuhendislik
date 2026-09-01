using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Faz D — İl/ilçe bazlı kargo tarife matrisi.
    /// KargoId × CityId × DistrictId → Price.
    /// CityId/DistrictId null ise "tüm yurt" varsayılan tarife.
    /// </summary>
    public class ShippingRate : IEntity
    {
        public int ShippingRateId { get; set; }
        public int KargoId { get; set; }              // FK Kargo.KargoID

        /// <summary>null = tüm iller (varsayılan tarife)</summary>
        public int? CityId { get; set; }              // FK City.CityID

        /// <summary>null = il geneli; doluysa o ilçeye özel tarife</summary>
        public int? DistrictId { get; set; }          // FK District.DistrictID

        public decimal Price { get; set; }

        /// <summary>Bu tutarın üzerinde kargo bedava (null = ücretsiz eşik yok)</summary>
        public decimal? FreeAbove { get; set; }

        /// <summary>Tahmini teslimat süresi (gün)</summary>
        public int? DeliveryDays { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }

    /// <summary>
    /// Faz D — Ürün × İl yasakları. Bu il için bu ürün gönderilemez.
    /// </summary>
    public class ShippingExclusion : IEntity
    {
        public int ShippingExclusionId { get; set; }
        public int ProductId { get; set; }            // FK Products.ID
        public int CityId { get; set; }               // FK City.CityID

        /// <summary>İlçe-spesifik yasak (null = tüm il için yasak)</summary>
        public int? DistrictId { get; set; }

        public string Reason { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
