using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace GioNextB2C.Web.Services.Ai
{
    /// <summary>
    /// Faz 7 — Groq AI sağlayıcısı (Llama 3.3 70B varsayılan). OpenAI-uyumlu API endpoint kullanır.
    /// Embedding desteklemiyor; sadece Chat. Embed çağrısı OpenAI'ya yönlendirilmeli (veya null döner).
    /// </summary>
    public class GroqAiProvider : IAiProvider
    {
        private readonly HttpClient _http;
        private readonly string _defaultModel;
        private readonly ILogger<GroqAiProvider> _log;
        private readonly IConfiguration _cfg;
        private readonly AISettingsService _aiSettings;

        public string Name => "Groq";
        // DB ai.json'dan veya config'ten anahtar varsa configured
        public bool IsConfigured => !string.IsNullOrWhiteSpace(GetApiKey());

        public GroqAiProvider(IHttpClientFactory factory, IConfiguration cfg, ILogger<GroqAiProvider> log, AISettingsService aiSettings)
        {
            _http = factory.CreateClient("ai-groq");
            _cfg = cfg;
            _aiSettings = aiSettings;
            _defaultModel = cfg["Ai:Groq:Model"] ?? "llama-3.3-70b-versatile";
            _log = log;
            if (_http.BaseAddress == null) _http.BaseAddress = new Uri("https://api.groq.com/openai/v1/");
        }

        private string GetApiKey()
        {
            // 1. DB ai.json (admin /manager/aisettings ekranından girilir)
            try
            {
                var s = _aiSettings.Load();
                if (s?.Providers != null && s.Providers.TryGetValue("groq", out var p) && p.Active && !string.IsNullOrWhiteSpace(p.ApiKey))
                    return p.ApiKey;
            }
            catch { }
            // 2. appsettings.json fallback
            return _cfg["Ai:Groq:ApiKey"] ?? Environment.GetEnvironmentVariable("GROQ_API_KEY") ?? "";
        }

        public async Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string model = null, double temperature = 0.7)
        {
            if (!IsConfigured)
                return new AiChatResult { Success = false, Error = "Groq API key tanımlı değil. appsettings.json: Ai:Groq:ApiKey", Content = "[AI yapılandırılmamış]" };

            var req = new HttpRequestMessage(HttpMethod.Post, "chat/completions");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", GetApiKey());
            req.Content = JsonContent.Create(new
            {
                model = model ?? _defaultModel,
                temperature,
                messages = ToOpenAiMessages(messages)
            });

            try
            {
                var resp = await _http.SendAsync(req);
                if (!resp.IsSuccessStatusCode)
                {
                    var err = await resp.Content.ReadAsStringAsync();
                    _log.LogWarning("Groq error: {Status} {Body}", resp.StatusCode, err);
                    return new AiChatResult { Success = false, Error = $"{resp.StatusCode}: {err}" };
                }
                var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
                var content = json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                int? prompt = json.TryGetProperty("usage", out var u) && u.TryGetProperty("prompt_tokens", out var pt) ? pt.GetInt32() : null;
                int? compl = u.ValueKind != JsonValueKind.Undefined && u.TryGetProperty("completion_tokens", out var ct) ? ct.GetInt32() : null;
                return new AiChatResult { Success = true, Content = content, Model = model ?? _defaultModel, PromptTokens = prompt, CompletionTokens = compl };
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Groq ChatAsync exception");
                return new AiChatResult { Success = false, Error = ex.Message };
            }
        }

        public Task<float[]> EmbedAsync(string text, string model = null)
        {
            // Groq embedding desteklemiyor; OpenAI provider'a yönlendirilmeli.
            return Task.FromResult<float[]>(null);
        }

        private static object[] ToOpenAiMessages(IList<AiChatMessage> messages)
        {
            var list = new List<object>();
            foreach (var m in messages) list.Add(new { role = m.Role, content = m.Content });
            return list.ToArray();
        }
    }
}
