using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using GioWeb.Data;

namespace GioWeb.Services;

public class GroqAiService
{
    private readonly string _configApiKey;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;

    private const string ApiUrl = "https://api.groq.com/openai/v1/chat/completions";
    private const string DefaultModel = "llama-3.3-70b-versatile";

    public GroqAiService(IConfiguration config, IHttpClientFactory httpClientFactory, IDbContextFactory<GioWebDbContext> dbFactory)
    {
        _configApiKey = config["GroqApiKey"] ?? "";
        _httpClientFactory = httpClientFactory;
        _dbFactory = dbFactory;
    }

    private async Task<string> GetApiKeyAsync()
    {
        try
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            var dbKey = await db.SiteSettings
                .Where(x => x.Key == "groq_api_key")
                .Select(x => x.Value)
                .FirstOrDefaultAsync();

            if (!string.IsNullOrWhiteSpace(dbKey))
                return dbKey;
        }
        catch { /* fallback to config */ }

        return _configApiKey;
    }

    /// <summary>Metni hedef dile çevirir.</summary>
    public async Task<string> TranslateAsync(string text, string targetLanguage)
    {
        if (string.IsNullOrWhiteSpace(text)) return text;

        var systemPrompt = $"You are a professional translator. Translate the given text to {targetLanguage}. " +
                          "Provide ONLY the translation. No explanations, no quotes.";

        return await ChatAsync(systemPrompt, text);
    }

    /// <summary>Blog yazısı içeriği üretir.</summary>
    public async Task<string> GenerateBlogContentAsync(string topic, string keywords, string language = "Turkish")
    {
        var systemPrompt = $"You are a professional content writer specialized in office furniture, custom furniture production, and interior architecture. " +
                          $"Write in {language}. Create engaging, SEO-friendly blog content.";

        var userPrompt = $"Write a detailed blog post about: {topic}\n" +
                        $"Keywords to include: {keywords}\n" +
                        "The article should be well-structured with headings, at least 500 words, informative and professional.";

        return await ChatAsync(systemPrompt, userPrompt);
    }

    /// <summary>Ürün açıklaması üretir.</summary>
    public async Task<string> GenerateProductDescriptionAsync(string productName, string features, string language = "Turkish")
    {
        var systemPrompt = $"You are a professional copywriter for a premium office furniture company. " +
                          $"Write in {language}. Create compelling product descriptions.";

        var userPrompt = $"Write a professional product description for: {productName}\n" +
                        $"Features: {features}\n" +
                        "The description should be persuasive, highlight quality and design, between 100-200 words.";

        return await ChatAsync(systemPrompt, userPrompt);
    }

    /// <summary>SEO meta açıklaması üretir.</summary>
    public async Task<string> GenerateMetaDescriptionAsync(string pageContent, string language = "Turkish")
    {
        var systemPrompt = $"You are an SEO specialist. Write in {language}. " +
                          "Generate a compelling meta description (max 160 chars) for the given content.";

        return await ChatAsync(systemPrompt, $"Content: {pageContent}");
    }

    /// <summary>Metni birden fazla dile tek seferde çevirir (Rate limit optimizasyonu için).</summary>
    public async Task<Dictionary<string, string>> TranslateBulkAsync(string text, string[] targetLanguages)
    {
        var results = new Dictionary<string, string>();
        if (string.IsNullOrWhiteSpace(text) || targetLanguages == null || targetLanguages.Length == 0) return results;

        var langList = string.Join(", ", targetLanguages);
        var systemPrompt = "You are a professional translator. Translate the given Turkish text to ALL of the following languages: " + langList + ". " +
                          "You MUST provide a translation for EVERY language listed. Do NOT skip any language. " +
                          "Respond ONLY with a valid JSON object where keys are the exact language names and values are the translations. " +
                          "Do NOT add any explanation, markdown formatting, or extra text. " +
                          "Example for 3 languages: {\"English\": \"Hello\", \"German\": \"Hallo\", \"French\": \"Bonjour\"}";

        var userPrompt = $"Translate this Turkish text to ALL {targetLanguages.Length} languages ({langList}):\n\n{text}";
        
        var jsonResponse = await ChatAsync(systemPrompt, userPrompt);
        try
        {
            // Clean markdown wrapping if AI returned it
            var cleanJson = jsonResponse.Trim();
            if (cleanJson.StartsWith("```json")) cleanJson = cleanJson.Substring(7);
            if (cleanJson.StartsWith("```")) cleanJson = cleanJson.Substring(3);
            if (cleanJson.EndsWith("```")) cleanJson = cleanJson.Substring(0, cleanJson.Length - 3);
            cleanJson = cleanJson.Trim();
            
            // Extract JSON object if there's leading/trailing text
            var startIdx = cleanJson.IndexOf('{');
            var endIdx = cleanJson.LastIndexOf('}');
            if (startIdx >= 0 && endIdx > startIdx)
            {
                cleanJson = cleanJson.Substring(startIdx, endIdx - startIdx + 1);
            }
            
            var dictionary = JsonSerializer.Deserialize<Dictionary<string, string>>(cleanJson);
            if (dictionary != null) return dictionary;
        }
        catch { /* Fallback or logging */ }

        return results;
    }

    /// <summary>Genel AI sohbet (Alias for ChatAsync).</summary>
    public virtual async Task<string> GetChatResponseAsync(string userMessage)
    {
        return await ChatAsync("You are a helpful assistant.", userMessage);
    }

    /// <summary>Genel AI sohbet.</summary>
    public async Task<string> ChatAsync(string systemPrompt, string userMessage)
    {
        var apiKey = await GetApiKeyAsync();
        if (string.IsNullOrWhiteSpace(apiKey)) return "[API anahtarı tanımlı değil]";

        int retryCount = 0;
        const int maxRetries = 3;

        while (retryCount < maxRetries)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

                var requestBody = new
                {
                    model = DefaultModel,
                    messages = new[]
                    {
                        new { role = "system", content = systemPrompt },
                        new { role = "user", content = userMessage }
                    },
                    temperature = 0.3,
                    max_tokens = 4096
                };

                var response = await client.PostAsync(ApiUrl,
                    new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json"));

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(json);
                    return doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString()?.Trim() ?? "[Yanıt alınamadı]";
                }
                
                if ((int)response.StatusCode == 429) // Too Many Requests
                {
                    retryCount++;
                    if (retryCount < maxRetries)
                    {
                        await Task.Delay(1500 * retryCount); // Giderek artan bekleme süresi
                        continue;
                    }
                }

                return $"[Hata: {response.StatusCode}]";
            }
            catch (Exception ex)
            {
                if (retryCount >= maxRetries - 1) return $"[Hata: {ex.Message}]";
                retryCount++;
                await Task.Delay(1000);
            }
        }
        return "[Hata: Maksimum deneme sayısına ulaşıldı]";
    }

    /// <summary>Admin asistan sohbeti.</summary>
    public async Task<string> AssistantChatAsync(string userMessage)
    {
        var systemPrompt = "Sen GioWeb yönetim paneli AI asistanısın. " +
                          "Ofis mobilyası satışı, özel tasarım üretimi ve iç mimari hizmeti veren bir firmanın admin panelinde çalışıyorsun. " +
                          "Kullanıcıya içerik üretimi, çeviri, SEO önerileri ve genel sorularında yardımcı ol. " +
                          "Türkçe ve diğer dillerde yanıt verebilirsin. Profesyonel ve yardımsever ol.";

        return await ChatAsync(systemPrompt, userMessage);
    }

    /// <summary>Web sitesinden metin içeriği çeker.</summary>
    public async Task<string> ScrapeWebsiteAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return "";
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8");
            client.DefaultRequestHeaders.Add("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
            
            var html = await client.GetStringAsync(url);
            
            // Gereksiz bölümleri temizle
            var text = System.Text.RegularExpressions.Regex.Replace(html, "<script.*?</script>", "", System.Text.RegularExpressions.RegexOptions.Singleline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            text = System.Text.RegularExpressions.Regex.Replace(text, "<style.*?</style>", "", System.Text.RegularExpressions.RegexOptions.Singleline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            text = System.Text.RegularExpressions.Regex.Replace(text, "<nav.*?</nav>", "", System.Text.RegularExpressions.RegexOptions.Singleline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            text = System.Text.RegularExpressions.Regex.Replace(text, "<footer.*?</footer>", "", System.Text.RegularExpressions.RegexOptions.Singleline | System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            
            // HTML etiketlerini temizle ama blok etiketleri arasına boşluk koy
            text = System.Text.RegularExpressions.Regex.Replace(text, "<(div|p|br|tr|td|li|h1|h2|h3|h4|h5|h6).*?>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            text = System.Text.RegularExpressions.Regex.Replace(text, "<.*?>", " ");
            
            text = System.Net.WebUtility.HtmlDecode(text);
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\n\s*\n", "\n").Trim(); // Boş satırları düzenle
            text = System.Text.RegularExpressions.Regex.Replace(text, @" +", " "); // Fazla boşlukları temizle
            
            // 15000 karakter içeriğin %80-90'ını kapsayacaktır (modern LLM'ler için uygun)
            return text.Length > 15000 ? text.Substring(0, 15000) : text;
        }
        catch (Exception ex)
        {
            return $"[Web sitesine erişilemedi: {ex.Message}]";
        }
    }

    /// <summary>Web sitesinden ürün bilgilerini ayıklar ve Türkçe bir açıklama üretir.</summary>
    public async Task<string> GetProductInfoFromUrlAsync(string productName, string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return "";

        var scrapedText = await ScrapeWebsiteAsync(url);
        if (string.IsNullOrWhiteSpace(scrapedText) || scrapedText.StartsWith("[")) return scrapedText;

        var systemPrompt = "You are an expert product content researcher. " +
                          "Your task is to find information about the specified product from the provided text and write a professional product description in Turkish. " +
                          "If the product is not found, summarize the general brand/collection info instead. " +
                          "Return ONLY the professional Turkish description.";

        var userPrompt = $"Product Name: {productName}\n" +
                        $"Website Content: {scrapedText}\n\n" +
                        "Extract and write a professional Turkish description for this product based on the content above.";

        return await ChatAsync(systemPrompt, userPrompt);
    }
}
