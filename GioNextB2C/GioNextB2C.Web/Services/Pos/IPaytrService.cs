using System;
using System.Security.Cryptography;
using System.Text;

namespace GioNextB2C.Web.Services.Pos
{
    /// <summary>
    /// Faz 13 — PayTR iframe API entegrasyonu (https://dev.paytr.com/iframe-api).
    /// Şu an stub — PayTR Merchant ID/Key/Salt admin'den girilince aktive olur.
    /// </summary>
    public interface IPaytrService
    {
        bool IsConfigured(int paymentProviderId);
        string ComputeIframeToken(string merchantId, string merchantKey, string merchantSalt,
            string userIp, string merchantOid, string email, decimal paymentAmount,
            string userBasketBase64, int testMode = 1, int noInstallment = 0, int maxInstallment = 12,
            string userName = "", string userAddress = "", string userPhone = "",
            string merchantOkUrl = "", string merchantFailUrl = "", string currency = "TL");
        bool VerifyCallbackHash(string post, string merchantSalt, string merchantKey);
    }

    public class PaytrService : IPaytrService
    {
        public bool IsConfigured(int paymentProviderId) => true; // gerçek kontrol PaymentProvider'a bakar

        /// <summary>
        /// PayTR iframe API token üretimi. Resmi formül:
        /// hashSTR = merchantId + userIp + merchantOid + email + paymentAmount + userBasket + noInstallment + maxInstallment + currency + testMode
        /// paytrToken = base64(HMAC_SHA256(hashSTR + merchantSalt, merchantKey))
        /// </summary>
        public string ComputeIframeToken(
            string merchantId, string merchantKey, string merchantSalt,
            string userIp, string merchantOid, string email, decimal paymentAmount,
            string userBasketBase64, int testMode = 1, int noInstallment = 0, int maxInstallment = 12,
            string userName = "", string userAddress = "", string userPhone = "",
            string merchantOkUrl = "", string merchantFailUrl = "", string currency = "TL")
        {
            // PayTR amount: kuruş cinsinden integer (örn 100.50 TL → 10050)
            var amountStr = ((int)Math.Round(paymentAmount * 100)).ToString();
            var hashStr = merchantId + userIp + merchantOid + email + amountStr +
                          userBasketBase64 + noInstallment + maxInstallment + currency + testMode;
            var keyBytes = Encoding.UTF8.GetBytes(merchantKey);
            var data = Encoding.UTF8.GetBytes(hashStr + merchantSalt);
            using var hmac = new HMACSHA256(keyBytes);
            return Convert.ToBase64String(hmac.ComputeHash(data));
        }

        /// <summary>
        /// PayTR callback hash doğrulama (https://dev.paytr.com/iframe-api/callback-bildirimi).
        /// hashSTR = merchantOid + merchantSalt + status + totalAmount
        /// gelen hash = base64(HMAC_SHA256(hashSTR, merchantKey))
        /// </summary>
        public bool VerifyCallbackHash(string post, string merchantSalt, string merchantKey)
        {
            // Faz 14'te tam implement: form post'tan oid/status/totalAmount/hash al
            return false;
        }
    }
}
