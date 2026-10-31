using System.Text.Json;
using GioAnaWeb.Core.Ai;

namespace GioWeb.Services;

/// <summary>
/// Kurumsal sitenin AI yüzü.
///
/// Eskiden burada doğrudan Groq'a HTTP atan 267 satır vardı: tek sağlayıcı, sabit model,
/// Groq'un kotası dolduğunda sitenin tüm AI özellikleri ölüyordu. Gövde artık ortak katmana
/// (<see cref="IAiRouter"/>) devrediliyor — Groq, OpenAI, Anthropic, Gemini, OpenRouter,
/// DeepSeek ve Ollama aynı zincirde, 429 için artan bekleme ve günlük kota da orada.
///
/// Sınıfın dışa açık imzaları bilerek korundu: 13 çağıran dosyanın (ProductEdit, Categories,
/// BlogEdit, PageEdit, Sliders, Collections, AnnouncementEditDialog, AboutEdit, ProjectSectors,
/// Settings, PublicLayout, Public/ProductDetail, Admin/AiChat) tek satırı değişmedi.
/// </summary>
public class GroqAiService
{
    private readonly IAiRouter _router;
    private readonly IHttpClientFactory _httpClientFactory;

    public GroqAiService(IAiRouter router, IHttpClientFactory httpClientFactory)
    {
        _router = router;
        _httpClientFactory = httpClientFactory;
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

    /// <summary>SEO başlık + meta açıklama paketi üretir (Google SERP odaklı).</summary>
    public async Task<(string Title, string Description)> GenerateSeoPackageAsync(
        string pageName, string? pageContent, string pageType, string language = "Turkish")
    {
        var systemPrompt =
            $"You are a senior SEO specialist for a premium furniture / B2B catalog site. Write in {language}. " +
            "Respond ONLY with valid JSON: {\"title\":\"...\",\"description\":\"...\"}. " +
            "title: max 60 characters, include primary keyword + brand feel, no clickbait. " +
            "description: 140-155 characters, persuasive, include a soft CTA, no quotes.";

        var userPrompt =
            $"Page type: {pageType}\nName: {pageName}\nContent summary: {pageContent ?? pageName}";

        var raw = await ChatAsync(systemPrompt, userPrompt);
        try
        {
            var json = ExtractJsonObject(raw);
            using var doc = JsonDocument.Parse(json);
            var title = doc.RootElement.TryGetProperty("title", out var t) ? t.GetString() ?? pageName : pageName;
            var desc = doc.RootElement.TryGetProperty("description", out var d) ? d.GetString() ?? "" : "";
            return (title.Trim(), desc.Trim());
        }
        catch
        {
            var fallbackDesc = await GenerateMetaDescriptionAsync($"{pageName}. {pageContent}", language);
            return (pageName.Length > 60 ? pageName[..60] : pageName, fallbackDesc.Trim());
        }
    }

    /// <summary>Metni birden fazla dile tek seferde çevirir (hız sınırından kaçınmak için).</summary>
    public async Task<Dictionary<string, string>> TranslateBulkAsync(string text, string[] targetLanguages)
    {
        var results = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(text) || targetLanguages == null || targetLanguages.Length == 0) return results;

        var langList = string.Join(", ", targetLanguages);
        var systemPrompt = "You are a professional translator. Translate the given Turkish text to ALL of the following languages: " + langList + ". " +
                          "You MUST provide a translation for EVERY language listed. Do NOT skip any language. " +
                          "Respond ONLY with a valid JSON object where keys are the exact language names given above and values are the translations. " +
                          "Do NOT add any explanation, markdown formatting, or extra text. " +
                          "Example for 3 languages: {\"English\": \"Hello\", \"German\": \"Hallo\", \"French\": \"Bonjour\"}";

        var userPrompt = $"Translate this Turkish text to ALL {targetLanguages.Length} languages ({langList}):\n\n{text}";

        var jsonResponse = await ChatAsync(systemPrompt, userPrompt);

        try
        {
            var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(ExtractJsonObject(jsonResponse));
            if (parsed == null) return results;

            foreach (var kv in parsed) results[kv.Key] = kv.Value;

            // Çağıran taraf sözlüğü kendi dil adıyla arıyor ("Deutsch", "Español"…) ama model
            // İngilizce karşılığını döndürebiliyor ("German", "Spanish") — bu durumda çeviri
            // sessizce kayboluyordu. İstenen adı bulamayanlar için eş ad köprüsü kuruyoruz.
            foreach (var requested in targetLanguages)
            {
                if (results.ContainsKey(requested)) continue;
                var alias = AliasesFor(requested).FirstOrDefault(a => results.ContainsKey(a));
                if (alias != null) results[requested] = results[alias];
            }

            return results;
        }
        catch
        {
            return results;
        }
    }

