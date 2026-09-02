namespace GioAnaWeb.Core.Ai;

/// <summary>Sohbet mesajı. <c>Role</c>: "system" | "user" | "assistant" | "tool".</summary>
public class AiChatMessage
{
    public string Role { get; set; } = "user";
    public string Content { get; set; } = "";
}

/// <summary>Bir sohbet çağrısının sonucu. Hata durumunda <see cref="Success"/> false, <see cref="Error"/> dolu.</summary>
public class AiChatResult
{
    public string? Content { get; set; }
    public string? Model { get; set; }
    /// <summary>Yanıtı gerçekte hangi sağlayıcının ürettiği — zincir düştüyse ilk sıradaki değildir.</summary>
    public string? Provider { get; set; }
    public int? PromptTokens { get; set; }
    public int? CompletionTokens { get; set; }
    public bool Success { get; set; }
    public string? Error { get; set; }

    public static AiChatResult Fail(string error, string? provider = null) =>
        new() { Success = false, Error = error, Provider = provider };
}

/// <summary>
/// Tek bir LLM sağlayıcısı. Yeni sağlayıcı eklemek için bu arayüzü uygulayıp DI'a kaydetmek yeter;
/// <see cref="AiRouter"/> sıralamayı ve yedeklemeyi kendi halleder.
/// </summary>
public interface IAiProvider
{
    /// <summary>Yapılandırmada ve <c>ai.json</c>'da kullanılan anahtar: "groq", "openai", "anthropic"…</summary>
    string Key { get; }

    /// <summary>Kullanıcıya gösterilen ad.</summary>
    string Name { get; }

    /// <summary>Anahtarı (ya da yerel uç noktası) tanımlı mı — çağrılmaya hazır mı.</summary>
    bool IsConfigured { get; }

    /// <summary>Embedding üretebiliyor mu. Üretemeyen sağlayıcılar embed zincirinde atlanır.</summary>
    bool SupportsEmbedding { get; }

    Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string? model = null,
                                 double temperature = 0.7, CancellationToken ct = default);

    Task<float[]?> EmbedAsync(string text, string? model = null, CancellationToken ct = default);
}

/// <summary>Bir sağlayıcının panelden yönetilen ayarları.</summary>
public class AiProviderSettings
{
    public bool Active { get; set; }
    public string ApiKey { get; set; } = "";
    public string Model { get; set; } = "";
    /// <summary>Bu sağlayıcı hata verince (özellikle kota/429) sıradakine geçilsin mi.</summary>
    public bool AutoFallback { get; set; }
}

/// <summary>
/// Panelden yönetilen AI ayarlarının kaynağı.
///
/// Neden arayüz: B2C ayarları uygulama kökündeki <c>ai.json</c> dosyasında tutuyor, GioWeb ise
/// <c>site_settings</c> tablosunda. Ortak katman ikisini de bilmek zorunda kalmasın diye
/// okuma tek bir sözleşmenin arkasında. Kaynak yoksa <see cref="NullAiSettingsSource"/> kullanılır
/// ve her şey yalnızca <c>appsettings.json</c>'dan okunur.
/// </summary>
public interface IAiSettingsSource
{
    /// <summary>Önce denenecek sağlayıcının anahtarı; boşsa yapılandırmadaki sıra geçerli.</summary>
    string? DefaultProvider { get; }

    /// <summary>Sağlayıcının panel ayarları; tanımlı değilse <c>null</c>.</summary>
    AiProviderSettings? Get(string providerKey);
}

/// <summary>Panel ayarı olmayan kurulumlar için boş kaynak.</summary>
public sealed class NullAiSettingsSource : IAiSettingsSource
{
    public string? DefaultProvider => null;
    public AiProviderSettings? Get(string providerKey) => null;
}
