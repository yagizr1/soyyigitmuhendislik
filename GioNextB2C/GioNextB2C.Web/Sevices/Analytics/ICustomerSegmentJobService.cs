using System.Threading.Tasks;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public interface ICustomerSegmentJobService
    {
        Task<(bool ok, int count, string msg)> RecomputeAllAsync();
    }
}