    /// <summary>Bir dil adının bilinen diğer yazımları (yerel ad ↔ İngilizce ad).</summary>
    private static IEnumerable<string> AliasesFor(string language)
    {
        var pairs = new[]
        {
            new[] { "English", "İngilizce", "Ingilizce" },
            new[] { "German", "Deutsch", "Almanca" },
            new[] { "French", "Français", "Francais", "Fransızca" },
            new[] { "Spanish", "Español", "Espanol", "İspanyolca" },
            new[] { "Italian", "Italiano", "İtalyanca" },
            new[] { "Portuguese", "Português", "Portugues", "Portekizce" },
            new[] { "Arabic", "العربية", "Arapça" },
            new[] { "Russian", "Русский", "Rusça" },
            new[] { "Turkish", "Türkçe", "Turkce" },
        };

        foreach (var group in pairs)
            if (group.Any(g => string.Equals(g, language, StringComparison.OrdinalIgnoreCase)))
                return group.Where(g => !string.Equals(g, language, StringComparison.OrdinalIgnoreCase));

        return Array.Empty<string>();
    }

    /// <summary>Model yanıtından JSON gövdesini ayıklar (```json sarmalı ve önek/sonek metni eler).</summary>
    private static string ExtractJsonObject(string raw)
    {
        var s = (raw ?? "").Trim();
        if (s.StartsWith("```json")) s = s.Substring(7);
        else if (s.StartsWith("```")) s = s.Substring(3);
        if (s.EndsWith("```")) s = s.Substring(0, s.Length - 3);
        s = s.Trim();

        var start = s.IndexOf('{');
        var end = s.LastIndexOf('}');
        return start >= 0 && end > start ? s.Substring(start, end - start + 1) : s;
    }

    /// <summary>Genel AI sohbet (ChatAsync için kısayol).</summary>
    public virtual async Task<string> GetChatResponseAsync(string userMessage)
        => await ChatAsync("You are a helpful assistant.", userMessage);

    /// <summary>
    /// Genel AI sohbet. Hata durumunda köşeli parantezli kısa bir metin döner —
    /// çağıranların hepsi doğrudan ekrana bastığı için bu biçim korundu.
    /// </summary>
    public async Task<string> ChatAsync(string systemPrompt, string userMessage)
    {
        var messages = new List<AiChatMessage>
        {
            new() { Role = "system", Content = systemPrompt },
            new() { Role = "user", Content = userMessage }
        };

        // 0.3: içerik üretiminde tutarlılık, yaratıcılıktan önce gelir (eski davranış).
        var result = await _router.ChatAsync(messages, temperature: 0.3);

        if (!result.Success) return $"[Hata: {result.Error}]";
        return (result.Content ?? "").Trim() is { Length: > 0 } text ? text : "[Yanıt alınamadı]";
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

    /// <summary>Ziyaretçi analitikleri için AI içgörü / soru-cevap.</summary>
    public async Task<string> AnalyticsInsightAsync(string question, string dataContext)
    {
        var systemPrompt =
            "Sen bir e-ticaret / B2B katalog sitesi için kıdemli dijital pazarlama ve web analitik danışmanısın. " +
            "Yanıtlarını Türkçe, net ve aksiyon odaklı ver. Verilen istatistik özetine dayan; " +
            "veride olmayan sayıları uydurma. Kısa paragraflar ve madde işaretleri kullan. " +
            "Gerekirse dönüşüm, bounce, cihaz dağılımı ve CTA (teklif/WhatsApp/destek) önerileri sun.";

        var user = $"Veri özeti:\n{dataContext}\n\nSoru:\n{question}";
        return await ChatAsync(systemPrompt, user);
    }

    /// <summary>Web sitesinden metin içeriği çeker. (GioWeb'e özgü — içe aktarma akışı kullanıyor.)</summary>
    public async Task<string> ScrapeWebsiteAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return "";
        try
        {
            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8");
            client.DefaultRequestHeaders.Add("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");

            var html = await client.GetStringAsync(url);

            var opts = System.Text.RegularExpressions.RegexOptions.Singleline | System.Text.RegularExpressions.RegexOptions.IgnoreCase;
            var text = System.Text.RegularExpressions.Regex.Replace(html, "<script.*?</script>", "", opts);
            text = System.Text.RegularExpressions.Regex.Replace(text, "<style.*?</style>", "", opts);
            text = System.Text.RegularExpressions.Regex.Replace(text, "<nav.*?</nav>", "", opts);
            text = System.Text.RegularExpressions.Regex.Replace(text, "<footer.*?</footer>", "", opts);

            // Blok etiketleri arasına satır sonu koy, kalan etiketleri boşlukla değiştir.
            text = System.Text.RegularExpressions.Regex.Replace(text, "<(div|p|br|tr|td|li|h1|h2|h3|h4|h5|h6).*?>", "\n", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            text = System.Text.RegularExpressions.Regex.Replace(text, "<.*?>", " ");

            text = System.Net.WebUtility.HtmlDecode(text);
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\n\s*\n", "\n").Trim();
            text = System.Text.RegularExpressions.Regex.Replace(text, @" +", " ");

            // 15000 karakter içeriğin büyük kısmını kapsar ve istem sınırını aşmaz.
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
