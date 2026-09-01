using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace GioNextB2C.Web.Middleware
{
    /// <summary>
    /// Adds standard security headers to each HTTP response.
    /// </summary>
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            // Production-Ready CSP Policy - iyzico Checkout Form uyumlu
            // unsafe-inline ve unsafe-eval gerekli çünkü iyzico ve diğer scriptler bunları kullanıyor
            // script-src: iyzico, Google Tag Manager, OneSignal için
            // script-src-elem: Modern tarayıcılar için <script> elementleri için
            // style-src: Google Fonts için
            // style-src-elem: Modern tarayıcılar için <style> ve <link> elementleri için
            // font-src: Google Fonts static dosyaları için
            // img-src: Tüm resimler için (data: base64, https: tüm HTTPS resimler)
            // connect-src: iyzico API, Google Analytics, OneSignal API için
            // frame-src: iyzico iframe'leri için
            var cspPolicy = "default-src 'self'; " +
                "script-src 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.iyzipay.com https://www.googletagmanager.com https://cdn.onesignal.com https://cdn.jsdelivr.net https://cdnjs.cloudflare.com; " +
                "script-src-elem 'self' 'unsafe-inline' 'unsafe-eval' https://cdn.iyzipay.com https://www.googletagmanager.com https://cdn.onesignal.com https://cdn.jsdelivr.net https://cdnjs.cloudflare.com; " +
                "style-src 'self' 'unsafe-inline' https://fonts.googleapis.com https://cdn.jsdelivr.net https://cdnjs.cloudflare.com; " +
                "style-src-elem 'self' 'unsafe-inline' https://fonts.googleapis.com https://cdn.jsdelivr.net https://cdnjs.cloudflare.com; " +
                "img-src 'self' data: https: https://logo.clearbit.com; " +
                "font-src 'self' data: https://fonts.gstatic.com https://cdn.jsdelivr.net https://cdnjs.cloudflare.com; " +
                "connect-src 'self' ws: wss: https://api.iyzipay.com https://www.google-analytics.com https://onesignal.com; " +
                "frame-src 'self' https://cdn.iyzipay.com; " +
                "frame-ancestors 'self';";

            // Response başlamadan ÖNCE header'ları set et
            var headers = context.Response.Headers;
            
            // Tüm olası CSP header varyasyonlarını kaldır (Plesk veya başka bir yerden gelebilir)
            headers.Remove("Content-Security-Policy");
            headers.Remove("content-security-policy");
            headers.Remove("Content-Security-Policy-Report-Only");
            headers.Remove("content-security-policy-report-only");
            
            // Doğru CSP header'ını set et
            headers["Content-Security-Policy"] = cspPolicy;

            // Diğer security header'ları
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-XSS-Protection"] = "1; mode=block";
            headers["X-Frame-Options"] = "SAMEORIGIN";

            // OnStarting callback ile de set et (çifte güvence - response başlamadan hemen önce)
            // Bu, Plesk veya başka bir middleware'in header'ı override etmesi durumunda çalışır
            context.Response.OnStarting(() =>
            {
                // Tekrar kaldır ve set et (Plesk veya başka bir middleware override etmiş olabilir)
                context.Response.Headers.Remove("Content-Security-Policy");
                context.Response.Headers.Remove("content-security-policy");
                context.Response.Headers.Remove("Content-Security-Policy-Report-Only");
                context.Response.Headers.Remove("content-security-policy-report-only");
                
                // Doğru CSP header'ını set et
                context.Response.Headers["Content-Security-Policy"] = cspPolicy;

                // Diğer security header'ları
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["X-XSS-Protection"] = "1; mode=block";
                context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}


