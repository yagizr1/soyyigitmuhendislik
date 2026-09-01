using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Globalization;

namespace GioNextB2C.Web.Helpers
{
    public static class StringHelper
    {
        public static string ReplaceTrToEn(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return input.Replace("ç", "c").Replace("Ç", "C")
                        .Replace("ğ", "g").Replace("Ğ", "G")
                        .Replace("ı", "i").Replace("İ", "I")
                        .Replace("ö", "o").Replace("Ö", "O")
                        .Replace("ş", "s").Replace("Ş", "S")
                        .Replace("ü", "u").Replace("Ü", "U");
        }

        public static string NormalizeForSearch(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            return ReplaceTrToEn(input).ToLowerInvariant();
        }

        public static string GetDecimalAsTRYCurrency(decimal value)
        {
            return value.ToString("C2", new System.Globalization.CultureInfo("tr-TR"));
        }

        public static string GetOrderInfoSubject(string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
            {
                return "Yeni Sipariş Bilgisi";
            }

            return $"Yeni Sipariş Bilgisi - Sipariş No: {orderNumber}";
        }
    }
}
