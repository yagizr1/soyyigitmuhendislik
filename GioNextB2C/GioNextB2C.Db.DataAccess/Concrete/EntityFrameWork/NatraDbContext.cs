using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using GioNextB2C.Db.Entities.Concrete;
using System;

namespace GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork
{
    public class NatraDbContext : DbContext
    {
        // Bağlantı dizesi ve sunucu sürümü process başına BİR KEZ çözülür.
        // Önceden OnConfiguring her context oluşumunda appsettings.json'ı diskten
        // okuyor ve ServerVersion.AutoDetect ile DB'ye AYRI bir bağlantı açıp
        // sürüm sorguluyordu. Bir sayfa onlarca context açtığı için bu, istek
        // başına onlarca gereksiz TCP bağlantısı ve aralıklı "Connect Timeout"
        // hatası üretiyordu.
        private static readonly Lazy<string> _connectionString = new(() =>
            new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build()
                .GetConnectionString("DefaultConnection"));

        private static readonly Lazy<ServerVersion> _serverVersion = new(() =>
        {
            try { return ServerVersion.AutoDetect(_connectionString.Value); }
            catch { return new MariaDbServerVersion(new Version(11, 8, 3)); }
        });

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql(
                _connectionString.Value,
                _serverVersion.Value,
                mySqlOptions => mySqlOptions.EnableRetryOnFailure(3));
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<SearchKeywordMap>().HasKey(table => new
            {
                table.SearchKeywordKey,
                table.SearchKeywordValue
            });

            // Convention dışı PK adları için explicit HasKey
            builder.Entity<ProductReview>().HasKey(p => p.ReviewId);
            builder.Entity<StockMovement>().HasKey(s => s.MovementId);

            // Veritabanı GioWeb (kurumsal site) ile paylaşıldığında `categories` tablosu
            // iki uygulamanın kategorilerini birlikte tutar. Ürünlerde bu ayrımı `B2C`
            // kolonu yapıyor; kategorilerde hiçbir filtre yoktu, bu yüzden global filtre
            // ile tek yerden uygulanıyor — 22 sorgu yerini tek tek değiştirmeye gerek kalmıyor.
            // Tüm kategorileri görmesi gereken admin ekranları .IgnoreQueryFilters() kullanır.
            builder.Entity<Category>().HasQueryFilter(c => c.ShowOnB2C);

            // Mevcut entity'lerde büyük metin alanları
            builder.Entity<Products>(e =>
            {
                e.Property(p => p.Aciklama).HasColumnType("LONGTEXT");
                e.Property(p => p.stokAciklamasi).HasColumnType("LONGTEXT");
            });
            builder.Entity<MailLog>(e => e.Property(m => m.Body).HasColumnType("LONGTEXT"));
            builder.Entity<User>(e =>
            {
                e.Property(u => u.UserAddress).HasColumnType("LONGTEXT");
                e.Property(u => u.UserAddressAciklama).HasColumnType("LONGTEXT");
            });
            builder.Entity<Page>(e => e.Property(p => p.PageContent).HasColumnType("LONGTEXT"));

            // Yeni entity'lerde LONGTEXT alanları (8-dil body / büyük içerik)
            builder.Entity<BlogPost>(e =>
            {
                e.Property(b => b.BodyTr).HasColumnType("LONGTEXT");
                e.Property(b => b.BodyEn).HasColumnType("LONGTEXT");
                e.Property(b => b.BodyAr).HasColumnType("LONGTEXT");
                e.Property(b => b.BodyDe).HasColumnType("LONGTEXT");
                e.Property(b => b.BodyFr).HasColumnType("LONGTEXT");
                e.Property(b => b.BodyRu).HasColumnType("LONGTEXT");
                e.Property(b => b.BodyEs).HasColumnType("LONGTEXT");
                e.Property(b => b.BodyIt).HasColumnType("LONGTEXT");
            });
            builder.Entity<Announcement>(e =>
            {
                e.Property(a => a.BodyTr).HasColumnType("LONGTEXT");
                e.Property(a => a.BodyEn).HasColumnType("LONGTEXT");
                e.Property(a => a.BodyAr).HasColumnType("LONGTEXT");
                e.Property(a => a.BodyDe).HasColumnType("LONGTEXT");
                e.Property(a => a.BodyFr).HasColumnType("LONGTEXT");
                e.Property(a => a.BodyRu).HasColumnType("LONGTEXT");
                e.Property(a => a.BodyEs).HasColumnType("LONGTEXT");
                e.Property(a => a.BodyIt).HasColumnType("LONGTEXT");
            });
            builder.Entity<ProductReview>(e => e.Property(r => r.Body).HasColumnType("LONGTEXT"));
            builder.Entity<AiChatHistory>(e => e.Property(c => c.Content).HasColumnType("LONGTEXT"));
            builder.Entity<AiContentSuggestion>(e =>
            {
                e.Property(s => s.Suggestion).HasColumnType("LONGTEXT");
                e.Property(s => s.Prompt).HasColumnType("LONGTEXT");
            });
            builder.Entity<ProductEmbedding>(e =>
            {
                e.Property(p => p.EmbeddingVector).HasColumnType("LONGTEXT");
                e.Property(p => p.SourceText).HasColumnType("LONGTEXT");
            });
            builder.Entity<AuditLog>(e =>
            {
                e.Property(a => a.Changes).HasColumnType("LONGTEXT");
                e.Property(a => a.UserAgent).HasMaxLength(512);
            });
            builder.Entity<AdminNotification>(e => e.Property(n => n.Body).HasColumnType("LONGTEXT"));

