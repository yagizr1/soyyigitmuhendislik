using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace GioNextB2C.Web.Services
{
    /// <summary>
    /// NatraERP HTTP API ile haberleşen istemci. NatraERP servis kodu
    /// ve veritabanı dokunulmaz; bu sınıf yalnızca GioNextB2C tarafında
    /// uyumluluk katmanı görevi görür.
    /// </summary>
    public interface INatraERPClient
    {
        Task<bool> SendOrderAsync(object orderPayload);
        Task<List<JsonElement>> GetStockAsync();
        Task<bool> PingAsync();
    }

    public class NatraERPClient : INatraERPClient
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<NatraERPClient> _logger;

        public NatraERPClient(IHttpClientFactory httpClientFactory, ILogger<NatraERPClient> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<bool> SendOrderAsync(object orderPayload)
        {
            try
            {
                var client = _httpClientFactory.CreateClient("natra");
                var response = await client.PostAsJsonAsync("/api/order/add", orderPayload);
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("NatraERP siparişi başarılı: {Status}", response.StatusCode);
                    return true;
                }

                var body = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("NatraERP sipariş hatası: {Status} - {Body}", response.StatusCode, body);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NatraERP'ye sipariş gönderilirken istisna oluştu");
                return false;
            }
        }

        public async Task<List<JsonElement>> GetStockAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("natra");
                var response = await client.GetAsync("/api/stock/get");
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("NatraERP stok çekme hatası: {Status}", response.StatusCode);
                    return new List<JsonElement>();
                }

                var stream = await response.Content.ReadAsStreamAsync();
                using var doc = await JsonDocument.ParseAsync(stream);
                var list = new List<JsonElement>();
                if (doc.RootElement.ValueKind == JsonValueKind.Array)
                {
                    foreach (var el in doc.RootElement.EnumerateArray())
                    {
                        list.Add(el.Clone());
                    }
                }
                return list;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "NatraERP stok çekilirken istisna oluştu");
                return new List<JsonElement>();
            }
        }

        public async Task<bool> PingAsync()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("natra");
                var response = await client.GetAsync("/api/stock/get");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
