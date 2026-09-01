using System;
using System.Text;

namespace GioNextB2C.Web.Helpers
{
    public static class BrandLogoHelper
    {
        public static string GetBrandLogoUrl(string brandName)
        {
            if (string.IsNullOrWhiteSpace(brandName))
            {
                return GetPlaceholderLogoUrl();
            }

            string fileName = ConvertToFileNameFormat(brandName);
            return $"~/Content/images/branding/{fileName}.png";
        }

        private static string ConvertToFileNameFormat(string brandName)
        {
            if (string.IsNullOrWhiteSpace(brandName))
                return "placeholder";

            string cleanBrand = brandName.Trim();
            StringBuilder sb = new StringBuilder();
            foreach (char c in cleanBrand)
            {
                if (char.IsLetterOrDigit(c))
                {
                    char lowerChar = char.ToLower(c);
                    switch (lowerChar)
                    {
                        case 'ç': sb.Append('c'); break;
                        case 'ğ': sb.Append('g'); break;
                        case 'ı': sb.Append('i'); break;
                        case 'ş': sb.Append('s'); break;
                        case 'ö': sb.Append('o'); break;
                        case 'ü': sb.Append('u'); break;
                        case 'Ç': sb.Append('c'); break;
                        case 'Ğ': sb.Append('g'); break;
                        case 'İ': sb.Append('i'); break;
                        case 'Ş': sb.Append('s'); break;
                        case 'Ö': sb.Append('o'); break;
                        case 'Ü': sb.Append('u'); break;
                        default: sb.Append(lowerChar); break;
                    }
                }
                else if (c == ' ' || c == '-' || c == '_')
                {
                    sb.Append('-');
                }
            }

            string result = sb.ToString();
            while (result.Contains("--"))
            {
                result = result.Replace("--", "-");
            }
            result = result.Trim('-');
            return string.IsNullOrWhiteSpace(result) ? "placeholder" : result;
        }

        public static string GetPlaceholderLogoUrl()
        {
            return "~/Content/assets-frontend/images/image-not-available.png";
        }

        public static bool IsValidLogoUrl(string url)
        {
            return !string.IsNullOrWhiteSpace(url) && 
                   (url.StartsWith("http://") || url.StartsWith("https://") || url.StartsWith("~/"));
        }
    }
}
