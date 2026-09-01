using System.Collections.Generic;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Services.Ai
{
    /// <summary>
    /// Faz 7 — Chat → Groq, Embed → OpenAI yönlendirir. Tek nokta DI:
    /// `IAiRouter` inject ediyoruz, alttaki provider seçimini biz hallediyoruz.
    /// </summary>
    public interface IAiRouter
    {
        Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string model = null, double temperature = 0.7);
        Task<float[]> EmbedAsync(string text);
        bool IsChatReady();
        bool IsEmbedReady();
    }

    public class AiRouter : IAiRouter
    {
        private readonly GroqAiProvider _groq;
        private readonly OpenAiProvider _openai;

        public AiRouter(GroqAiProvider groq, OpenAiProvider openai)
        {
            _groq = groq;
            _openai = openai;
        }

        public Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string model = null, double temperature = 0.7)
        {
            // Groq tercih, yoksa OpenAI fallback
            if (_groq.IsConfigured) return _groq.ChatAsync(messages, model, temperature);
            if (_openai.IsConfigured) return _openai.ChatAsync(messages, model, temperature);
            return Task.FromResult(new AiChatResult { Success = false, Error = "Hiçbir AI sağlayıcı yapılandırılmamış (Ai:Groq:ApiKey veya Ai:OpenAi:ApiKey)." });
        }

        public Task<float[]> EmbedAsync(string text)
        {
            if (_openai.IsConfigured) return _openai.EmbedAsync(text);
            return Task.FromResult<float[]>(null);
        }

        public bool IsChatReady() => _groq.IsConfigured || _openai.IsConfigured;
        public bool IsEmbedReady() => _openai.IsConfigured;
    }
}
