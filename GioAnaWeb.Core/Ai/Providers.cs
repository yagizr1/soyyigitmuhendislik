using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GioAnaWeb.Core.Ai;

/// <summary>Groq — hızlı ve ucuz; varsayılan sohbet sağlayıcısı. Embedding desteklemez.</summary>
public sealed class GroqProvider : OpenAiCompatibleProvider
{
    public GroqProvider(IHttpClientFactory f, IConfiguration c, IAiSettingsSource s, ILogger<GroqProvider> l)
        : base(f, c, s, l) { }

    public override string Key => "groq";
    public override string Name => "Groq";
    protected override string DefaultBaseUrl => "https://api.groq.com/openai/v1/";
    protected override string DefaultModel => "llama-3.3-70b-versatile";
    protected override string EnvironmentVariable => "GROQ_API_KEY";
}

/// <summary>OpenAI — sohbet ve embedding. Embedding'i başka sağlayıcı vermediği için kritik.</summary>
public sealed class OpenAiProvider : OpenAiCompatibleProvider
{
    private readonly IConfiguration _cfg;
    private readonly ILogger<OpenAiProvider> _log;

    public OpenAiProvider(IHttpClientFactory f, IConfiguration c, IAiSettingsSource s, ILogger<OpenAiProvider> l)
        : base(f, c, s, l) { _cfg = c; _log = l; }

    public override string Key => "openai";
    public override string Name => "OpenAI";
    protected override string DefaultBaseUrl => "https://api.openai.com/v1/";
    protected override string DefaultModel => "gpt-4o-mini";
    protected override string EnvironmentVariable => "OPENAI_API_KEY";
    // Eski yapılandırma "ChatModel" adını kullanıyordu; ikisini de kabul ediyoruz.
    protected override string[] ModelConfigKeys => new[] { "Ai:openai:Model", "Ai:openai:ChatModel" };

    public override bool SupportsEmbedding => true;

    public override async Task<float[]?> EmbedAsync(string text, string? model = null, CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(text)) return null;

        var embedModel = model ?? _cfg["Ai:openai:EmbeddingModel"] ?? "text-embedding-3-small";
        var http = CreateClient();

        using var req = new HttpRequestMessage(HttpMethod.Post, "embeddings");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ResolveApiKey());
        req.Content = JsonContent.Create(new { model = embedModel, input = text });

        try
        {
            using var resp = await http.SendAsync(req, ct);
            if (!resp.IsSuccessStatusCode)
            {
                _log.LogWarning("OpenAI embedding hatası: {Status}", resp.StatusCode);
                return null;
            }
            var json = await resp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
            var vector = json.GetProperty("data")[0].GetProperty("embedding");
            var arr = new float[vector.GetArrayLength()];
            var i = 0;
            foreach (var e in vector.EnumerateArray()) arr[i++] = e.GetSingle();
            return arr;
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "OpenAI embedding hatası");
            return null;
        }
    }
}

/// <summary>OpenRouter — tek anahtarla onlarca modele erişim; iyi bir yedek.</summary>
public sealed class OpenRouterProvider : OpenAiCompatibleProvider
{
    public OpenRouterProvider(IHttpClientFactory f, IConfiguration c, IAiSettingsSource s, ILogger<OpenRouterProvider> l)
        : base(f, c, s, l) { }

    public override string Key => "openrouter";
    public override string Name => "OpenRouter";
    protected override string DefaultBaseUrl => "https://openrouter.ai/api/v1/";
    protected override string DefaultModel => "meta-llama/llama-3.3-70b-instruct";
    protected override string EnvironmentVariable => "OPENROUTER_API_KEY";
}

/// <summary>DeepSeek — OpenAI uyumlu, ucuz.</summary>
public sealed class DeepSeekProvider : OpenAiCompatibleProvider
{
    public DeepSeekProvider(IHttpClientFactory f, IConfiguration c, IAiSettingsSource s, ILogger<DeepSeekProvider> l)
        : base(f, c, s, l) { }

    public override string Key => "deepseek";
    public override string Name => "DeepSeek";
    protected override string DefaultBaseUrl => "https://api.deepseek.com/v1/";
    protected override string DefaultModel => "deepseek-chat";
    protected override string EnvironmentVariable => "DEEPSEEK_API_KEY";
}

/// <summary>
/// Ollama — sunucuda yerel model. Anahtar istemez; yapılandırmada
/// <c>Ai:ollama:BaseUrl</c> yazılmışsa devreye girer, yazılmamışsa hiç denenmez.
/// </summary>
public sealed class OllamaProvider : OpenAiCompatibleProvider
{
    private readonly IConfiguration _cfg;

    public OllamaProvider(IHttpClientFactory f, IConfiguration c, IAiSettingsSource s, ILogger<OllamaProvider> l)
        : base(f, c, s, l) { _cfg = c; }

    public override string Key => "ollama";
    public override string Name => "Ollama";
    protected override string DefaultBaseUrl => "http://localhost:11434/v1/";
    protected override string DefaultModel => "llama3.1";
    protected override bool RequiresApiKey => false;

    // Yerel sunucu adresi yazılmadıysa sağlayıcıyı hazır sayma — yoksa zincir her seferinde
    // var olmayan bir adrese bağlanmayı deneyip gecikme yaratır.
    public override bool IsConfigured => !string.IsNullOrWhiteSpace(_cfg["Ai:ollama:BaseUrl"]);
}
