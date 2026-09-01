using GioNextB2C.Core.Entities;
using System;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Faz 13 — Sanal POS / ödeme sağlayıcısı kaydı. B2B.Blazor (Vardaroğlu) pattern'inden esinlenildi.
    /// Provider: "MokaPos", "PayTR", "IsBankasi", "Garanti", "Akbank", "YapiKredi", "Ziraat", "Iyzico" vs.
    /// Mode: "Stub" (devre dışı, sadece config), "Test" (sandbox endpoint), "Live" (canlı endpoint).
    /// Sadece IsActive=true olan tek bir kayıt aktif olabilir; ödeme akışı bu kaydı kullanır.
    /// </summary>
    public class PaymentProvider : IEntity
    {
        public int PaymentProviderId { get; set; }
        public string Adi { get; set; }                 // Görünen ad (örn: "Vardaroğlu MokaPos")
        public string Provider { get; set; }            // Sağlayıcı kodu (MokaPos, PayTR, IsBankasi, ...)
        public string Mode { get; set; }                // "Stub" | "Test" | "Live"
        public bool IsActive { get; set; }              // Aktif olan tek bir provider kullanılır

        // Genel config — çoğu sağlayıcıda 3 alan yeterli
        public string MerchantId { get; set; }
        public string MerchantUser { get; set; }        // Bazı bankalarda "TerminalId" olarak da geçer
        public string MerchantPassword { get; set; }    // şifrelenerek saklanmalı (Faz 14)

        // PayTR-specific (https://dev.paytr.com/iframe-api)
        public string PaytrMerchantKey { get; set; }    // PayTR Merchant Key
        public string PaytrMerchantSalt { get; set; }   // PayTR Merchant Salt

        // Endpoint override (boş ise provider default kullanılır)
        public string TestEndpoint { get; set; }
        public string LiveEndpoint { get; set; }

        // Banka 3D Secure / NestPay için ek alanlar (storeKey, storeType vs.)
        public string ExtraConfigJson { get; set; }     // Provider-specific JSON config (LONGTEXT)

        // Operasyonel
        public string CallbackUrl { get; set; }         // Ödeme sonu dönüş URL
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public int InstallmentMax { get; set; }         // Maksimum taksit sayısı
        public bool ThreeDRequired { get; set; }        // 3D Secure zorunlu mu

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string Notes { get; set; }
    }
}
