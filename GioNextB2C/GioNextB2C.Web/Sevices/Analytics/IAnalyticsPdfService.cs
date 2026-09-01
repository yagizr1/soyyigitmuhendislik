using System.Threading.Tasks;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public interface IAnalyticsPdfService
    {
        /// <summary>Tüm analiz raporunu tek PDF olarak üretir (KPI + İstatistik + RFM + Hedef + AI yorumu).</summary>
        Task<byte[]> GenerateFullReportAsync(int? year = null, int? month = null, bool includeAiInsight = true);
    }
}
