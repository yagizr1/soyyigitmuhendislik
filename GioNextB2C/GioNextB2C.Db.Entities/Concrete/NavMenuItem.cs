using GioNextB2C.Core.Entities;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Frontend (Frues) header nav menü öğesi. Admin /admin/menu üzerinden sıralanır,
    /// gizlenir, eklenir/silinir. IsSystem=true olanlar silinemez (Ana Sayfa, Kategoriler, vs).
    /// </summary>
    public class NavMenuItem : IEntity
    {
        public int NavMenuItemId { get; set; }
        public int? ParentId { get; set; }
        public string Label { get; set; }
        public string Url { get; set; }
        public int SortOrder { get; set; }
        public bool IsVisible { get; set; }
        public bool IsSystem { get; set; }
    }
}
