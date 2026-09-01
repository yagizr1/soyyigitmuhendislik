using System.Threading.Tasks;

namespace GioNextB2C.Web.Sevices.Ai
{
    public interface IBulkTranslationService
    {
        Task<(int total, int translated, int skipped, string log)> TranslateAllProductsAsync(int maxItems = 500);
        Task<(int total, int translated, int skipped, string log)> TranslateAllBlogPostsAsync(int maxItems = 500);
        Task<(int total, int translated, int skipped, string log)> TranslateAllSlidersAsync(int maxItems = 500);
        Task<(int total, int translated, int skipped, string log)> TranslateAllAnnouncementsAsync(int maxItems = 500);
        Task<(int total, int translated, int skipped, string log)> TranslateAllHeroBlocksAsync(int maxItems = 500);
        Task<(int total, int translated, int skipped, string log)> TranslateAllCollectionsAsync(int maxItems = 500);
        Task<(int total, int translated, int skipped, string log)> TranslateAllCategoriesAsync(int maxItems = 1000);
        Task<(int total, int translated, int skipped, string log)> TranslateAllPagesAsync(int maxItems = 200);
    }
}
