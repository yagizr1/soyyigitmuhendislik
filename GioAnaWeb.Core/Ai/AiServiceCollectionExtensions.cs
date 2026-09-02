using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GioAnaWeb.Core.Ai;

/// <summary>
/// Ortak AI katmanının DI kaydı. İki uygulama da tek satırla bağlanır; sağlayıcı listesi,
/// sıralama, yedekleme ve kota tek yerde tanımlı olur.
/// </summary>
public static class AiServiceCollectionExtensions
{
    /// <summary>
    /// Sağlayıcıları, yönlendiriciyi ve kota sayacını kaydeder.
    ///
    /// Panel ayarları için <see cref="IAiSettingsSource"/> uygulaması ÖNCEDEN kaydedilmemişse
    /// <see cref="NullAiSettingsSource"/> kullanılır — o zaman her şey appsettings'ten okunur.
    /// </summary>
    public static IServiceCollection AddGioAi(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton<IAiSettingsSource, NullAiSettingsSource>();
        services.TryAddSingleton(sp => new AiQuota(configuration));

        // Named client'lar: her sağlayıcı kendi adıyla ("ai-groq", "ai-openai", …) alır.
        foreach (var key in new[] { "groq", "openai", "anthropic", "gemini", "openrouter", "deepseek", "ollama" })
            services.AddHttpClient($"ai-{key}");

        // Kayıt sırası aynı zamanda varsayılan deneme sırasıdır (Ai:Order ya da panel bunu ezer).
        services.AddSingleton<IAiProvider, GroqProvider>();
        services.AddSingleton<IAiProvider, OpenAiProvider>();
        services.AddSingleton<IAiProvider, AnthropicProvider>();
        services.AddSingleton<IAiProvider, GeminiProvider>();
        services.AddSingleton<IAiProvider, OpenRouterProvider>();
        services.AddSingleton<IAiProvider, DeepSeekProvider>();
        services.AddSingleton<IAiProvider, OllamaProvider>();

        services.AddSingleton<IAiRouter, AiRouter>();

        return services;
    }
}
