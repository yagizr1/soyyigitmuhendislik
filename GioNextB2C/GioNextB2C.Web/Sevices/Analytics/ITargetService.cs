using System.Collections.Generic;
using System.Threading.Tasks;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public interface ITargetService
    {
        Task<List<SalesTarget>> GetTargetsAsync(int year, int? month = null);
        Task<(bool ok, string msg, int id)> UpsertAsync(SalesTarget target);
        Task<bool> DeleteAsync(int id);
        Task<List<TargetVsActualRow>> GetTargetVsActualAsync(int year, int month);
    }
}
