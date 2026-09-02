using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Services.Ai
{
    /// <summary>
    /// Faz E — Replicate (replicate.com) görsel AI sağlayıcı.
    /// Model versiyonları appsettings.json:Ai:Replicate altında konfig edilir.
    /// </summary>
    public class ReplicateImageProvider : IImageAiProvider
    {
        private readonly IConfiguration _cfg;
        private readonly IHttpClientFactory _httpFactory;
        private readonly ILogger<ReplicateImageProvider> _log;
        private readonly GioAnaWeb.Core.Ai.IAiSettingsSource _settings;
        private readonly GioAnaWeb.Core.Ai.AiQuota _quota;

        public string Name => "Replicate";
        public bool IsConfigured => !string.IsNullOrEmpty(ResolveApiKey());

        /// <summary>
        /// Panel (ai.json) → appsettings → ortam değişkeni.
        /// Önceden yalnızca appsettings okunuyordu; panelin "Replicate" kartına girilen anahtar
        /// kaydediliyor ama hiç kullanılmıyordu.
        /// </summary>
        private string ResolveApiKey()
        {
            var panel = _settings?.Get("replicate");
            if (panel != null && panel.Active && !string.IsNullOrWhiteSpace(panel.ApiKey)) return panel.ApiKey;
            var cfg = _cfg["Ai:Replicate:ApiKey"];
            if (!string.IsNullOrWhiteSpace(cfg)) return cfg;
            return Environment.GetEnvironmentVariable("REPLICATE_API_KEY") ?? "";
        }

        // Varsayılan model versiyonları (config ile override edilebilir)
        private string TryOnModel => _cfg["Ai:Replicate:TryOnModel"] ?? "cuuupid/idm-vton:c871bb9b046607b680449ecbae55fd8c6d945e0a1948644bf2361b3d021d3ff4";
        private string RoomPlacementModel => _cfg["Ai:Replicate:RoomPlacementModel"] ?? "stability-ai/stable-diffusion-inpainting:95b7223104132402a9ae91cc677285bc5eb997834bd2349fa486f53910fd68b3";
        private string RecolorModel => _cfg["Ai:Replicate:RecolorModel"] ?? "stability-ai/stable-diffusion-inpainting:95b7223104132402a9ae91cc677285bc5eb997834bd2349fa486f53910fd68b3";

        public ReplicateImageProvider(IConfiguration cfg, IHttpClientFactory httpFactory,
                                      ILogger<ReplicateImageProvider> log,
                                      GioAnaWeb.Core.Ai.IAiSettingsSource settings,
                                      GioAnaWeb.Core.Ai.AiQuota quota)
        {
            _cfg = cfg;
            _httpFactory = httpFactory;
            _log = log;
            _settings = settings;
            _quota = quota;
        }

        public async Task<ImageAiResult> TryOnAsync(string humanImageUrl, string garmentImageUrl, string description = null, CancellationToken ct = default)
        {
            var input = new Dictionary<string, object>
            {
                ["human_img"] = humanImageUrl,
                ["garm_img"] = garmentImageUrl,
                ["garment_des"] = description ?? "garment"
            };
            return await RunAsync(TryOnModel, input, ct);
        }

        public async Task<ImageAiResult> RoomPlacementAsync(string roomImageUrl, string productImageUrl, string position = null, CancellationToken ct = default)
        {
            // Basit yaklaşım: Stable Diffusion inpaint ile odaya ürün yerleştir.
            // Daha gelişmiş: dedicated room-placement model (örn. anything-room-decorator).
            var input = new Dictionary<string, object>
            {
                ["image"] = roomImageUrl,
                ["prompt"] = $"a photo of a room with {position ?? "the product"} placed naturally in the scene, professional product photography, realistic",
                ["mask"] = productImageUrl
            };
            return await RunAsync(RoomPlacementModel, input, ct);
        }

        public async Task<ImageAiResult> RecolorAsync(string imageUrl, string hexColor, string maskUrl = null, CancellationToken ct = default)
        {
            var colorName = hexColor;
            var input = new Dictionary<string, object>
            {
                ["image"] = imageUrl,
                ["prompt"] = $"product image recolored to {colorName} ({hexColor}), preserve shape and texture, photorealistic",
                ["mask"] = maskUrl ?? imageUrl
            };
            return await RunAsync(RecolorModel, input, ct);
        }

        // ────────────────────────────────────────────────────────────
        // Internal: Replicate prediction create + poll
        // ────────────────────────────────────────────────────────────
        private async Task<ImageAiResult> RunAsync(string modelVersion, Dictionary<string, object> input, CancellationToken ct)
        {
            var sw = Stopwatch.StartNew();
            var result = new ImageAiResult { Provider = Name, ModelVersion = modelVersion };

            if (!IsConfigured)
            {
                result.Success = false;
                result.Error = "Replicate API anahtarı yapılandırılmamış (panel ya da Ai:Replicate:ApiKey).";
                return result;
            }

            // Günlük görsel kotası: Ai:Replicate:DailyImageQuota yapılandırmada duruyordu ama
            // hiçbir kod okumuyordu. Halka açık uçlar üzerinden gelen istekler faturayı şişirmesin.
            if (!_quota.CanSpendImage())
            {
                result.Success = false;
                result.Error = _quota.ImageLimitMessage;
                return result;
            }

            try
            {
                var apiKey = ResolveApiKey();
                var versionId = modelVersion.Contains(":") ? modelVersion.Split(':')[1] : modelVersion;
                var http = _httpFactory.CreateClient();
                http.Timeout = TimeSpan.FromSeconds(120);
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Token", apiKey);

                var body = JsonSerializer.Serialize(new { version = versionId, input });
                using var req = new HttpRequestMessage(HttpMethod.Post, "https://api.replicate.com/v1/predictions")
                { Content = new StringContent(body, Encoding.UTF8, "application/json") };
                using var resp = await http.SendAsync(req, ct);
                var json = await resp.Content.ReadAsStringAsync(ct);
                if (!resp.IsSuccessStatusCode)
                {
                    result.Error = $"Replicate API hatası ({(int)resp.StatusCode}): {json}";
                    return result;
                }

                using var doc = JsonDocument.Parse(json);
                var rootEl = doc.RootElement;
                if (!rootEl.TryGetProperty("id", out var idEl))
                {
                    result.Error = "Replicate yanıtında prediction ID yok.";
                    return result;
                }
                var predictionId = idEl.GetString();

                // Poll status (max ~90s)
                for (int i = 0; i < 60; i++)
                {
                    if (ct.IsCancellationRequested) { result.Error = "İptal edildi."; return result; }
                    await Task.Delay(1500, ct);
                    using var pollResp = await http.GetAsync($"https://api.replicate.com/v1/predictions/{predictionId}", ct);
                    var pollJson = await pollResp.Content.ReadAsStringAsync(ct);
                    using var pollDoc = JsonDocument.Parse(pollJson);
                    var status = pollDoc.RootElement.GetProperty("status").GetString();
                    if (status == "succeeded")
                    {
                        // output: string URL veya array
                        if (pollDoc.RootElement.TryGetProperty("output", out var outEl))
                        {
                            string outUrl = null;
                            if (outEl.ValueKind == JsonValueKind.String) outUrl = outEl.GetString();
                            else if (outEl.ValueKind == JsonValueKind.Array && outEl.GetArrayLength() > 0) outUrl = outEl[0].GetString();
                            result.Success = true;
                            result.OutputUrl = outUrl;
                            _quota.AddImage();
                            return result;
                        }
                    }
                    else if (status == "failed" || status == "canceled")
                    {
                        result.Error = pollDoc.RootElement.TryGetProperty("error", out var errEl)
                            ? errEl.GetString()
                            : "Replicate prediction başarısız.";
                        return result;
                    }
                }
                result.Error = "Replicate timeout (90s).";
                return result;
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "ReplicateImageProvider.RunAsync");
                result.Error = ex.Message;
                return result;
            }
            finally
            {
                sw.Stop();
                result.DurationMs = sw.ElapsedMilliseconds;
            }
        }
    }
}
