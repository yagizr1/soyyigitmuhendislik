using System.Collections.Generic;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public interface IForecastService
    {
        ForecastResult ComputeForSeries(IList<decimal> values);
        Task<ForecastResult> ComputeFromTimeseriesAsync();
        double ComputeHhi(IList<double> shares);
    }
}
