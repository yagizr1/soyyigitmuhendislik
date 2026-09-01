using System;
using System.Collections.Generic;
using System.Linq;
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
    /// Faz 7 — OpenAI sağlayıcısı. Chat (gpt-4o-mini default) + Embedding (text-embedding-3-small).
    /// Plan'a göre embedding burada, chat Groq'ta — ama bu sınıf ikisini de destekler (yedek).
    /// </summary>
    public class OpenAiProvider : IAiProvider
    {
        private readonly HttpClient _http;
        private readonly string _chatModel;
        private readonly string _embedModel;
        private readonly ILogger<OpenAiProvider> _log;
        private readonly IConfiguration _cfg;
        private readonly AISettingsService _aiSettings;

        public string Name => "OpenAI";
        public bool IsConfigured => !string.IsNullOrWhiteSpace(GetApiKey());

        public OpenAiProvider(IHttpClientFactory factory, IConfiguration cfg, ILogger<OpenAiProvider> log, AISettingsService aiSettings)
        {
            _http = factory.CreateClient("ai-openai");
            _cfg = cfg;
            _aiSettings = aiSettings;
            _chatModel = cfg["Ai:OpenAi:ChatModel"] ?? "gpt-4o-mini";
            _embedModel = cfg["Ai:OpenAi:EmbeddingModel"] ?? "text-embedding-3-small";
            _log = log;
            if (_http.BaseAddress == null) _http.BaseAddress = new Uri("https://api.openai.com/v1/");
        }

        private string GetApiKey()
        {
            try
            {
                var s = _aiSettings.Load();
                if (s?.Providers != null && s.Providers.TryGetValue("openai", out var p) && p.Active && !string.IsNullOrWhiteSpace(p.ApiKey))
                    return p.ApiKey;
            }
            catch { }
            return _cfg["Ai:OpenAi:ApiKey"] ?? Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "";
        }

        public async Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string model = null, double temperature = 0.7)
        {
            if (!IsConfigured) return new AiChatResult { Success = false, Error = "OpenAI API key tanımlı değil." };

            var req = new HttpRequestMessage(HttpMethod.Post, "chat/completions");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", GetApiKey());
            req.Content = JsonContent.Create(new
            {
                model = model ?? _chatModel,
                temperature,
                messages = messages.Select(m => new { role = m.Role, content = m.Content }).ToArray()
            });
            try
            {
                var resp = await _http.SendAsync(req);
                if (!resp.IsSuccessStatusCode)
                {
                    var err = await resp.Content.ReadAsStringAsync();
                    return new AiChatResult { Success = false, Error = $"{resp.StatusCode}: {err}" };
                }
                var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
                var content = json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
                return new AiChatResult { Success = true, Content = content, Model = model ?? _chatModel };
            }
            catch (Exception ex) { return new AiChatResult { Success = false, Error = ex.Message }; }
        }

        public async Task<float[]> EmbedAsync(string text, string model = null)
        {
            if (!IsConfigured || string.IsNullOrWhiteSpace(text)) return null;

            var req = new HttpRequestMessage(HttpMethod.Post, "embeddings");
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", GetApiKey());
            req.Content = JsonContent.Create(new { model = model ?? _embedModel, input = text });
            try
            {
                var resp = await _http.SendAsync(req);
                if (!resp.IsSuccessStatusCode) { _log.LogWarning("OpenAI embed err: {Status}", resp.StatusCode); return null; }
                var json = await resp.Content.ReadFromJsonAsync<JsonElement>();
                var embeddingElem = json.GetProperty("data")[0].GetProperty("embedding");
                var arr = new float[embeddingElem.GetArrayLength()];
                int i = 0;
                foreach (var e in embeddingElem.EnumerateArray()) arr[i++] = e.GetSingle();
                return arr;
            }
            catch (Exception ex) { _log.LogError(ex, "OpenAI embed exception"); return null; }
        }
    }
}
