using System.Threading.Tasks;

namespace GioNextB2C.Web.Sevices.Analytics
{
    public interface IAiInsightService
    {
        Task<string> GenerateBusinessInsightAsync();
        Task<string> GenerateTargetDeviationCommentAsync(int year, int month);
        Task<string> GenerateCustomerBehaviorInsightAsync();
        Task<string> AskCoachAsync(string question);
    }
}
