using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Services.Ai
{
    /// <summary>
    /// Faz 7.C — AI ile içerik üretimi: ürün açıklaması, çoklu dilli çeviri.
    /// Sonuçlar AiContentSuggestion'a kayıt — admin onaylayınca alanlara yazılır.
    /// </summary>
    public interface IAiContentService
    {
        Task<List<string>> GenerateProductDescriptionsAsync(int productId, string keywordsCsv = "", int? userId = null);
        Task<Dictionary<string, string>> TranslateTextAsync(string sourceText, string sourceLang, string entityType, int entityId, string field, int? userId = null);
        Task<Dictionary<string, Dictionary<string, string>>> TranslateBulkAsync(Dictionary<string, string> fields, string sourceLang = "tr", string entityType = "Generic", int entityId = 0, int? userId = null);
        Task<string> SummarizeReviewsAsync(int productId);

        /// <summary>Rich editor içeriğini AI ile yeniden yazar. mode: summarize | expand | improve | seo</summary>
        Task<string> RewriteHtmlAsync(string html, string mode, string lang = "tr");
    }

    public class AiContentService : IAiContentService
    {
        private static readonly string[] _targetLanguages = { "en", "ar", "de", "fr", "ru", "es", "it" };
        private readonly IAiRouter _ai;
        private readonly NatraDbContext _db;

        public AiContentService(IAiRouter ai, NatraDbContext db) { _ai = ai; _db = db; }

        public async Task<List<string>> GenerateProductDescriptionsAsync(int productId, string keywordsCsv = "", int? userId = null)
        {
            var p = _db.Products.FirstOrDefault(x => x.ID == productId);
            if (p == null) return new() { "Ürün bulunamadı" };

            var msgs = new List<AiChatMessage>
            {
                new() { Role = "system", Content =
                    "Sen profesyonel bir e-ticaret içerik yazarısın. Türkçe, ikna edici, SEO uyumlu ürün açıklamaları yaz." },
                new() { Role = "user", Content =
                    $"Ürün adı: {p.stokAciklamasi}\n" +
                    $"Stok kodu: {p.stokKodu}\n" +
                    $"Marka: {p.marka}\n" +
                    $"Kategori: {p.KategoriAdi}\n" +
                    $"Anahtar kelimeler: {keywordsCsv}\n\n" +
                    "3 farklı açıklama üret: \n" +
                    "1) KISA (max 50 kelime, vurgulu)\n" +
                    "2) UZUN (200-300 kelime, özellik+fayda anlatımı)\n" +
                    "3) SEO (meta description için 155 karakter altı)\n\n" +
                    "Her açıklamayı tam olarak `---` (üç tire) ile ayır." }
            };

            var r = await _ai.ChatAsync(msgs, temperature: 0.7);
            if (!r.Success) return new() { $"AI hatası: {r.Error}" };

            var parts = (r.Content ?? "").Split(new[] { "\n---\n", "\n---", "---\n" }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim()).Where(p => !string.IsNullOrWhiteSpace(p)).Take(3).ToList();
            if (!parts.Any()) parts = new() { r.Content };

            // Suggestion kayıtları
            int seq = 1;
            foreach (var s in parts)
            {
                _db.AiContentSuggestion.Add(new AiContentSuggestion
                {
                    EntityType = "Product", EntityId = productId,
                    Field = $"Description_v{seq++}",
                    SourceLanguage = "tr", TargetLanguage = "tr",
                    Suggestion = s, Prompt = msgs[1].Content, Model = r.Model,
                    IsAccepted = false, CreatedAt = DateTime.Now, CreatedByUserId = userId
                });
            }
            try { await _db.SaveChangesAsync(); } catch { }

            return parts;
        }

        public async Task<Dictionary<string, string>> TranslateTextAsync(string sourceText, string sourceLang, string entityType, int entityId, string field, int? userId = null)
        {
            var result = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(sourceText)) return result;

            foreach (var target in _targetLanguages)
            {
                if (target == sourceLang) continue;
                var msgs = new List<AiChatMessage>
                {
                    new() { Role = "system", Content =
                        $"Sen profesyonel bir tercümansın. Verilen metni {sourceLang.ToUpper()} dilinden {target.ToUpper()} diline çevir. " +
                        "Yanıtında sadece çeviriyi yaz, açıklama yapma." },
                    new() { Role = "user", Content = sourceText }
                };
                var r = await _ai.ChatAsync(msgs, temperature: 0.2);
                if (r.Success)
                {
                    result[target] = r.Content?.Trim();
                    _db.AiContentSuggestion.Add(new AiContentSuggestion
                    {
                        EntityType = entityType, EntityId = entityId, Field = field,
                        SourceLanguage = sourceLang, TargetLanguage = target,
                        Suggestion = r.Content, Prompt = sourceText, Model = r.Model,
                        IsAccepted = false, CreatedAt = DateTime.Now, CreatedByUserId = userId
                    });
                }
            }
            try { await _db.SaveChangesAsync(); } catch { }
            return result;
        }

        public async Task<Dictionary<string, Dictionary<string, string>>> TranslateBulkAsync(
            Dictionary<string, string> fields, string sourceLang = "tr", string entityType = "Generic", int entityId = 0, int? userId = null)
        {
            var result = new Dictionary<string, Dictionary<string, string>>();
            if (fields == null || fields.Count == 0) return result;

            var src = (sourceLang ?? "tr").ToUpperInvariant();
            var system =
                $"You are a professional translator. Translate the given {src} text to ALL of the following languages: " +
                "English, Arabic, German, French, Russian, Spanish, Italian. " +
                "You MUST provide a translation for EVERY language listed. Do NOT skip any language. " +
                "Respond ONLY with a valid JSON object where keys are EXACTLY these language codes " +
                "(en, ar, de, fr, ru, es, it) and values are the translations. " +
                "Do NOT add any explanation, markdown formatting, or extra text. " +
                "Example output: {\"en\": \"Welcome\", \"ar\": \"مرحبا\", \"de\": \"Willkommen\", \"fr\": \"Bienvenue\", \"ru\": \"Добро пожаловать\", \"es\": \"Bienvenido\", \"it\": \"Benvenuto\"}";

            foreach (var kv in fields)
            {
                if (string.IsNullOrWhiteSpace(kv.Value)) continue;
                var fieldName = kv.Key;
                var sourceText = kv.Value;

                var msgs = new List<AiChatMessage>
                {
                    new() { Role = "system", Content = system },
                    new() { Role = "user", Content = sourceText }
                };
                var r = await _ai.ChatAsync(msgs, temperature: 0.3);
                if (!r.Success || string.IsNullOrEmpty(r.Content))
                {
                    result[fieldName] = new();
                    continue;
                }

                var content = r.Content.Trim();
                // AI bazen ```json``` ile sarabilir — temizle
                var match = System.Text.RegularExpressions.Regex.Match(content, @"\{[\s\S]*\}");
                if (match.Success) content = match.Value;

                Dictionary<string, string> langMap = null;
                try
                {
                    langMap = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(
                        content, new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                catch { langMap = new(); }

                var normalized = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var lk in langMap ?? new())
                {
                    var key = lk.Key?.ToLowerInvariant() ?? "";
                    // "English" -> "en" gibi tam ad gelirse map et
                    var code = key switch
                    {
                        "english" => "en", "arabic" => "ar", "german" => "de",
                        "french" => "fr", "russian" => "ru", "spanish" => "es", "italian" => "it",
                        _ => key
                    };
                    normalized[code] = (lk.Value ?? "").Trim();

                    try
                    {
                        _db.AiContentSuggestion.Add(new AiContentSuggestion
                        {
                            EntityType = entityType,
                            EntityId = entityId,
                            Field = fieldName,
                            SourceLanguage = sourceLang,
                            TargetLanguage = code,
                            Suggestion = lk.Value ?? "",
                            IsAccepted = false,
                            CreatedAt = DateTime.Now,
                            CreatedByUserId = userId
                        });
                    }
                    catch { }
                }
                result[fieldName] = normalized;
            }

            try { await _db.SaveChangesAsync(); } catch { }
            return result;
        }

        /// <summary>
        /// Sayfa/blog rich editor içeriğini AI ile dönüştürür. HTML yapısı korunur.
        /// summarize = kısalt, expand = genişlet, improve = akıcılaştır, seo = SEO uyumlu yeniden yaz.
        /// </summary>
        public async Task<string> RewriteHtmlAsync(string html, string mode, string lang = "tr")
        {
            if (string.IsNullOrWhiteSpace(html)) return "";
            if (!_ai.IsChatReady()) return null;

            // Çok uzun içerikleri model limitine sığdır
            const int maxChars = 12000;
            if (html.Length > maxChars) html = html.Substring(0, maxChars);

            var langName = lang switch
            {
                "en" => "İngilizce", "ar" => "Arapça", "de" => "Almanca", "fr" => "Fransızca",
                "ru" => "Rusça", "es" => "İspanyolca", "it" => "İtalyanca", _ => "Türkçe"
            };

            var instruction = mode switch
            {
                "summarize" => "İçeriği anlamını koruyarak YAKLAŞIK YARISINA indir. Gereksiz tekrarları ve dolgu cümleleri at, ana fikirleri koru.",
                "expand"    => "İçeriği YAKLAŞIK İKİ KATINA çıkar. Mevcut fikirleri örnek, detay ve açıklamalarla zenginleştir; uydurma teknik veri/rakam ekleme.",
                "improve"   => "Metni daha akıcı, profesyonel ve okunabilir hale getir. Anlatım bozukluklarını ve yazım hatalarını düzelt, uzunluğu koru.",
                "seo"       => "Metni SEO uyumlu hale getir: anahtar kelimeleri doğal şekilde vurgula, başlık hiyerarşisini (h2/h3) düzelt, paragrafları kısalt.",
                _           => "Metni daha akıcı ve profesyonel hale getir."
            };

            var msgs = new List<AiChatMessage>
            {
                new() { Role = "system", Content =
                    $"Sen bir web içerik editörüsün. Sana HTML içerik verilir, sen dönüştürülmüş HTML döndürürsün.\n" +
                    $"KURALLAR:\n" +
                    $"1. Cevabın SADECE HTML olsun — açıklama, giriş cümlesi veya ```html kod bloğu EKLEME.\n" +
                    $"2. Mevcut HTML etiket yapısını (p, h2, h3, ul, li, img, table, a) koru; img ve a etiketlerinin src/href değerlerini ASLA değiştirme.\n" +
                    $"3. Metin dili: {langName}. Dili değiştirme.\n" +
                    $"4. style/class özniteliklerini olduğu gibi bırak." },
                new() { Role = "user", Content = instruction + "\n\nHTML İÇERİK:\n" + html }
            };

            var result = await _ai.ChatAsync(msgs, temperature: 0.5);
            var text = result?.Content?.Trim();
            if (string.IsNullOrWhiteSpace(text)) return null;

            // Model bazen ```html ... ``` sarmalı döndürür — temizle
            if (text.StartsWith("```"))
            {
                var firstNl = text.IndexOf('\n');
                if (firstNl > 0) text = text.Substring(firstNl + 1);
                var fence = text.LastIndexOf("```", StringComparison.Ordinal);
                if (fence >= 0) text = text.Substring(0, fence);
                text = text.Trim();
            }
            return text;
        }

        public async Task<string> SummarizeReviewsAsync(int productId)
        {
            var reviews = _db.ProductReview.Where(r => r.ProductId == productId && r.IsApproved)
                .OrderByDescending(r => r.CreatedDate).Take(50).ToList();
            if (!reviews.Any()) return "Henüz onaylı yorum yok.";

            var combined = string.Join("\n---\n", reviews.Select(r => $"[{r.Rating}★] {r.Title}: {r.Body}"));
            var msgs = new List<AiChatMessage>
            {
                new() { Role = "system", Content = "Sen e-ticaret yorum analistisin. Müşteri yorumlarını özetle: 'Müşteriler en çok X ve Y'yi seviyor; Z'den memnun değil' formatında 2-3 cümle." },
                new() { Role = "user", Content = $"Aşağıdaki {reviews.Count} yorumu özetle:\n\n{combined}" }
            };
            var r = await _ai.ChatAsync(msgs, temperature: 0.3);
            return r.Success ? r.Content : $"AI özetleme hatası: {r.Error}";
        }
    }
}
