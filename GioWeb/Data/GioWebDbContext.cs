using Microsoft.EntityFrameworkCore;
using GioWeb.Models;

namespace GioWeb.Data;

public class GioWebDbContext : DbContext
{
    public GioWebDbContext(DbContextOptions<GioWebDbContext> options) : base(options) { }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();
    public DbSet<Slider> Sliders => Set<Slider>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Collection> Collections => Set<Collection>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectImage> ProjectImages => Set<ProjectImage>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<Page> Pages => Set<Page>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<QuoteRequest> QuoteRequests => Set<QuoteRequest>();
    public DbSet<AiChatHistory> AiChatHistory => Set<AiChatHistory>();
    public DbSet<Reference> References => Set<Reference>();
    public DbSet<VisitorLog> VisitorLogs => Set<VisitorLog>();
    public DbSet<SupportMessage> SupportMessages => Set<SupportMessage>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<ProjectSector> ProjectSectors => Set<ProjectSector>();
    public DbSet<AboutContent> About => Set<AboutContent>();
    public DbSet<AboutImage> AboutImages => Set<AboutImage>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<ProductAlternative> ProductAlternatives => Set<ProductAlternative>();
    public DbSet<ColorSwatchGroup> ColorSwatchGroups => Set<ColorSwatchGroup>();
    public DbSet<ColorSwatch> ColorSwatches => Set<ColorSwatch>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<SiteTheme> SiteThemes => Set<SiteTheme>();
    public DbSet<BrandCategoryMapping> BrandCategoryMappings => Set<BrandCategoryMapping>();
    public DbSet<SeoSayfa> SeoSayfalar => Set<SeoSayfa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SeoSayfa>(e =>
        {
            // Slug tek başına unique olamaz: ürün/kategori aynı slug'ı paylaşabiliyor.
            // Asıl anahtar sayfa_tipi + kayit_id.
            e.HasIndex(x => new { x.SayfaTipi, x.KayitId }).IsUnique();
            e.HasIndex(x => new { x.SayfaTipi, x.Slug });
        });

        // Seed default admin user (password: admin123 — SHA256)
        modelBuilder.Entity<AppUser>().HasData(new AppUser
        {
            Id = 1,
            Username = "admin",
            PasswordHash = "240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9", // admin123
            FullName = "Sistem Yöneticisi",
            Role = "Admin",
            IsActive = true,
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        // ---- Kanal filtresi ----
        // Veritabanı GioNextB2C (mağaza) ile paylaşılıyor: `products` ve `categories`
        // tabloları iki uygulamanın kayıtlarını birlikte tutuyor (sunucuda
        // lower_case_table_names=1 olduğu için Products/products aynı tablo).
        // Global filtre 33 Products + 16 Categories sorgu yerini tek noktadan halleder.
        // Mağaza tarafı kendi kayıtlarını `B2C` / `ShowOnB2C` ile filtreler.
        //
        // NOT: Bu iki kolon EF migration ile değil, Program.cs'teki kolon garantisiyle
        // ekleniyor (uygulama EnsureCreatedAsync kullanıyor, Migrate değil). Model ile
        // Migrations/ snapshot'ı bu yüzden ayrışır; ileride `dotnet ef migrations add`
        // çalıştırılırsa bu iki kolon için AddColumn üretecektir — üretilen migration
        // elle boşaltılmalı, aksi halde var olan kolonu tekrar eklemeye çalışır.
        // Admin ekranları ve içe aktarma servisi .IgnoreQueryFilters() kullanır.
        //
        // ---- Marka koşulu ----
        // Bir marka pasife alındığında (brands.IsActive = 0) o markanın ÜRÜNLERİ de
        // sitede görünmez. Ürün satırına dokunulmuyor: kural okuma anında işliyor, yani
        // marka geri açıldığında ürünler aynen döner ve ERP senkronu kararı geri alamaz.
        //
        // Neden global filtre, neden çağırma yerlerinde değil: ürün detayı ailesini
        // (`Opsiyonlar ve Modeller`) `Include(p => p.ProductAlternatives)
        // .ThenInclude(pa => pa.AlternativeProduct)` ile çekiyor. Include ile gelen
        // entity'leri IQueryable üzerine yazılan bir yüklem süzemez — yalnız global
        // filtre süzer. Aksi hâlde pasif markanın ürünü aile şeridinde görünmeye
        // devam ederdi.
        //
        // OLUMSUZ yazıldı ("pasif markası OLMAYAN"), olumlu değil: BrandId ham DDL ile
        // açıldı ve yabancı anahtar kısıtı yok (Program.cs), yani boşta kalan bir id
        // taşıyabilir. Olumlu form (`Any(b => b.Id == p.BrandId && b.IsActive)`) böyle
        // bir satırı siteden tümüyle silerdi; olumsuz form emin olmadığında GÖSTERİR.
        //
        // "Markayı Gizle" (IsHidden) BİLİNÇLİ olarak burada yok — o anahtar yalnız marka
        // adını/logosunu gizler, panelin kendi açıklaması da bunu söylüyor.
        modelBuilder.Entity<Product>().HasQueryFilter(p =>
            p.ShowOnWeb &&
            (p.BrandId == null || !Set<Brand>().Any(b => b.Id == p.BrandId && !b.IsActive)));
        modelBuilder.Entity<Category>().HasQueryFilter(c => c.ShowOnWeb);

        // Category self-referencing (Parent ↔ Children)
        modelBuilder.Entity<Category>()
            .HasOne(c => c.Parent)
            .WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId)
            .OnDelete(DeleteBehavior.SetNull);

        // ProductAlternative configuring
        modelBuilder.Entity<ProductAlternative>()
            .HasOne(pa => pa.Product)
            .WithMany(p => p.ProductAlternatives)
            .HasForeignKey(pa => pa.ProductId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductAlternative>()
            .HasOne(pa => pa.AlternativeProduct)
            .WithMany()
            .HasForeignKey(pa => pa.AlternativeProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
