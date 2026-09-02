using GioAnaWeb.Core.Ai;
using GioWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace GioWeb.Services;

/// <summary>
/// GioWeb'in AI ayar kaynağı: anahtar <c>site_settings</c> tablosunda
/// (<c>groq_api_key</c>), yoksa <c>appsettings.json</c>'daki düz <c>GroqApiKey</c>.
///
/// Ortak katman (<see cref="IAiSettingsSource"/>) ayarların nerede durduğunu bilmek zorunda
/// olmasın diye bu adaptör var; B2C'nin karşılığı <c>ai.json</c> okuyor.
/// </summary>
public class SiteAiSettingsSource : IAiSettingsSource
{
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;
    private readonly IConfiguration _config;

    public SiteAiSettingsSource(IDbContextFactory<GioWebDbContext> dbFactory, IConfiguration config)
    {
        _dbFactory = dbFactory;
        _config = config;
    }

    /// <summary>GioWeb'de sağlayıcı seçimi için ayrı bir ekran yok; sıra yapılandırmadan gelir.</summary>
    public string? DefaultProvider => null;

    public AiProviderSettings? Get(string providerKey)
    {
        // Panelde yalnızca Groq anahtarı yönetiliyor; diğer sağlayıcılar appsettings'ten okunur.
        if (!string.Equals(providerKey, "groq", StringComparison.OrdinalIgnoreCase)) return null;

        var key = ReadDbKey() ?? _config["GroqApiKey"];
        if (string.IsNullOrWhiteSpace(key)) return null;

        return new AiProviderSettings
        {
            Active = true,
            ApiKey = key!,
            Model = "",          // model seçimi yapılandırmadan (Ai:groq:Model)
            AutoFallback = true  // Groq kotası dolduğunda site AI'sı büsbütün ölmesin
        };
    }

    private string? ReadDbKey()
    {
        try
        {
            using var db = _dbFactory.CreateDbContext();
            return db.SiteSettings
                     .Where(x => x.Key == "groq_api_key")
                     .Select(x => x.Value)
                     .FirstOrDefault();
        }
        catch
        {
            // Veritabanı henüz hazır değilse (ilk açılış, migration) yapılandırmaya düşülür.
            return null;
        }
    }
}
