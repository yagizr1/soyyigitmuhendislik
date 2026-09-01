using System.Collections.Generic;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Services.Ai
{
    /// <summary>
    /// Faz 7 — Çoklu sağlayıcılı AI altyapısı. Groq (chat), OpenAI (embedding) varsayılan.
    /// Provider abstraction sayesinde Anthropic/Claude veya local llm sonradan eklenebilir.
    /// </summary>
    public interface IAiProvider
    {
        string Name { get; }
        bool IsConfigured { get; }
        Task<AiChatResult> ChatAsync(IList<AiChatMessage> messages, string model = null, double temperature = 0.7);
        Task<float[]> EmbedAsync(string text, string model = null);
    }

    public class AiChatMessage
    {
        public string Role { get; set; } // "system" | "user" | "assistant" | "tool"
        public string Content { get; set; }
    }

    public class AiChatResult
    {
        public string Content { get; set; }
        public string Model { get; set; }
        public int? PromptTokens { get; set; }
        public int? CompletionTokens { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
}
