using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Middleware
{
    /// <summary>
    /// "Beni Hatırla" — kalıcı `nb2c_remember` cookie'sinden session'ı rehydrate eder.
    /// Token formatı: userId|userName|role|sha1(userId+userName+role+secret)
    /// </summary>
    public class RememberMeMiddleware
    {
        private readonly RequestDelegate _next;
        private const string COOKIE = "nb2c_remember";
        private const string SECRET = "nb2c-secret-2026";

        public RememberMeMiddleware(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext context)
        {
            // Session'da rol yoksa ama kalıcı cookie varsa hydrate et
            try
            {
                if (string.IsNullOrEmpty(context.Session.GetString("role")))
                {
                    if (context.Request.Cookies.TryGetValue(COOKIE, out var token) && !string.IsNullOrEmpty(token))
                    {
                        var parts = token.Split('|');
                        if (parts.Length == 4)
                        {
                            var userId = parts[0];
                            var userName = parts[1];
                            var role = parts[2];
                            var hash = parts[3];
                            var expected = GioNextB2C.Web.Helper.HashHelper.GetSHA1Hash(userId + userName + role + SECRET);
                            if (string.Equals(expected, hash, System.StringComparison.Ordinal))
                            {
                                context.Session.SetString("userid", userId);
                                context.Session.SetString("username", userName);
                                context.Session.SetString("role", role);
                            }
                            else
                            {
                                // Geçersiz cookie — sil
                                context.Response.Cookies.Delete(COOKIE);
                            }
                        }
                    }
                }
            }
            catch { /* session erişilemezse sessiz geç */ }

            await _next(context);
        }
    }
}
