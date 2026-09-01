using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Services.Ai
{
    /// <summary>
    /// Faz 7 — Admin AI Asistan. Doğal dil → DB sorgusu.
    /// Güvenlik: AI'ya doğrudan SQL yazdırılmaz; pre-defined tool fonksiyonlarını çağırır.
    /// AI yanıtında `<tool name="X" .../>` etiketi varsa tool çalıştırılıp sonucu AI'a geri verilir.
    /// </summary>
    public interface IAiAssistantService
    {
        Task<AssistantReply> AskAsync(string question, int? userId = null, string sessionId = null);
    }

    public class AssistantReply
    {
        public string Answer { get; set; }
        public List<string> ToolsUsed { get; set; } = new();
        public bool Success { get; set; }
        public string Error { get; set; }
    }

    public class AiAssistantService : IAiAssistantService
    {
        private readonly IAiRouter _ai;
        private readonly NatraDbContext _db;

        public AiAssistantService(IAiRouter ai, NatraDbContext db) { _ai = ai; _db = db; }

        // SECURE pre-defined tools
        private static readonly Dictionary<string, Func<NatraDbContext, Dictionary<string,string>, string>> _tools = new()
        {
            ["top_selling_products"] = (db, args) =>
            {
                int limit = ParseInt(args, "limit", 10);
                int days = ParseInt(args, "days", 30);
                var since = DateTime.Now.AddDays(-days);
                var result = (from o in db.Order where o.AddedDate >= since && o.ProductID > 0
                              group o by o.ProductID into g
                              orderby g.Sum(x => x.Quantiy) descending
                              select new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantiy) }).Take(limit).ToList();
                return JsonSerializer.Serialize(result);
            },
            ["low_stock"] = (db, args) =>
            {
                int threshold = ParseInt(args, "threshold", 5);
                var items = db.Products.Where(p => p.B2C && p.StokBakiye < threshold)
                    .Select(p => new { p.ID, p.stokKodu, Stok = p.StokBakiye }).Take(50).ToList();
                return JsonSerializer.Serialize(items);
            },
            ["revenue_summary"] = (db, args) =>
            {
                var today = DateTime.Today;
                var weekStart = today.AddDays(-7);
                var monthStart = new DateTime(today.Year, today.Month, 1);
                var data = new
                {
                    Today = db.Order.Where(o => o.AddedDate >= today).Sum(o => (decimal?)(o.Price * o.Quantiy)) ?? 0,
                    Last7Days = db.Order.Where(o => o.AddedDate >= weekStart).Sum(o => (decimal?)(o.Price * o.Quantiy)) ?? 0,
                    ThisMonth = db.Order.Where(o => o.AddedDate >= monthStart).Sum(o => (decimal?)(o.Price * o.Quantiy)) ?? 0,
                    OrderCountToday = db.Order.Count(o => o.AddedDate >= today),
                    OrderCountMonth = db.Order.Count(o => o.AddedDate >= monthStart),
                };
                return JsonSerializer.Serialize(data);
            },
            ["pending_reviews"] = (db, args) =>
            {
                var c = db.ProductReview.Count(r => !r.IsApproved);
                return JsonSerializer.Serialize(new { Count = c });
            },
            ["product_info"] = (db, args) =>
            {
                if (!args.TryGetValue("stockCode", out var sc)) return "{\"error\":\"stockCode missing\"}";
                var p = db.Products.Where(x => x.stokKodu == sc)
                    .Select(x => new { x.ID, x.stokKodu, x.stokAciklamasi, x.satisFiyati1, x.StokBakiye, x.B2C, x.IsFeatured }).FirstOrDefault();
                return JsonSerializer.Serialize((object)p ?? new { error = "not_found" });
            },
            ["coupon_status"] = (db, args) =>
            {
                var coupons = db.Coupon
                    .Where(c => c.IsActive)
                    .Select(c => new { c.Code, c.UsedCount, c.UsageLimit, c.ValidUntil, Type = c.DiscountType == 0 ? "%" : "₺", c.DiscountValue })
                    .Take(20).ToList();
                return JsonSerializer.Serialize(coupons);
            }
        };

        public async Task<AssistantReply> AskAsync(string question, int? userId = null, string sessionId = null)
        {
            var reply = new AssistantReply();
            sessionId ??= Guid.NewGuid().ToString("N");

            // Mesajı history'ye yaz
            _db.AiChatHistory.Add(new AiChatHistory { UserId = userId, SessionId = sessionId, Role = "user", Content = question, CreatedAt = DateTime.Now });

            var systemPrompt =
                "Sen bir e-ticaret admin asistanısın. Kullanıcı doğal dilde sorar, sen verileri çekmek için aşağıdaki TOOL'lardan birini kullanmalısın.\n" +
                "TOOL ÇAĞIRMA: yalnızca <tool name=\"X\" arg1=\"v1\" arg2=\"v2\"/> etiketi yaz, başka bir şey yazma. Kullanıcıya cevap vermeden önce tool sonucunu görmen gerekecek.\n" +
                "Mevcut TOOL'lar:\n" +
                "- top_selling_products(limit=10, days=30): en çok satan ürünler\n" +
                "- low_stock(threshold=5): stoğu az ürünler\n" +
                "- revenue_summary(): bugün/hafta/ay ciro özeti\n" +
                "- pending_reviews(): onay bekleyen yorum sayısı\n" +
                "- product_info(stockCode): ürün detayı\n" +
                "- coupon_status(): aktif kuponlar\n" +
                "Soru genel bir tarih/bilgi sorusuysa tool kullanmadan kendin yanıtlayabilirsin.\n" +
                "Tool sonucu geldikten sonra kısa, Türkçe, sayısal sonuç içeren özet yaz.";

            var msgs = new List<AiChatMessage>
            {
                new() { Role = "system", Content = systemPrompt },
                new() { Role = "user", Content = question }
            };

            var first = await _ai.ChatAsync(msgs, temperature: 0.3);
            if (!first.Success)
            {
                reply.Success = false;
                reply.Error = first.Error;
                reply.Answer = $"AI yanıt veremedi: {first.Error}";
                return reply;
            }

            // Tool tag'i var mı?
            var toolMatch = Regex.Match(first.Content ?? "", @"<tool\s+name=""(?<name>[a-z_]+)""([^/>]*)/?>", RegexOptions.IgnoreCase);
            if (toolMatch.Success)
            {
                var toolName = toolMatch.Groups["name"].Value;
                if (_tools.TryGetValue(toolName, out var fn))
                {
                    var args = ParseAttrs(toolMatch.Value);
                    string toolOutput;
                    try { toolOutput = fn(_db, args); }
                    catch (Exception ex) { toolOutput = JsonSerializer.Serialize(new { error = ex.Message }); }
                    reply.ToolsUsed.Add(toolName);

                    msgs.Add(new AiChatMessage { Role = "assistant", Content = first.Content });
                    msgs.Add(new AiChatMessage { Role = "user", Content = $"TOOL_RESULT[{toolName}]: {toolOutput}\n\nBu veriyi kullanarak müşteri sorusuna kısa Türkçe yanıt ver." });

                    var second = await _ai.ChatAsync(msgs, temperature: 0.3);
                    reply.Answer = second.Success ? second.Content : $"Tool sonucu alındı ama AI yanıt veremedi: {second.Error}";
                    reply.Success = second.Success;
                }
                else
                {
                    reply.Answer = $"Tanımlı olmayan tool: {toolName}";
                    reply.Success = false;
                }
            }
            else
            {
                // Direkt yanıt
                reply.Answer = first.Content;
                reply.Success = true;
            }

            // Cevabı history'ye yaz
            _db.AiChatHistory.Add(new AiChatHistory
            {
                UserId = userId, SessionId = sessionId, Role = "assistant",
                Content = reply.Answer, Tokens = (first.PromptTokens ?? 0) + (first.CompletionTokens ?? 0),
                Model = first.Model, Provider = "router", CreatedAt = DateTime.Now
            });
            try { await _db.SaveChangesAsync(); } catch { }

            return reply;
        }

        private static int ParseInt(Dictionary<string,string> d, string key, int @default)
            => d.TryGetValue(key, out var v) && int.TryParse(v, out var n) ? n : @default;

        private static Dictionary<string, string> ParseAttrs(string tag)
        {
            var dict = new Dictionary<string, string>();
            foreach (Match m in Regex.Matches(tag, @"(\w+)=""([^""]*)"""))
                dict[m.Groups[1].Value] = m.Groups[2].Value;
            return dict;
        }
    }
}