            // Decimal hassasiyet
            builder.Entity<Coupon>(e =>
            {
                e.Property(c => c.DiscountValue).HasPrecision(18, 2);
                e.Property(c => c.MinBasketTotal).HasPrecision(18, 2);
                e.Property(c => c.MaxDiscount).HasPrecision(18, 2);
            });
            builder.Entity<StockMovement>(e => e.Property(s => s.Quantity).HasPrecision(18, 3));
            builder.Entity<RecommendationLog>(e => e.Property(r => r.Score).HasPrecision(10, 6));
            builder.Entity<LookbookItem>(e =>
            {
                e.Property(l => l.PositionX).HasPrecision(7, 4);
                e.Property(l => l.PositionY).HasPrecision(7, 4);
            });
            builder.Entity<BasketLine>(e => e.Property(b => b.DiscountAmount).HasPrecision(18, 2));
            builder.Entity<OrderH>(e => e.Property(o => o.DiscountAmount).HasPrecision(18, 2));

            // Puan sistemi
            builder.Entity<PuanHareket>(e =>
            {
                e.Property(p => p.Puan).HasPrecision(14, 2);
                e.HasIndex(p => p.UserId);
                e.HasIndex(p => new { p.UserId, p.CreatedDate });
            });
            builder.Entity<PuanKatalog>(e => e.Property(p => p.PuanFiyati).HasPrecision(14, 2));
            builder.Entity<PuanKatalogTalep>(e =>
            {
                e.Property(p => p.PuanFiyati).HasPrecision(14, 2);
                e.HasIndex(p => p.UserId);
                e.HasIndex(p => p.Durum);
            });
            builder.Entity<User>(e => e.Property(u => u.PuanBakiyesi).HasPrecision(14, 2));
            builder.Entity<Products>(e => e.Property(p => p.PuanOrani).HasPrecision(7, 4));
            builder.Entity<Category>(e => e.Property(c => c.PuanOrani).HasPrecision(7, 4));
            builder.Entity<Settings>(e =>
            {
                e.Property(s => s.PuanTlDegeri).HasPrecision(10, 4);
                e.Property(s => s.PuanGlobalOrani).HasPrecision(7, 4);
                e.Property(s => s.PuanOdemeBonusOrani).HasPrecision(7, 4);
            });

            // Analytics
            builder.Entity<SalesTarget>(e => e.Property(t => t.TargetAmount).HasPrecision(18, 2));
            builder.Entity<CustomerSegment>(e =>
            {
                e.HasKey(c => c.UserId);
                e.Property(c => c.MonetaryAmount).HasPrecision(18, 2);
                e.HasIndex(c => c.Segment);
            });

            // Unique constraint'ler
            builder.Entity<Coupon>().HasIndex(c => c.Code).IsUnique();
            builder.Entity<ThemeProfile>().HasIndex(t => t.Code).IsUnique();
            builder.Entity<Role>().HasIndex(r => r.Name).IsUnique();
            builder.Entity<Permission>().HasIndex(p => p.Code).IsUnique();
            builder.Entity<BlogPost>().HasIndex(b => b.Slug).IsUnique();
            builder.Entity<BlogTag>().HasIndex(t => t.Slug).IsUnique();
            builder.Entity<Wishlist>().HasIndex(w => new { w.UserId, w.ProductId }).IsUnique();

            // Tablo isimlendirme: yeni entity'ler default (sınıf adı çoğul/tekil DbSet adı)
            // FK ilişkilerini explicit yazmıyoruz — Faz 1'de FK kolonları eklendi,
            // EF Core navigation property gerektirmediğinden FK constraint manuel SQL'de
            // (migration'larda) eklenecek. Bu yaklaşım mevcut N-tier patterne uygun.
        }

