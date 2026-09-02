using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GioAnaWeb.Core.Ai;

/// <summary>
/// Anthropic (Claude). OpenAI uyumlu değil: sistem mesajı ayrı bir alanda gider,
/// kimlik doğrulama <c>x-api-key</c> başlığıyla yapılır ve yanıt <c>content[]</c> dizisidir.
/// Bu yüzden ortak tabandan değil, doğrudan arayüzden türüyor.
/// </summary>
public sealed class AnthropicProvider : IAiProvider
{
    private const string ApiVersion = "2023-06-01";

    private readonly IHttpClientFactory _factory;
    private readonly IConfiguration _cfg;
    private readonly IAiSettingsSource _settings;
    private readonly ILogger<AnthropicProvider> _log;

    public AnthropicProvider(IHttpClientFactory factory, IConfiguration cfg,
                             IAiSettingsSource settings, ILogger<AnthropicProvider> log)
    {
        _factory = factory; _cfg = cfg; _settings = settings; _log = log;
    }

    public string Key => "anthropic";
    public string Name => "Anthropic";
    public bool SupportsEmbedding => false;
    public bool IsConfigured => !string.IsNullOrWhiteSpace(ResolveApiKey());

    private string ResolveApiKey()
    {
        var panel = _settings.Get(Key);
        if (panel != null && panel.Active && !string.IsNullOrWhiteSpace(panel.ApiKey)) return panel.ApiKey;
        var cfg = _cfg["Ai:anthropic:ApiKey"];
        if (!string.IsNullOrWhiteSpace(cfg)) return cfg!;
        return Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY") ?? "";
    }

    private string ResolveModel(string? explicitModel)
    {
        if (!string.IsNullOrWhiteSpace(explicitModel)) return explicitModel!;
        var panel = _settings.Get(Key);
        if (panel != null && panel.Active && !string.IsNullOrWhiteSpace(panel.Model)) return panel.Model;
        return _cfg["Ai:anthropic:Model"] ?? "claude-sonnet-5";
    }

    public async Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string? model = null,
                                              double temperature = 0.7, CancellationToken ct = default)
    {
        if (!IsConfigured) return AiChatResult.Fail("Anthropic anahtarı tanımlı değil (Ai:anthropic:ApiKey).", Name);

        var http = _factory.CreateClient($"ai-{Key}");
        if (http.BaseAddress == null)
            http.BaseAddress = new Uri(_cfg["Ai:anthropic:BaseUrl"] ?? "https://api.anthropic.com/v1/");

        // Sistem mesajları gövdenin "system" alanında toplanır, geri kalanı sırayla mesaj dizisine gider.
        var system = string.Join("\n\n", messages.Where(m => m.Role == "system").Select(m => m.Content));
        var turns = messages.Where(m => m.Role != "system")
                            .Select(m => new { role = m.Role == "assistant" ? "assistant" : "user", content = m.Content })
                            .ToArray();

        var chosen = ResolveModel(model);
        const int maxAttempts = 3;

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            using var req = new HttpRequestMessage(HttpMethod.Post, "messages");
            req.Headers.Add("x-api-key", ResolveApiKey());
            req.Headers.Add("anthropic-version", ApiVersion);
            req.Content = JsonContent.Create(new
            {
                model = chosen,
                max_tokens = 4096,
                temperature,
                system = string.IsNullOrWhiteSpace(system) ? null : system,
                messages = turns
            }, options: new JsonSerializerOptions { DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull });

            try
            {
                using var resp = await http.SendAsync(req, ct);

                if (resp.StatusCode == HttpStatusCode.TooManyRequests && attempt < maxAttempts)
                {
                    await Task.Delay(TimeSpan.FromMilliseconds(1500 * attempt), ct);
                    continue;
                }

                if (!resp.IsSuccessStatusCode)
                {
                    _log.LogWarning("Anthropic hata: {Status}", resp.StatusCode);
                    return AiChatResult.Fail($"{Name}: {(int)resp.StatusCode} {resp.StatusCode}", Name);
                }

                var json = await resp.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);

                // content[] bloklarından yalnızca metin olanları birleştir.
                var text = string.Concat(json.GetProperty("content").EnumerateArray()
                    .Where(b => b.TryGetProperty("type", out var t) && t.GetString() == "text")
                    .Select(b => b.GetProperty("text").GetString()));

                int? inTok = null, outTok = null;
                if (json.TryGetProperty("usage", out var u) && u.ValueKind == JsonValueKind.Object)
                {
                    if (u.TryGetProperty("input_tokens", out var it) && it.TryGetInt32(out var i)) inTok = i;
                    if (u.TryGetProperty("output_tokens", out var ot) && ot.TryGetInt32(out var o)) outTok = o;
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
                _log.LogError(ex, "Anthropic ChatAsync hatası");
                if (attempt == maxAttempts) return AiChatResult.Fail($"{Name}: {ex.Message}", Name);
                await Task.Delay(TimeSpan.FromMilliseconds(700 * attempt), ct);
            }
        }

        return AiChatResult.Fail($"{Name}: istek {maxAttempts} denemede tamamlanamadı.", Name);
    }

    public Task<float[]?> EmbedAsync(string text, string? model = null, CancellationToken ct = default)
        => Task.FromResult<float[]?>(null);
}
