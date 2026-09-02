using GioAnaWeb.Core.Ai;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GioNextB2C.Web.Helpers
{
    /// <summary>
    /// Müşteri AI asistanının vitrinde gösterilip gösterilmeyeceği.
    ///
    /// İki koşul: yapılandırmada kapatılmamış olacak (<c>Ai:PublicChatEnabled</c>, varsayılan
    /// açık) ve en az bir sağlayıcı hazır olacak. İkincisi önemli — anahtar tanımlı değilken
    /// widget'ı göstermek müşteriye çalışmayan bir düğme sunmak demektir.
    /// </summary>
    public static class AiWidget
    {
        public static bool IsEnabled(HttpContext context)
        {
            if (context == null) return false;
            try
            {
                var cfg = context.RequestServices.GetService<IConfiguration>();
                var flag = cfg?["Ai:PublicChatEnabled"];
                if (!string.IsNullOrWhiteSpace(flag) && bool.TryParse(flag, out var on) && !on) return false;

                var router = context.RequestServices.GetService<IAiRouter>();
                return router != null && router.IsChatReady();
            }
            catch
            {
                return false;
            }
        }
    }
}