        // Mevcut DbSet'ler
        public DbSet<Products> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<TeknikTip> TeknikTip { get; set; }
        public DbSet<Branding> Branding { get; set; }
        public DbSet<Model> Modeller { get; set; }
        public DbSet<Alternatif> Alternatif { get; set; }
        public DbSet<Resim> Resim { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<OrderH> OrderH { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<City> City { get; set; }
        public DbSet<District> District { get; set; }
        public DbSet<Banner> Banner { get; set; }
        public DbSet<Settings> Settings { get; set; }
        public DbSet<Page> Page { get; set; }
        public DbSet<Bank> Bank { get; set; }
        public DbSet<Kargo> Kargo { get; set; }
        public DbSet<BasketLine> BasketLine { get; set; }
        public DbSet<OrderMailAddress> OrderMailAddress { get; set; }
        public DbSet<MailLog> MailLog { get; set; }
        public DbSet<MigrationHistory> MigrationHistory { get; set; }
        public DbSet<SearchKeyword> SearchKeyword { get; set; }
        public DbSet<SearchKeywordMap> SearchKeywordMap { get; set; }
        public DbSet<ProductImages> ProductImages { get; set; }
        public DbSet<TeklifTalep> TeklifTalep { get; set; }

        // Faz 1.B — Dinamik içerik
        public DbSet<ThemeProfile> ThemeProfile { get; set; }
        public DbSet<Slider> Slider { get; set; }
        public DbSet<Announcement> Announcement { get; set; }
        public DbSet<HeroBlock> HeroBlock { get; set; }
        public DbSet<BlogPost> BlogPost { get; set; }
        public DbSet<BlogTag> BlogTag { get; set; }
        public DbSet<BlogPostTag> BlogPostTag { get; set; }
        public DbSet<Lookbook> Lookbook { get; set; }
        public DbSet<LookbookItem> LookbookItem { get; set; }
        public DbSet<ProductGalleryImage> ProductGalleryImage { get; set; }

        // Faz 1.C — E-ticaret eklenti
        public DbSet<Wishlist> Wishlist { get; set; }
        public DbSet<Coupon> Coupon { get; set; }
        public DbSet<ProductReview> ProductReview { get; set; }
        public DbSet<StockMovement> StockMovement { get; set; }

        // Faz 1.D — AI
        public DbSet<AiChatHistory> AiChatHistory { get; set; }
        public DbSet<AiContentSuggestion> AiContentSuggestion { get; set; }
        public DbSet<ProductEmbedding> ProductEmbedding { get; set; }
        public DbSet<RecommendationLog> RecommendationLog { get; set; }

        // Faz 1.E — Admin/Auth
        public DbSet<Role> Role { get; set; }
        public DbSet<Permission> Permission { get; set; }
        public DbSet<RolePermission> RolePermission { get; set; }
        public DbSet<AuditLog> AuditLog { get; set; }
        public DbSet<AdminNotification> AdminNotification { get; set; }

        // Faz 8 — Canlı destek
        public DbSet<SupportMessage> SupportMessage { get; set; }

        // Frontend nav menü (admin /admin/menu)
        public DbSet<NavMenuItem> NavMenuItem { get; set; }

        // Faz 9 — Katalog genişletme
        public DbSet<ProductVariant> ProductVariant { get; set; }
        public DbSet<Collection> Collection { get; set; }
        public DbSet<ProductCollection> ProductCollection { get; set; }
        public DbSet<ColorSwatchGroup> ColorSwatchGroup { get; set; }
        public DbSet<ColorSwatch> ColorSwatch { get; set; }

        // Ürün ailesi ("Opsiyonlar ve Modeller") — GioWeb ile paylaşılan product_alternatives.
        // Yukarıdaki `Alternatif` ile karıştırılmamalı: o, ERP'nin OEM/muadil parça tablosu.
        public DbSet<ProductAlternative> ProductAlternative { get; set; }

        // Kurumsal sitenin ürün galerisi — paylaşılan product_images. Mağazanın kendi
        // ProductImages tablosundan AYRI: bu ürün kimliğiyle, o stok koduyla bağlanır.
        public DbSet<WebProductImage> WebProductImage { get; set; }

        // Kurumsal sitenin marka tablosu — paylaşılan brands. Mağaza yalnız OKUR:
        // markası pasife alınan ürün burada da görünmesin diye
        // (Helpers/ProductVisibility.cs). Mağazanın kendi Branding tablosundan AYRI.
        public DbSet<WebBrand> WebBrand { get; set; }

        // Faz 13 — Sanal POS / ödeme sağlayıcısı yönetimi
        public DbSet<PaymentProvider> PaymentProvider { get; set; }

        // Faz D — Konum bazlı kargo
        public DbSet<ShippingRate> ShippingRate { get; set; }
        public DbSet<ShippingExclusion> ShippingExclusion { get; set; }

        // Puan (sadakat) sistemi
        public DbSet<PuanHareket> PuanHareket { get; set; }
        public DbSet<PuanKatalog> PuanKatalog { get; set; }
        public DbSet<PuanKatalogTalep> PuanKatalogTalep { get; set; }

        // Analiz / Raporlama
        public DbSet<SalesTarget> SalesTarget { get; set; }
        public DbSet<CustomerSegment> CustomerSegment { get; set; }
    }
}
