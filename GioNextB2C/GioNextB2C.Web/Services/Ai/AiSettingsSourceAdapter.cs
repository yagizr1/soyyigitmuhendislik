using GioAnaWeb.Core.Ai;

namespace GioNextB2C.Web.Services.Ai
{
    /// <summary>
    /// Panel ayarlarını (<c>ai.json</c>) ortak AI katmanına açar.
    ///
    /// Buraya kadar <c>DefaultProvider</c>, <c>Model</c> ve <c>AutoFallback</c> alanları
    /// panelden kaydediliyor ama hiçbir kod tarafından okunmuyordu; sağlayıcılar yalnızca
    /// API anahtarını alıyordu. Artık üçü de <see cref="AiRouter"/> ve sağlayıcılar tarafından
    /// okunuyor — yani panelde yapılan seçim gerçekten etkili.
    /// </summary>
    public class AiSettingsSourceAdapter : IAiSettingsSource
    {
        private readonly AISettingsService _service;

        public AiSettingsSourceAdapter(AISettingsService service) => _service = service;

        public string DefaultProvider
        {
            get
            {
                try { return _service.Load()?.DefaultProvider; }
                catch { return null; }
            }
        }

        public AiProviderSettings Get(string providerKey)
        {
            if (string.IsNullOrWhiteSpace(providerKey)) return null;
            try
            {
                var model = _service.Load();
                if (model?.Providers == null) return null;

                // ai.json anahtarları küçük harf yazılıyor ama panelden gelen kayıtlarda
                // sapma olabilir; büyük/küçük harfe bakmadan arıyoruz.
                foreach (var kv in model.Providers)
                {
                    if (!string.Equals(kv.Key, providerKey, System.StringComparison.OrdinalIgnoreCase)) continue;
                    var p = kv.Value;
                    if (p == null) return null;
                    return new AiProviderSettings
                    {
                        Active = p.Active,
                        ApiKey = p.ApiKey ?? "",
                        Model = p.Model ?? "",
                        AutoFallback = p.AutoFallback
                    };
                }
                return null;
            }
            catch { return null; }
        }
    }
}
