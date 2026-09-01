using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// Faz 6 — Default permission seed. Permission.Code'lar 'kategori.aksiyon' formunda.
    /// Admin rolüne tüm permission'lar atanır; Manager içerik+ürün, Editor sadece içerik.
    /// </summary>
    public class _2026_05_16_SeedPermissions : MigrationBase
    {
        public override string GetName() => "_2026_05_16_SeedPermissions";

        public override string GetQuery(NatraDbContext natraDbContext)
        {
            // Permissions
            var permissions = new (string Code, string Category, string Description)[]
            {
                ("products.view", "Katalog", "Ürünleri listele"),
                ("products.edit", "Katalog", "Ürün ekle/düzenle"),
                ("products.delete", "Katalog", "Ürün sil"),
                ("products.bulk", "Katalog", "Toplu ürün işlemleri"),
                ("category.edit", "Katalog", "Kategori yönetimi"),
                ("brand.edit", "Katalog", "Marka yönetimi"),
                ("orders.view", "Sipariş", "Siparişleri görüntüle"),
                ("orders.update", "Sipariş", "Sipariş durumu güncelle"),
                ("orders.export", "Sipariş", "Sipariş Excel'e aktar"),
                ("users.view", "Müşteri", "Kullanıcı listesi"),
                ("users.edit", "Müşteri", "Kullanıcı düzenle"),
                ("blog.edit", "İçerik", "Blog yazılarını yönet"),
                ("page.edit", "İçerik", "Statik sayfaları yönet"),
                ("slider.edit", "İçerik", "Slider yönetimi"),
                ("hero.edit", "İçerik", "Hero block yönetimi"),
                ("announcement.edit", "İçerik", "Duyuru yönetimi"),
                ("lookbook.edit", "İçerik", "Lookbook yönetimi"),
                ("theme.change", "Sistem", "Tema değiştir"),
                ("coupon.edit", "Pazarlama", "Kupon yönetimi"),
                ("review.moderate", "Pazarlama", "Yorum onay/red"),
                ("stock.adjust", "Operasyon", "Manuel stok düzeltme"),
                ("ai.use", "AI", "AI asistan kullan"),
                ("audit.view", "Sistem", "Etkinlik günlüğü"),
                ("notifications.view", "Sistem", "Bildirimleri yönet"),
                ("settings.edit", "Sistem", "Site ayarları"),
                ("seo.edit", "Sistem", "SEO/sitemap yönetimi"),
            };

            var sql = new System.Text.StringBuilder();
            foreach (var p in permissions)
            {
                sql.Append($"INSERT INTO `Permission` (`Code`,`Category`,`Description`) ");
                sql.Append($"SELECT '{p.Code}','{p.Category}','{Esc(p.Description)}' FROM dual ");
                sql.Append($"WHERE NOT EXISTS (SELECT 1 FROM `Permission` WHERE `Code`='{p.Code}'); ");
            }

            // Admin'e tümü
            sql.Append("INSERT INTO `RolePermission` (`RoleId`,`PermissionId`) ");
            sql.Append("SELECT r.RoleId, p.PermissionId FROM `Role` r CROSS JOIN `Permission` p ");
            sql.Append("WHERE r.Name='Admin' AND NOT EXISTS (SELECT 1 FROM `RolePermission` rp WHERE rp.RoleId=r.RoleId AND rp.PermissionId=p.PermissionId); ");

            // Manager: içerik + sipariş + ürün view/edit + audit
            var managerPerms = new[] { "products.view","products.edit","products.bulk","category.edit","brand.edit",
                "orders.view","orders.update","orders.export","blog.edit","page.edit","slider.edit","hero.edit",
                "announcement.edit","lookbook.edit","coupon.edit","review.moderate","stock.adjust","audit.view","notifications.view" };
            foreach (var pc in managerPerms)
            {
                sql.Append("INSERT INTO `RolePermission` (`RoleId`,`PermissionId`) ");
                sql.Append($"SELECT r.RoleId, p.PermissionId FROM `Role` r JOIN `Permission` p ON p.Code='{pc}' WHERE r.Name='Manager' ");
                sql.Append($"AND NOT EXISTS (SELECT 1 FROM `RolePermission` rp WHERE rp.RoleId=r.RoleId AND rp.PermissionId=p.PermissionId); ");
            }

            // Editor: yalnız içerik
            var editorPerms = new[] { "products.view", "blog.edit", "page.edit", "slider.edit", "announcement.edit", "lookbook.edit", "hero.edit" };
            foreach (var pc in editorPerms)
            {
                sql.Append("INSERT INTO `RolePermission` (`RoleId`,`PermissionId`) ");
                sql.Append($"SELECT r.RoleId, p.PermissionId FROM `Role` r JOIN `Permission` p ON p.Code='{pc}' WHERE r.Name='Editor' ");
                sql.Append($"AND NOT EXISTS (SELECT 1 FROM `RolePermission` rp WHERE rp.RoleId=r.RoleId AND rp.PermissionId=p.PermissionId); ");
            }

            return sql.ToString();
        }

        private static string Esc(string s) => (s ?? "").Replace("'", "''");
    }
}
