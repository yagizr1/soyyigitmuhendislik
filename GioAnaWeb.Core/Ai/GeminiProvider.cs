using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GioAnaWeb.Core.Ai;

/// <summary>
/// Google Gemini. Kendi gövde biçimi var: roller <c>user</c>/<c>model</c>, metinler
/// <c>parts[].text</c> içinde, anahtar sorgu dizesinde. Embedding de destekler.
/// </summary>
public sealed class GeminiProvider : IAiProvider
{
    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _cfg;
    private readonly IAiSettingsSource _settings;
    private readonly ILogger<GeminiProvider> _log;

    public GeminiProvider(IHttpClientFactory factory, IConfiguration cfg,
                          IAiSettingsSource settings, ILogger<GeminiProvider> log)
    {
        _factory = factory; _cfg = cfg; _settings = settings; _log = log;
    }

    public string Key => "gemini";
    public string Name => "Gemini";
    public bool SupportsEmbedding => true;
    public bool IsConfigured => !string.IsNullOrWhiteSpace(ResolveApiKey());

    private string ResolveApiKey()
    {
        var panel = _settings.Get(Key);
        if (panel != null && panel.Active && !string.IsNullOrWhiteSpace(panel.ApiKey)) return panel.ApiKey;
        var cfg = _cfg["Ai:gemini:ApiKey"];
        if (!string.IsNullOrWhiteSpace(cfg)) return cfg!;
        return Environment.GetEnvironmentVariable("GEMINI_API_KEY") ?? "";
    }

    private string ResolveModel(string? explicitModel)
    {
        if (!string.IsNullOrWhiteSpace(explicitModel)) return explicitModel!;
        var panel = _settings.Get(Key);
        if (panel != null && panel.Active && !string.IsNullOrWhiteSpace(panel.Model)) return panel.Model;
        return _cfg["Ai:gemini:Model"] ?? "gemini-2.0-flash";
    }

    private HttpClient Client()
    {
        var http = _factory.CreateClient($"ai-{Key}");
        if (http.BaseAddress == null)
            http.BaseAddress = new Uri(_cfg["Ai:gemini:BaseUrl"] ?? "https://generativelanguage.googleapis.com/v1beta/");
        return http;
    }

    public async Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string? model = null,
                                              double temperature = 0.7, CancellationToken ct = default)
    {
        if (!IsConfigured) return AiChatResult.Fail("Gemini anahtarı tanımlı değil (Ai:gemini:ApiKey).", Name);

        var chosen = ResolveModel(model);
        var system = string.Join("\n\n", messages.Where(m => m.Role == "system").Select(m => m.Content));
        var contents = messages.Where(m => m.Role != "system").Select(m => new
        {
            role = m.Role == "assistant" ? "model" : "user",
            parts = new[] { new { text = m.Content } }
        }).ToArray();

        var body = new
        {
            contents,
            systemInstruction = string.IsNullOrWhiteSpace(system)
                ? null
                : new { parts = new[] { new { text = system } } },
            generationConfig = new { temperature }
        };

        var http = Client();
        const int maxAttempts = 3;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            // Anahtar sorgu dizesinde gider; bu adres hiçbir yere loglanmıyor.
            var url = $"models/{chosen}:generateContent?key={Uri.EscapeDataString(ResolveApiKey())}";
            try
            {
                using var resp = await http.PostAsJsonAsync(url, body, new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                }, ct);

                if (resp.StatusCode == HttpStatusCode.TooManyRequests && attempt < maxAttempts)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(1500 * attempt), ct);
                    continue;
                }

                if (!resp.IsSuccessStatusCode)
                {
                    _log.LogWarning("Gemini hata: {Status}", resp.StatusCode);
                    return AiChatResult.Fail($"{Name}: {(int)resp.StatusCode} {resp.StatusCode}", Name);
                }

                var json = await resp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
                var text = string.Concat(json.GetProperty("candidates")[0].GetProperty("content")
                    .GetProperty("parts").EnumerateArray()
                    .Where(p => p.TryGetProperty("text", out _))
                    .Select(p => p.GetProperty("text").GetString()));

                int? inTok = null, outTok = null;
                if (json.TryGetProperty("usageMetadata", out var u) && u.ValueKind == JsonValueKind.Object)
                {
                    if (u.TryGetProperty("promptTokenCount", out var pt) && pt.TryGetInt32(out var p)) inTok = p;
                    if (u.TryGetProperty("candidatesTokenCount", out var cta) && cta.TryGetInt32(out var c)) outTok = c;
                }

                return new AiChatResult
                {
                    Success = true, Content = text, Model = chosen, Provider = Name,
                    PromptTokens = inTok, CompletionTokens = outTok
                };
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
            catch (Exception ex)
            {
                _log.LogError(ex, "Gemini ChatAsync hatası");
                if (attempt == maxAttempts) return AiChatResult.Fail($"{Name}: {ex.Message}", Name);
                await Task.Delay(TimeSpan.FromMilliseconds(700 * attempt), ct);
            }
        }

        return AiChatResult.Fail($"{Name}: istek {maxAttempts} denemede tamamlanamadı.", Name);
    }

    public async Task<float[]?> EmbedAsync(string text, string? model = null, CancellationToken ct = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(text)) return null;

        var embedModel = model ?? _cfg["Ai:gemini:EmbeddingModel"] ?? "text-embedding-004";
        var url = $"models/{embedModel}:embedContent?key={Uri.EscapeDataString(ResolveApiKey())}";

        try
        {
            using var resp = await Client().PostAsJsonAsync(url, new
            {
                model = $"models/{embedModel}",
                content = new { parts = new[] { new { text } } }
            }, ct);

            if (!resp.IsSuccessStatusCode)
            {
                _log.LogWarning("Gemini embedding hatası: {Status}", resp.StatusCode);
                return null;
            }

            var json = await resp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
            var values = json.GetProperty("embedding").GetProperty("values");
            var arr = new float[values.GetArrayLength()];
            var i = 0;
            foreach (var v in values.EnumerateArray()) arr[i++] = v.GetSingle();
            return arr;
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Gemini embedding hatası");
            return null;
        }
    }
}
