using GioNextB2C.Core.Entities;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class BlogTag : IEntity
    {
        public int BlogTagId { get; set; }
        public string Slug { get; set; }
        public string NameTr { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string NameDe { get; set; }
        public string NameFr { get; set; }
        public string NameRu { get; set; }
        public string NameEs { get; set; }
        public string NameIt { get; set; }
    }

    public class BlogPostTag : IEntity
    {
        public int BlogPostTagId { get; set; }
        public int BlogPostId { get; set; }
        public int BlogTagId { get; set; }
    }
}
