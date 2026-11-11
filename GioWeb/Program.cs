using System.Text;
using System.Text.Json;
using GioAnaWeb.Core.Media;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using Radzen;
using GioWeb.Data;
using GioWeb.Models;
using GioWeb.Services;
using GioWeb.Services.Scraping;
using GioWeb.Services.Scraping.Brands;
using GioAnaWeb.Core.Ai;

// windows-1254 / iso-8859-9 gibi eski Türkçe siteler (İsaş Demir vb.) için gerekli.
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = WebApplication.CreateBuilder(args);

// Upload limits — aligned across SignalR hub, Kestrel, and form parsing.
// 25 MB = largest admin upload (ProjectSectors 20 MB) + base64/header overhead.
const long UploadLimitBytes = 25L * 1024 * 1024;

builder.Services.Configure<FormOptions>(o =>
{
    o.MultipartBodyLengthLimit = UploadLimitBytes;
    o.ValueLengthLimit = int.MaxValue;
});

builder.WebHost.ConfigureKestrel(o =>
{
    o.Limits.MaxRequestBodySize = UploadLimitBytes;
});

// Radzen services
builder.Services.AddScoped<DialogService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<TooltipService>();
builder.Services.AddScoped<ContextMenuService>();

// Database Configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrEmpty(connectionString))
{
    connectionString = connectionString.Replace("Uid=", "User=").Replace("Pwd=", "Password=");

    builder.Services.AddDbContextFactory<GioWebDbContext>(options =>
    {
        try
        {
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }
        catch
        {
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0)));
        }
    });
}

// Services
builder.Services.AddScoped<AuthService>();
// Ortak AI katmanı: Groq + OpenAI + Anthropic + Gemini + OpenRouter + DeepSeek + Ollama,
// sıra/yedekleme/429 beklemesi ve günlük kota GioAnaWeb.Core/Ai'de. GroqAiService artık
// bunun ince bir sarmalayıcısı — 13 çağıran sayfa değişmedi.
builder.Services.AddSingleton<GioAnaWeb.Core.Ai.IAiSettingsSource, GioWeb.Services.SiteAiSettingsSource>();
builder.Services.AddGioAi(builder.Configuration);
builder.Services.AddScoped<GroqAiService>();
builder.Services.AddScoped<LocalizationService>();
builder.Services.AddScoped<AnalyticsService>();
builder.Services.AddScoped<WishlistService>();
builder.Services.AddScoped<SiteSettingsService>();
builder.Services.AddScoped<ThemeService>();
builder.Services.AddScoped<SeoService>();
builder.Services.AddScoped<SitemapService>();
builder.Services.Configure<GioWeb.Services.SmtpOptions>(builder.Configuration.GetSection(GioWeb.Services.SmtpOptions.SectionName));
builder.Services.AddScoped<GioWeb.Services.EmailService>();
builder.Services.AddSingleton<LiveSupportService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddRadzenComponents();


// HttpClient
builder.Services.AddHttpClient();
builder.Services.AddAntiforgery();

// Marka sitelerinden ürün çekmek için adlı HttpClient — gerçekçi tarayıcı başlıkları
// (bot korumalı siteler için gerekli) + sıkıştırma + yönlendirme takibi.
builder.Services.AddHttpClient("scraper", c =>
{
    c.Timeout = TimeSpan.FromSeconds(30);
    c.DefaultRequestHeaders.UserAgent.ParseAdd(
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
    c.DefaultRequestHeaders.AcceptLanguage.ParseAdd("tr-TR,tr;q=0.9,en;q=0.8");
    c.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml,image/avif,image/webp,*/*;q=0.8");
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    AutomaticDecompression = System.Net.DecompressionMethods.All,
    AllowAutoRedirect = true
});

// Ürün İçe Aktarma — marka scraper'ları, kayıt defteri ve aktarma servisi.
builder.Services.AddScoped<IBrandScraper, DoxaScraper>();
builder.Services.AddScoped<IBrandScraper, DecOfisScraper>();
builder.Services.AddScoped<IBrandScraper, WorkConceptScraper>();
builder.Services.AddScoped<IBrandScraper, FlekssitScraper>();
builder.Services.AddScoped<IBrandScraper, RapidoScraper>();
builder.Services.AddScoped<IBrandScraper, BumobScraper>();
builder.Services.AddScoped<IBrandScraper, BaccataScraper>();
builder.Services.AddScoped<IBrandScraper, ErensanScraper>();
builder.Services.AddScoped<IBrandScraper, KayasanScraper>();
builder.Services.AddScoped<IBrandScraper, SancakliScraper>();
builder.Services.AddScoped<IBrandScraper, AslanogullariScraper>();
builder.Services.AddScoped<IBrandScraper, YilgenciScraper>();
builder.Services.AddScoped<IBrandScraper, KartepeScraper>();
builder.Services.AddScoped<IBrandScraper, OrCelikScraper>();
builder.Services.AddScoped<IBrandScraper, ZaferScraper>();
builder.Services.AddScoped<IBrandScraper, OzelFerforjeScraper>();
builder.Services.AddScoped<IBrandScraper, TopcuKardeslerScraper>();
builder.Services.AddScoped<IBrandScraper, IsasDemirScraper>();
builder.Services.AddScoped<BrandScraperRegistry>();
builder.Services.AddScoped<ProductImportService>();

// Razor + Blazor

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(o =>
    {
        // Production'da exception detayı tarayıcı konsoluna düşsün — sorun teşhisi için.
        o.DetailedErrors = true;
        // Circuit idle/disconnect penceresini genişlet — kullanıcı diyalog açıp 5+ dk
        // bekledikten sonra "No interop methods are registered for renderer 1" yememesi için.
        o.DisconnectedCircuitMaxRetained = 200;
        o.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(15);
        o.JSInteropDefaultCallTimeout = TimeSpan.FromMinutes(2);
    })
    .AddHubOptions(options => {
        options.MaximumReceiveMessageSize = UploadLimitBytes; // Matches Kestrel/FormOptions (25 MB)
        options.ClientTimeoutInterval = TimeSpan.FromMinutes(2);
        options.KeepAliveInterval = TimeSpan.FromSeconds(15);
    });

// Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(60);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseStaticFiles();

// Kendi wwwroot'unda bulunamayan /uploads dosyalarını mağazanın klasöründen sun.
// Veritabanı paylaşılıyor ama dosya sistemi paylaşılmıyor; bu olmadan diğer
// uygulamadan yüklenen kategori/ürün görselleri kırık çıkar. UseStaticFiles'tan
// SONRA gelmeli — kendi dosyaları önceliğini korusun.
app.UseSharedUploads(app.Configuration, app.Logger);
app.UseSession();
app.UseAntiforgery();

// Google keşif: robots.txt + dinamik sitemap (1. sıra garantisi değil; indekslemeyi kolaylaştırır)
app.MapGet("/robots.txt", (HttpRequest req, SitemapService sitemap) =>
{
    var baseUrl = $"{req.Scheme}://{req.Host}";
    return Results.Text(sitemap.BuildRobotsTxt(baseUrl), "text/plain; charset=utf-8");
});
app.MapGet("/sitemap.xml", async (HttpRequest req, SitemapService sitemap) =>
{
    var baseUrl = $"{req.Scheme}://{req.Host}";
    var xml = await sitemap.BuildSitemapXmlAsync(baseUrl);
    return Results.Content(xml, "application/xml; charset=utf-8");
});

// Ziyaretçi analitikleri (public site → beacon)
static string ClientIp(HttpRequest req)
{
    var fwd = req.Headers["X-Forwarded-For"].FirstOrDefault();
    if (!string.IsNullOrWhiteSpace(fwd)) return fwd.Split(',')[0].Trim();
    return req.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "";
}

app.MapPost("/api/analytics/pageview", async (HttpRequest req, AnalyticsService analytics) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    var root = doc.RootElement;
    var url = root.TryGetProperty("url", out var u) ? u.GetString() : null;
    var referrer = root.TryGetProperty("referrer", out var r) ? r.GetString() : null;
    var sessionId = root.TryGetProperty("sessionId", out var s) ? s.GetString() : null;
    var productId = root.TryGetProperty("productId", out var p) && p.ValueKind == JsonValueKind.Number ? p.GetInt32() : (int?)null;
    var categoryId = root.TryGetProperty("categoryId", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : (int?)null;
    if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(sessionId)) return Results.BadRequest();
    var ua = req.Headers.UserAgent.ToString();
    await analytics.LogAsync(ClientIp(req), url!, referrer, ua, sessionId!,
        VisitorLog.EventPageView, productId, categoryId);
    return Results.Ok();
}).DisableAntiforgery();

app.MapPost("/api/analytics/heartbeat", async (HttpRequest req, AnalyticsService analytics) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    var root = doc.RootElement;
    var url = root.TryGetProperty("url", out var u) ? u.GetString() : null;
    var sessionId = root.TryGetProperty("sessionId", out var s) ? s.GetString() : null;
    var seconds = root.TryGetProperty("seconds", out var sec) && sec.ValueKind == JsonValueKind.Number ? sec.GetInt32() : 0;
    if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(sessionId) || seconds <= 0) return Results.BadRequest();
    await analytics.UpdateStayDurationAsync(sessionId!, url!, seconds);
    return Results.Ok();
}).DisableAntiforgery();

app.MapPost("/api/analytics/event", async (HttpRequest req, AnalyticsService analytics) =>
{
    using var doc = await JsonDocument.ParseAsync(req.Body);
    var root = doc.RootElement;
    var url = root.TryGetProperty("url", out var u) ? u.GetString() : "/";
    var sessionId = root.TryGetProperty("sessionId", out var s) ? s.GetString() : null;
    var eventType = root.TryGetProperty("eventType", out var e) ? e.GetString() : null;
    var label = root.TryGetProperty("label", out var l) ? l.GetString() : null;
    var productId = root.TryGetProperty("productId", out var p) && p.ValueKind == JsonValueKind.Number ? p.GetInt32() : (int?)null;
    var categoryId = root.TryGetProperty("categoryId", out var c) && c.ValueKind == JsonValueKind.Number ? c.GetInt32() : (int?)null;
    if (string.IsNullOrWhiteSpace(sessionId) || string.IsNullOrWhiteSpace(eventType)) return Results.BadRequest();
    var ua = req.Headers.UserAgent.ToString();
    var referrer = req.Headers.Referer.ToString();
    await analytics.LogAsync(ClientIp(req), url ?? "/", referrer, ua, sessionId!,
        eventType!, productId, categoryId, label);
    return Results.Ok();
}).DisableAntiforgery();

app.MapRazorComponents<GioWeb.Components.App>()
    .AddInteractiveServerRenderMode();

// Ensure database tables are created
try
{
    using var scope = app.Services.CreateScope();
    var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<GioWebDbContext>>();
    using var db = await dbFactory.CreateDbContextAsync();
    
    // EnsureCreated creates tables if DB is entirely empty
    await db.Database.EnsureCreatedAsync();
    
    // EXHAUSTIVE COLUMN SYNC (Ensures all language columns exist)
    var syncStatements = new List<string>();
    
    string[] langs = { "En", "De", "Fr", "Es", "It", "Pt", "Ar" };
    
    // Products — tüm dil kolonları model tarafında nullable; DB'yi de nullable'a çek
    foreach(var l in langs) {
        syncStatements.Add($"ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `Name{l}` varchar(200) NULL");
        syncStatements.Add($"ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `Desc{l}` text NULL");
        syncStatements.Add($"ALTER TABLE `products` MODIFY `Name{l}` varchar(200) NULL");
        syncStatements.Add($"ALTER TABLE `products` MODIFY `Desc{l}` text NULL");
    }
    // TR kolonları langs dizisinde yok — ayrıca nullable'a çek
    syncStatements.Add("ALTER TABLE `products` MODIFY `NameTr` varchar(200) NULL");
    syncStatements.Add("ALTER TABLE `products` MODIFY `DescTr` text NULL");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `ImageUrl` varchar(500) NULL");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `Slug` varchar(200) NOT NULL DEFAULT ''");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `IsFeatured` tinyint(1) NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `IsActive` tinyint(1) NOT NULL DEFAULT 1");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `SortOrder` int NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `Width` varchar(100) NULL");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `Depth` varchar(100) NULL");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `Height` varchar(100) NULL");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `ProductCode` varchar(100) NULL");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `ExternalUrl` varchar(500) NULL");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `DeliveryTime` varchar(100) NULL");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)");

    // Kanal bayrağı — veritabanı GioNextB2C (mağaza) ile paylaşıldığında hangi kaydın
    // kurumsal sitede görüneceğini belirler. GioWebDbContext'te global query filter var,
    // bu yüzden kolonun VAR OLMASI zorunlu: eksikse uygulama "Unknown column" ile açılmaz.
    // Varsayılan 1 — mevcut kayıtlar ve GioWeb'in kendi eklediklerini görünür tutar.
    syncStatements.AddRange(GioAnaWeb.Core.Catalog.SharedCatalogSchema.Statements());

    // Product Variants
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `product_variants` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `ProductId` int NOT NULL,
        `VariantCode` varchar(100) NULL,
        `Width` varchar(100) NULL,
        `Depth` varchar(100) NULL,
        `Height` varchar(100) NULL,
        `VectorImageUrl` varchar(500) NULL,
        `SalePrice` decimal(18,2) NOT NULL DEFAULT 0,
        `SortOrder` int NOT NULL DEFAULT 0,
        `IsActive` tinyint(1) NOT NULL DEFAULT 1,
        PRIMARY KEY (`Id`),
        CONSTRAINT `FK_product_variants_products` FOREIGN KEY (`ProductId`) REFERENCES `products` (`Id`) ON DELETE CASCADE
    )");

    // Projects
    foreach (var l in langs)
    {
        syncStatements.Add($"ALTER TABLE `projects` ADD COLUMN IF NOT EXISTS `Title{l}` varchar(200) NULL");
        syncStatements.Add($"ALTER TABLE `projects` MODIFY `Title{l}` varchar(200) NULL");
        syncStatements.Add($"ALTER TABLE `projects` ADD COLUMN IF NOT EXISTS `Desc{l}` text NULL");
        syncStatements.Add($"ALTER TABLE `projects` MODIFY `Desc{l}` text NULL");
    }
    syncStatements.Add("ALTER TABLE `projects` ADD COLUMN IF NOT EXISTS `Slug` varchar(200) NULL");
    syncStatements.Add("ALTER TABLE `projects` MODIFY `Slug` varchar(200) NULL");
    syncStatements.Add("ALTER TABLE `projects` ADD COLUMN IF NOT EXISTS `ImageUrl` varchar(500) NULL");
    syncStatements.Add("ALTER TABLE `projects` ADD COLUMN IF NOT EXISTS `IsFeatured` tinyint(1) NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `projects` ADD COLUMN IF NOT EXISTS `IsActive` tinyint(1) NOT NULL DEFAULT 1");
    syncStatements.Add("ALTER TABLE `projects` ADD COLUMN IF NOT EXISTS `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)");
    syncStatements.Add("ALTER TABLE `projects` ADD COLUMN IF NOT EXISTS `ProjectSectorId` int NULL");
    syncStatements.Add("ALTER TABLE `projects` MODIFY `ClientName` varchar(200) NULL");
    syncStatements.Add("ALTER TABLE `projects` MODIFY `Sector` varchar(100) NULL");
    syncStatements.Add("ALTER TABLE `projects` MODIFY `ServiceType` varchar(100) NULL");

    // Project Sectors
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `project_sectors` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `NameTr` varchar(100) NOT NULL,
        `NameEn` varchar(100) NOT NULL DEFAULT '',
        `NameDe` varchar(100) NOT NULL DEFAULT '',
        `NameFr` varchar(100) NOT NULL DEFAULT '',
        `NameEs` varchar(100) NOT NULL DEFAULT '',
        `NameIt` varchar(100) NOT NULL DEFAULT '',
        `NamePt` varchar(100) NOT NULL DEFAULT '',
        `NameAr` varchar(100) NOT NULL DEFAULT '',
        `ImageUrl` varchar(500) NULL,
        `Slug` varchar(200) NULL,
        `SortOrder` int NOT NULL DEFAULT 0,
        `IsActive` tinyint(1) NOT NULL DEFAULT 1,
        PRIMARY KEY (`Id`)
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");

    // Categories
    foreach(var l in langs) {
        syncStatements.Add($"ALTER TABLE `categories` ADD COLUMN IF NOT EXISTS `Name{l}` varchar(200) NOT NULL DEFAULT ''");
    }
    // Alt kategori desteği — eski DB'lerde kolon yoksa ekle.
    syncStatements.Add("ALTER TABLE `categories` ADD COLUMN IF NOT EXISTS `ParentId` int NULL");
    // Model'de bu alanlar string? — eski DB'lerde NOT NULL kalmış olunca AI çevirmeden
    // veya resim seçmeden kategori kaydetmek patlıyor. Hepsini NULL'a çek.
    syncStatements.Add("ALTER TABLE `categories` MODIFY COLUMN `ImageUrl` varchar(500) NULL");
    syncStatements.Add("ALTER TABLE `categories` MODIFY COLUMN `Slug` varchar(200) NULL");
    foreach (var l in langs)
        syncStatements.Add($"ALTER TABLE `categories` MODIFY COLUMN `Name{l}` varchar(200) NULL");

    // Sliders
    foreach(var l in langs) {
        syncStatements.Add($"ALTER TABLE `sliders` ADD COLUMN IF NOT EXISTS `Title{l}` varchar(200) NOT NULL DEFAULT ''");
        syncStatements.Add($"ALTER TABLE `sliders` ADD COLUMN IF NOT EXISTS `Subtitle{l}` varchar(500) NOT NULL DEFAULT ''");
    }

    // Blog
    foreach(var l in langs) {
        syncStatements.Add($"ALTER TABLE `blog_posts` ADD COLUMN IF NOT EXISTS `Title{l}` varchar(200) NOT NULL DEFAULT ''");
        syncStatements.Add($"ALTER TABLE `blog_posts` ADD COLUMN IF NOT EXISTS `Content{l}` longtext NOT NULL DEFAULT ''");
    }

    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `contact_messages` (`Id` int NOT NULL AUTO_INCREMENT, `Name` varchar(100) NOT NULL, `Email` varchar(100) NOT NULL, `Phone` varchar(30) NULL, `Subject` varchar(200) NULL, `Message` text NOT NULL, `IsRead` tinyint(1) NOT NULL DEFAULT 0, `CreatedAt` datetime(6) NOT NULL, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add("ALTER TABLE `contact_messages` ADD COLUMN IF NOT EXISTS `Phone` varchar(30) NULL");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `quote_requests` (`Id` int NOT NULL AUTO_INCREMENT, `Name` varchar(100) NOT NULL, `Email` varchar(100) NOT NULL, `Phone` varchar(20) NULL, `Company` varchar(200) NULL, `RequestType` varchar(50) NULL, `Details` text NOT NULL, `Status` varchar(50) NOT NULL DEFAULT 'Beklemede', `RepliedAt` datetime(6) NULL, `IsRead` tinyint(1) NOT NULL DEFAULT 0, `CreatedAt` datetime(6) NOT NULL, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"ALTER TABLE `quote_requests` ADD COLUMN IF NOT EXISTS `Status` varchar(50) NOT NULL DEFAULT 'Beklemede';");
    syncStatements.Add(@"ALTER TABLE `quote_requests` ADD COLUMN IF NOT EXISTS `RepliedAt` datetime(6) NULL;");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `visitor_logs` (`Id` int NOT NULL AUTO_INCREMENT, `IpAddress` varchar(50) NOT NULL, `Country` varchar(100) NULL, `City` varchar(100) NULL, `PageUrl` varchar(500) NOT NULL, `Referrer` varchar(500) NULL, `UserAgent` varchar(500) NULL, `StayDurationSeconds` int NOT NULL DEFAULT 0, `Timestamp` datetime(6) NOT NULL, `SessionId` varchar(50) NOT NULL, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add("ALTER TABLE `visitor_logs` ADD COLUMN IF NOT EXISTS `EventType` varchar(40) NOT NULL DEFAULT 'pageview'");
    syncStatements.Add("ALTER TABLE `visitor_logs` ADD COLUMN IF NOT EXISTS `DeviceOs` varchar(40) NULL");
    syncStatements.Add("ALTER TABLE `visitor_logs` ADD COLUMN IF NOT EXISTS `Browser` varchar(40) NULL");
    syncStatements.Add("ALTER TABLE `visitor_logs` ADD COLUMN IF NOT EXISTS `ProductId` int NULL");
    syncStatements.Add("ALTER TABLE `visitor_logs` ADD COLUMN IF NOT EXISTS `CategoryId` int NULL");
    syncStatements.Add("ALTER TABLE `visitor_logs` ADD COLUMN IF NOT EXISTS `EventLabel` varchar(200) NULL");
    syncStatements.Add("ALTER TABLE `visitor_logs` ADD INDEX IF NOT EXISTS `ix_visitor_logs_ts` (`Timestamp`)");
    syncStatements.Add("ALTER TABLE `visitor_logs` ADD INDEX IF NOT EXISTS `ix_visitor_logs_session` (`SessionId`)");
    syncStatements.Add("ALTER TABLE `visitor_logs` ADD INDEX IF NOT EXISTS `ix_visitor_logs_event` (`EventType`)");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `product_images` (`Id` int NOT NULL AUTO_INCREMENT, `ProductId` int NOT NULL, `ImageUrl` varchar(500) NOT NULL, `SortOrder` int NOT NULL DEFAULT 0, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `project_images` (`Id` int NOT NULL AUTO_INCREMENT, `ProjectId` int NOT NULL, `ImageUrl` varchar(500) NOT NULL, `SortOrder` int NOT NULL DEFAULT 0, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `references` (`Id` int NOT NULL AUTO_INCREMENT, `CompanyName` varchar(200) NOT NULL, `LogoUrl` varchar(500) NULL, `WebUrl` varchar(500) NULL, `SortOrder` int NOT NULL DEFAULT 0, `IsActive` tinyint(1) NOT NULL DEFAULT 1, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `support_messages` (`Id` int NOT NULL AUTO_INCREMENT, `SessionId` varchar(200) NOT NULL, `SenderName` varchar(200) NOT NULL, `Message` text NOT NULL, `IsFromAdmin` tinyint(1) NOT NULL, `CreatedAt` datetime(6) NOT NULL, `IsRead` tinyint(1) NOT NULL DEFAULT 0, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `brands` (`Id` int NOT NULL AUTO_INCREMENT, `Name` varchar(200) NOT NULL, `Slug` varchar(200) NOT NULL, `ImageUrl` varchar(500) NOT NULL, `DescriptionTr` text NULL, `DescriptionEn` text NULL, `IsActive` tinyint(1) NOT NULL DEFAULT 1, `SortOrder` int NOT NULL DEFAULT 0, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"ALTER TABLE `brands` ADD COLUMN IF NOT EXISTS `WebsiteUrl` varchar(500) NULL;");
    syncStatements.Add(@"ALTER TABLE `brands` ADD COLUMN IF NOT EXISTS `IsHidden` tinyint(1) NOT NULL DEFAULT 0;");
    syncStatements.Add(@"ALTER TABLE `brands` ADD COLUMN IF NOT EXISTS `ClickAction` int NOT NULL DEFAULT 0;");
    // Ürün İçe Aktarma — marka kategorisi ↔ iç kategori eşleştirmeleri
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `brand_category_mappings` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `BrandId` int NOT NULL,
        `ExternalCategoryId` varchar(300) NULL,
        `ExternalCategoryName` varchar(300) NULL,
        `ExternalCategoryUrl` varchar(500) NULL,
        `CategoryId` int NULL,
        `UpdatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
        PRIMARY KEY (`Id`),
        UNIQUE KEY `ux_bcm_brand_extcat` (`BrandId`, `ExternalCategoryId`)
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"ALTER TABLE `products` MODIFY `ExternalUrl` varchar(500) NULL;");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `about` (`Id` int NOT NULL AUTO_INCREMENT, `TitleTr` varchar(500) NULL, `TitleEn` varchar(500) NULL, `TitleDe` varchar(500) NULL, `TitleFr` varchar(500) NULL, `TitleEs` varchar(500) NULL, `TitleIt` varchar(500) NULL, `TitlePt` varchar(500) NULL, `TitleAr` varchar(500) NULL, `ContentTr` longtext NULL, `ContentEn` longtext NULL, `ContentDe` longtext NULL, `ContentFr` longtext NULL, `ContentEs` longtext NULL, `ContentIt` longtext NULL, `ContentPt` longtext NULL, `ContentAr` longtext NULL, `ProjectsCount` int NOT NULL DEFAULT 0, `ExperienceYears` int NOT NULL DEFAULT 0, `HappyCustomers` int NOT NULL DEFAULT 0, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `about_images` (`Id` int NOT NULL AUTO_INCREMENT, `AboutContentId` int NOT NULL, `ImageUrl` varchar(500) NOT NULL, `SortOrder` int NOT NULL DEFAULT 0, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `announcements` (`Id` int NOT NULL AUTO_INCREMENT, `TitleTr` varchar(500) NOT NULL, `TitleEn` varchar(500) NULL, `DescriptionTr` text NULL, `DescriptionEn` text NULL, `ImageUrl` varchar(500) NULL, `ActionUrl` varchar(500) NULL, `CreatedAt` datetime NOT NULL, `ExpiryDate` datetime NULL, `IsActive` tinyint(1) NOT NULL DEFAULT 1, `SortOrder` int NOT NULL DEFAULT 0, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"ALTER TABLE `about_images` ADD COLUMN IF NOT EXISTS `AboutContentId` int NOT NULL DEFAULT 0;");
    // Eski şemada AboutId vardı; EF AboutContentId yazar — AboutId kalırsa INSERT patlar
    syncStatements.Add(@"UPDATE `about_images` SET `AboutContentId` = `AboutId` WHERE (`AboutContentId` IS NULL OR `AboutContentId` = 0) AND `AboutId` IS NOT NULL AND `AboutId` <> 0;");
    syncStatements.Add(@"ALTER TABLE `about_images` DROP COLUMN IF EXISTS `AboutId`;");
    // About page 'BİZ KİMİZ?' overline — 8 dil
    foreach (var l in new[] { "Tr", "En", "De", "Fr", "Es", "It", "Pt", "Ar" })
    {
        syncStatements.Add($"ALTER TABLE `about` ADD COLUMN IF NOT EXISTS `Subtitle{l}` varchar(500) NULL");
    }
    syncStatements.Add(@"ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `BrandId` int NULL;");
    // COLOR SWATCH TABLES
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `color_swatch_groups` (`Id` int NOT NULL AUTO_INCREMENT, `Name` varchar(200) NOT NULL, `MaterialType` varchar(50) NOT NULL, `SubType` varchar(100) NULL, `ImageUrl` varchar(500) NULL, `IsActive` tinyint(1) NOT NULL DEFAULT 1, `SortOrder` int NOT NULL DEFAULT 0, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `color_swatches` (`Id` int NOT NULL AUTO_INCREMENT, `GroupId` int NOT NULL, `Code` varchar(100) NOT NULL, `Description` varchar(300) NULL, `ImageUrl` varchar(500) NULL, `IsActive` tinyint(1) NOT NULL DEFAULT 1, `SortOrder` int NOT NULL DEFAULT 0, PRIMARY KEY (`Id`)) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    // Product material type columns
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `HasMetal` tinyint(1) NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `HasWood` tinyint(1) NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `products` ADD COLUMN IF NOT EXISTS `HasUpholstery` tinyint(1) NOT NULL DEFAULT 0");

    // SEO SAYFA (ürün / kategori / CMS sayfa meta)
    // Not: slug tek başına UNIQUE değil — ürün/kategori aynı slug'ı paylaşabiliyor (Duplicate entry hatası).
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `seo_sayfa` (
        `id` INT NOT NULL AUTO_INCREMENT,
        `sayfa_tipi` VARCHAR(30) NOT NULL,
        `kayit_id` INT NOT NULL,
        `slug` VARCHAR(200) NOT NULL,
        `seo_baslik` VARCHAR(70) NULL,
        `meta_aciklama` VARCHAR(170) NULL,
        `canonical_url` VARCHAR(300) NULL,
        `og_gorsel` VARCHAR(500) NULL,
        `noindex` TINYINT(1) NOT NULL DEFAULT 0,
        `guncelleme` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
        PRIMARY KEY (`id`),
        UNIQUE KEY `ux_seo_sayfa_tip_kayit` (`sayfa_tipi`, `kayit_id`),
        KEY `ix_seo_sayfa_tip_slug` (`sayfa_tipi`, `slug`)
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    // Eski kurulumlarda global slug unique index'ini kaldır (Duplicate entry '…' for key 'slug').
    // IF EXISTS bazı MySQL sürümlerinde yok; try/catch ile yutulur.
    syncStatements.Add("ALTER TABLE `seo_sayfa` DROP INDEX `ux_seo_sayfa_slug`");
    syncStatements.Add("ALTER TABLE `seo_sayfa` DROP INDEX `slug`");
    syncStatements.Add("ALTER TABLE `seo_sayfa` MODIFY COLUMN `og_gorsel` VARCHAR(500) NULL");
    syncStatements.Add("ALTER TABLE `seo_sayfa` ADD INDEX `ix_seo_sayfa_tip_slug` (`sayfa_tipi`, `slug`)");

    // SITE THEMES
    syncStatements.Add(@"CREATE TABLE IF NOT EXISTS `site_themes` (
        `Id` int NOT NULL AUTO_INCREMENT,
        `Name` varchar(100) NOT NULL,
        `Slug` varchar(100) NOT NULL,
        `IconEmoji` varchar(16) NULL,
        `AccentColor` varchar(16) NOT NULL DEFAULT '#c41e1e',
        `SecondaryColor` varchar(16) NOT NULL DEFAULT '#475569',
        `TextColor` varchar(16) NOT NULL DEFAULT '#1e293b',
        `HeadingColor` varchar(16) NOT NULL DEFAULT '#1e293b',
        `HeaderBgColor` varchar(16) NOT NULL DEFAULT '#fdf2e9',
        `FontFamily` varchar(200) NOT NULL DEFAULT '''Inter'', sans-serif',
        `FontSize` int NOT NULL DEFAULT 16,
        `IsActive` tinyint(1) NOT NULL DEFAULT 0,
        `IsBuiltIn` tinyint(1) NOT NULL DEFAULT 0,
        `CreatedAt` datetime(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
        PRIMARY KEY (`Id`),
        UNIQUE KEY `ux_site_themes_slug` (`Slug`)
    ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;");
    // Seasonal + music columns (added incrementally so existing installs upgrade)
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `IsSeasonal` tinyint(1) NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `StartMonth` int NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `StartDay` int NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `EndMonth` int NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `EndDay` int NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `BackgroundMusicUrl` varchar(500) NULL");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `IsMusicEnabled` tinyint(1) NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `IsEnabled` tinyint(1) NOT NULL DEFAULT 1");
    // Faz 6 — layout/hero/products/footer varyant kolonları (Default = 0)
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `LayoutVariant` int NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `HeroVariant` int NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `ProductsVariant` int NOT NULL DEFAULT 0");
    syncStatements.Add("ALTER TABLE `site_themes` ADD COLUMN IF NOT EXISTS `FooterVariant` int NOT NULL DEFAULT 0");

    // Announcements
    foreach (var l in langs)
    {
        syncStatements.Add($"ALTER TABLE `announcements` ADD COLUMN IF NOT EXISTS `Title{l}` varchar(500) NULL");
        syncStatements.Add($"ALTER TABLE `announcements` ADD COLUMN IF NOT EXISTS `Description{l}` text NULL");
    }

    foreach (var sql in syncStatements)
    {
        try { await db.Database.ExecuteSqlRawAsync(sql); }
        catch { /* Fallback or ignore */ }
    }

    Console.WriteLine("✅ Veritabanı şeması ve dil kolonları kontrol edildi.");

    // Seed admin check
    var userCount = await db.AppUsers.CountAsync();
    if (userCount == 0)
    {
        db.AppUsers.Add(new AppUser {
            Username = "admin",
            PasswordHash = AuthService.HashPassword("admin123"),
            FullName = "Sistem Yöneticisi",
            Role = "Admin",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        Console.WriteLine("👤 Varsayılan admin oluşturuldu.");
    }

    // BRAND SEED & BACKFILL — sentinel'li; kullanıcı silince geri gelmesin.
    const string doxaSeedKey = "doxa_seeded";
    var doxaSeededFlag = await db.SiteSettings.FirstOrDefaultAsync(s => s.Key == doxaSeedKey);
    var doxaBrand = await db.Brands.FirstOrDefaultAsync(b => b.Name == "DOXA");
    if (doxaSeededFlag == null && doxaBrand != null)
    {
        // Migration: önceden seed çalışmış (sentinel yokken Doxa zaten oluşturulmuş).
        db.SiteSettings.Add(new SiteSetting { Key = doxaSeedKey, Value = "1" });
        await db.SaveChangesAsync();
    }
    else if (doxaSeededFlag == null && doxaBrand == null)
    {
        doxaBrand = new Brand { Name = "DOXA", Slug = "doxa", ImageUrl = "https://doxa.com.tr/media/xrzlnmo0/smart-banner.jpg", DescriptionTr = "Doxa Ofis Mobilyaları" };
        db.Brands.Add(doxaBrand);
        db.SiteSettings.Add(new SiteSetting { Key = doxaSeedKey, Value = "1" });
        await db.SaveChangesAsync();
    }

    // ANNOUNCEMENT SEED — sentinel'li; kullanıcı silince geri gelmesin.
    const string annSeedKey = "default_announcement_seeded";
    var annSeededFlag = await db.SiteSettings.FirstOrDefaultAsync(s => s.Key == annSeedKey);
    var annCount = await db.Announcements.CountAsync();
    if (annSeededFlag == null && annCount > 0)
    {
        // Migration: sentinel yokken duyuru zaten varmış.
        db.SiteSettings.Add(new SiteSetting { Key = annSeedKey, Value = "1" });
        await db.SaveChangesAsync();
    }
    else if (annSeededFlag == null && annCount == 0)
    {
        db.Announcements.Add(new Announcement {
            TitleTr = "Yeni Sezon Koleksiyonu Yayında!",
            TitleEn = "New Season Collection is Live!",
            TitleAr = "مجموعة الموسم الجديد متاحة الآن!",
            DescriptionTr = "Modern ofis mobilyalarında en yeni trendleri keşfedin. Proffice kalitesiyle çalışma alanlarınızı dönüştürün.",
            DescriptionEn = "Discover the latest trends in modern office furniture. Transform your workspaces with Proffice quality.",
            DescriptionAr = "اكتشف أحدث الاتجاهات في الأثاث المكتبي الحديث. قم بتحويل مساحات عملك بجودة Proffice.",
            ImageUrl = "https://images.unsplash.com/photo-1497366216548-37526070297c?auto=format&fit=crop&q=80&w=2601",
            IsActive = true,
            CreatedAt = DateTime.Now,
            SortOrder = 1
        });
        await db.SaveChangesAsync();
    }
    else
    {
        // Populate all 8 languages for the default announcement if they are missing
        var firstAnn = await db.Announcements.FirstOrDefaultAsync(a => a.TitleTr == "Yeni Sezon Koleksiyonu Yayında!");
        if (firstAnn != null)
        {
            bool changed = false;
            if (string.IsNullOrEmpty(firstAnn.TitleEn)) { firstAnn.TitleEn = "New Season Collection is Live!"; changed = true; }
            if (string.IsNullOrEmpty(firstAnn.DescriptionEn)) { firstAnn.DescriptionEn = "Discover the latest trends in modern office furniture. Transform your workspaces with Proffice quality."; changed = true; }
            
            if (string.IsNullOrEmpty(firstAnn.TitleAr)) { firstAnn.TitleAr = "مجموعة الموسم الجديد متاحة الآن!"; changed = true; }
            if (string.IsNullOrEmpty(firstAnn.DescriptionAr)) { firstAnn.DescriptionAr = "اكتشف أحدث الاتجاهات في الأثاث المكتبي الحديث. قم بتحويل مساحات عملك بجودة Proffice."; changed = true; }
            
            if (string.IsNullOrEmpty(firstAnn.TitleDe)) { firstAnn.TitleDe = "Neue Saison-Kollektion ist live!"; changed = true; }
            if (string.IsNullOrEmpty(firstAnn.DescriptionDe)) { firstAnn.DescriptionDe = "Entdecken Sie die neuesten Trends bei modernen Büromöbeln. Verwandeln Sie Ihre Arbeitsbereiche mit Proffice-Qualität."; changed = true; }
            
            if (string.IsNullOrEmpty(firstAnn.TitleFr)) { firstAnn.TitleFr = "La collection de la nouvelle saison est en ligne !"; changed = true; }
            if (string.IsNullOrEmpty(firstAnn.DescriptionFr)) { firstAnn.DescriptionFr = "Découvrez les dernières tendances en matière de mobilier de bureau moderne. Transformez vos espaces de travail avec la qualité Proffice."; changed = true; }
            
            if (string.IsNullOrEmpty(firstAnn.TitleEs)) { firstAnn.TitleEs = "¡La colección de la nueva temporada ya está disponible!"; changed = true; }
            if (string.IsNullOrEmpty(firstAnn.DescriptionEs)) { firstAnn.DescriptionEs = "Descubra las últimas tendencias en mobiliario de oficina moderno. Transforme sus espacios de trabajo con la calidad de Proffice."; changed = true; }
            
            if (string.IsNullOrEmpty(firstAnn.TitleIt)) { firstAnn.TitleIt = "La collezione della nuova stagione è online!"; changed = true; }
            if (string.IsNullOrEmpty(firstAnn.DescriptionIt)) { firstAnn.DescriptionIt = "Scopri le ultime tendenze nell'arredamento per ufficio moderno. Trasforma i tuoi spazi di lavoro con la qualità Proffice."; changed = true; }
            
            if (string.IsNullOrEmpty(firstAnn.TitlePt)) { firstAnn.TitlePt = "A coleção da nova temporada está no ar!"; changed = true; }
            if (string.IsNullOrEmpty(firstAnn.DescriptionPt)) { firstAnn.DescriptionPt = "Descubra as últimas tendências em mobiliário de escritório moderno. Transforme os seus espaços de trabalho com a qualidade Proffice."; changed = true; }

            if (changed) await db.SaveChangesAsync();
        }
    }
    
    if (doxaBrand != null)
    {
        var productsToLink = await db.Products.Where(p => p.BrandId == null && p.NameTr.Contains("(DOXA)")).ToListAsync();
        if (productsToLink.Any())
        {
            foreach (var p in productsToLink) p.BrandId = doxaBrand.Id;
            await db.SaveChangesAsync();
            Console.WriteLine("🏷️ Mevcut Doxa ürünleri Marka tablosuna bağlandı.");
        }
    }

    // NORD-DOXA ROBUST SEED (For Verification)
    // IgnoreQueryFilters ŞART: Product'ın global sorgu filtresi artık markanın aktifliğine
    // de bakıyor. DOXA markası pasife alınırsa bu arama boş dönerdi ve görsel/varyant
    // tamamlaması sessizce atlanırdı — tohum kodu her zaman ham veriyi görmeli.
    var nordDoxa = await db.Products.IgnoreQueryFilters().Include(p => p.Images).Include(p => p.Variants).FirstOrDefaultAsync(p => p.Slug == "nord-doxa");
    if (nordDoxa != null)
    {
        // Add Images if missing
        if (!nordDoxa.Images.Any())
        {
            db.ProductImages.AddRange(
                new ProductImage { ProductId = nordDoxa.Id, ImageUrl = "https://doxa.com.tr/media/xrzlnmo0/smart-banner.jpg", SortOrder = 1 },
                new ProductImage { ProductId = nordDoxa.Id, ImageUrl = "https://images.unsplash.com/photo-1497366216548-37526070297c?auto=format&fit=crop&q=80&w=2601", SortOrder = 2 }
            );
        }

        // Add Variants if missing
        if (!nordDoxa.Variants.Any())
        {
            db.ProductVariants.AddRange(
                new ProductVariant { ProductId = nordDoxa.Id, VariantCode = "ND-120", Width = "120", Depth = "70", Height = "75", IsActive = true, SortOrder = 1 },
                new ProductVariant { ProductId = nordDoxa.Id, VariantCode = "ND-140", Width = "140", Depth = "80", Height = "75", IsActive = true, SortOrder = 2 },
                new ProductVariant { ProductId = nordDoxa.Id, VariantCode = "ND-160", Width = "160", Depth = "80", Height = "75", IsActive = true, SortOrder = 3 }
            );
        }
        
        nordDoxa.HasMetal = true;
        nordDoxa.HasWood = true;
        nordDoxa.HasUpholstery = true;
        
        await db.SaveChangesAsync();
        Console.WriteLine("🚀 Nord Doxa test verileri güncellendi.");
    }
    // ABOUT SEED
    var about = await db.About.FirstOrDefaultAsync();
    if (about == null)
    {
        db.About.Add(new AboutContent {
            TitleTr = "Hakkımızda",
            ContentTr = "Proffice olarak, yılların deneyimiyle ofis mobilyası sektöründe öncü bir konumdayız. Modern tasarım anlayışımız ve kaliteli üretim süreçlerimizle, işletmelerin çalışma alanlarını dönüştürüyoruz.",
            TitleEn = "About Us",
            ContentEn = "As Proffice, we are in a leading position in the office furniture sector with years of experience. With our modern design approach and quality production processes, we transform the workspaces of businesses.",
            TitleAr = "من نحن",
            ContentAr = "بصفتنا Proffice، نحن في مكانة رائدة في قطاع الأثاث المكتبي بفضل سنوات من الخبرة. من خلال نهج التصميم الحديث وعمليات الإنتاج عالية الجودة، نقوم بتحويل مساحات العمل للشركات.",
            ProjectsCount = 500,
            ExperienceYears = 15,
            HappyCustomers = 1000
        });
        await db.SaveChangesAsync();
        Console.WriteLine("📖 Varsayılan Hakkımızda sayfası oluşturuldu.");
    }

    // WORK CONCEPT SEED — sadece İLK kurulumda çalışsın.
    // Kullanıcı silince geri gelmesin diye `work_concept_seeded` sentinel'i ile guard ediyoruz.
    try
    {
    const string seedKey = "work_concept_seeded";
    var seededFlag = await db.SiteSettings.FirstOrDefaultAsync(s => s.Key == seedKey);

    // Migration tuzağı: sentinel olmayan ama Work Concept markası zaten oluşturulmuş
    // (yani seed önceki sürümlerde çalışmış) DB'lerde tekrar seed etmeyelim — kullanıcı
    // silmiş olabilir; geri eklemek üretim verisini bozar.
    if (seededFlag == null && await db.Brands.AnyAsync(b => b.Name == "WORK CONCEPT"))
    {
        db.SiteSettings.Add(new SiteSetting { Key = seedKey, Value = "1" });
        await db.SaveChangesAsync();
        Console.WriteLine("ℹ️ Work Concept markası zaten var — seed atlandı, sentinel kaydedildi.");
    }
    else if (seededFlag?.Value == "1")
    {
        Console.WriteLine("ℹ️ Work Concept seed daha önce çalıştı — atlandı.");
    }
    else
    {
    var workBrand = await db.Brands.FirstOrDefaultAsync(b => b.Name == "WORK CONCEPT");
    if (workBrand == null)
    {
        workBrand = new Brand { Name = "WORK CONCEPT", Slug = "work-concept", ImageUrl = "https://www.workconcept.com.tr/public/images/logo.png", DescriptionTr = "Work Concept Ofis Mobilyaları" };
        db.Brands.Add(workBrand);
        await db.SaveChangesAsync();
    }
    var seatingCat = await db.Categories.FirstOrDefaultAsync(c => c.NameTr == "KOLTUK VE KANEPELER");
    if (seatingCat == null)
    {
        seatingCat = new Category { NameTr = "KOLTUK VE KANEPELER", Slug = "koltuk-ve-kanepeler", IsActive = true };
        db.Categories.Add(seatingCat);
        await db.SaveChangesAsync();
    }
    var wcProds = new[] {
        new { n = "Lupin", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523151306_1.jpg" },
        new { n = "Apollo", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523151253_1.jpg" },
        new { n = "Othello", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523151241_1.jpg" },
        new { n = "Pisagor", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523151230_1.jpg" },
        new { n = "Maxwell", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523151215_1.jpg" },
        new { n = "Orion", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523151150_1.jpg" },
        new { n = "Chopin", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523151138_1.jpg" },
        new { n = "Galileo", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523152006_1.jpg" },
        new { n = "Ilyada", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523151352_1.jpg" },
        new { n = "Vivaldi", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523150618_1.jpg" },
        new { n = "Lena", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523143625_1.jpg" },
        new { n = "Nairobi", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220127215726_nairobi-kapak.jpg" },
        new { n = "Mercury", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220127215925_mercury-kapak.jpg" },
        new { n = "Styleen", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220123120429_styleen.jpg" },
        new { n = "Sofya", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220123120523_sofya.jpg" },
        new { n = "Dublin", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220123220554_work-0000s-0241-06-ocak-w.jpg" },
        new { n = "Work", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220123120623_work.jpg" },
        new { n = "Venedik", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220125020911_work-0000s-0225-06-ocak-w.jpg" },
        new { n = "Londra", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220123120802_londra.jpg" },
        new { n = "Amedeus", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220123213752_work-0000s-0212-06-ocak-w.jpg" },
        new { n = "Mozart", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220123120949_mozart.jpg" },
        new { n = "Poseidon", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220123121033_poseidon.jpg" },
        new { n = "Lizbon", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220124154848_work-0000s-0183-07-ocak-w.jpg" },
        new { n = "Tesla", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220124165857_work-0000s-0032-work-conc.jpg" },
        new { n = "Leon", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20230523192216_1.jpg" },
        new { n = "Prime", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220124162832_work-0000s-0057-work-conc.jpg" },
        new { n = "Work Classic", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220124170906_work-0000s-0046-work-conc.jpg" },
        new { n = "Loft", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220124154553_work-0000s-0044-work-conc.jpg" },
        new { n = "Motto", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220125023733_work-0000s-0030-work-conc.jpg" },
        new { n = "Sayan", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220124162056_work-0000s-0010-work-conc.jpg" },
        new { n = "Sayan-K", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220124165209_work-0000s-0008-work-conc.jpg" },
        new { n = "Boss", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220124170430_work-0000s-0086-12-ocak-w.jpg" },
        new { n = "Arman", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220124160633_work-0000s-0083-12-ocak-w.jpg" },
        new { n = "Motto-S", img = "https://www.workconcept.com.tr/public/images/upload_img/post_20220123214034_work-0000s-0079-12-ocak-w.jpg" }
    };
    foreach (var wp in wcProds)
    {
        // IgnoreQueryFilters ŞART: "var mı?" kontrolü global filtreye takılırsa (WORK
        // CONCEPT markası pasife alınmışsa) her açılışta 34 ürün YENİDEN eklenirdi.
        // Bugün work_concept_seeded nöbetçisi bunu perdeliyor ama kontrolün kendisi
        // ham veriye bakmak zorunda.
        if (!await db.Products.IgnoreQueryFilters().AnyAsync(p => p.NameTr == wp.n && p.BrandId == workBrand.Id))
        {
            var slug = wp.n.ToLower().Replace(" ", "-").Replace("ö", "o").Replace("ü", "u").Replace("ı", "i").Replace("ş", "s").Replace("ç", "c").Replace("ğ", "g");
            var np = new Product { NameTr = wp.n, NameEn = wp.n, Slug = slug, CategoryId = seatingCat.Id, BrandId = workBrand.Id, IsActive = true, ImageUrl = wp.img,
                                   DescTr = "", DescEn = "", DescDe = "", DescFr = "", DescEs = "", DescIt = "", DescPt = "", DescAr = "" };
            db.Products.Add(np);
        }
    }
    await db.SaveChangesAsync();

    // Sentinel — bir daha çalışmasın.
    if (seededFlag == null)
        db.SiteSettings.Add(new SiteSetting { Key = seedKey, Value = "1" });
    else
        seededFlag.Value = "1";
    await db.SaveChangesAsync();
    Console.WriteLine("✅ Work Concept seed çalıştı ve sentinel kaydedildi.");
    }
    }
    catch (Exception wcEx)
    {
        Console.WriteLine($"⚠️ Work Concept seed atlandı: {wcEx.Message}");
        // Change tracker'ı temizle — sonraki seed'ler etkilenmesin
        db.ChangeTracker.Clear();
    }

    // COMPREHENSIVE COLOR SWATCH SEEDING - Completed successfully

    // SITE SETTINGS SEED — sayfa başlığı zemini soft kırmızı (accent ile uyumlu)
    const string pageHeaderRed = "#c41e1e";
    if (!await db.SiteSettings.AnyAsync(s => s.Key == "PageHeaderBgColor"))
    {
        db.SiteSettings.Add(new SiteSetting { Key = "PageHeaderBgColor", Value = pageHeaderRed });
        await db.SaveChangesAsync();
    }
    else
    {
        var hdr = await db.SiteSettings.FirstAsync(s => s.Key == "PageHeaderBgColor");
        var v = (hdr.Value ?? "").Trim().ToLowerInvariant();
        var replace = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "#fef3c7", "#fef7cd", "#fef9c3", "#fdf2e9", "#fff7ed", "#fffbeb", "#fde68a", "#fef08a",
            "#f8fafc", "#f1f5f9", "#ffffff", "#fff", "#fafaf7", "#faf5ef", "#f4f1ea", "#fef2f2", "#fee2e2", "#fecaca"
        };
        if (replace.Contains(v) || string.IsNullOrEmpty(v))
        {
            hdr.Value = pageHeaderRed;
            await db.SaveChangesAsync();
        }
    }

    // LAYOUT VARYANT SEED — yeni tema sistemi key'leri, default değerle.
    foreach (var (key, def) in new[] {
        ("site_layout_variant",   "Default"),
        ("site_hero_variant",     "Default"),
        ("site_products_variant", "Default"),
        ("site_footer_variant",   "Default"),
    })
    {
        if (!await db.SiteSettings.AnyAsync(s => s.Key == key))
            db.SiteSettings.Add(new SiteSetting { Key = key, Value = def });
    }
    await db.SaveChangesAsync();

    // BUILT-IN THEMES SEED
    var builtInThemes = new[]
    {
        new SiteTheme { Name = "Klasik Kırmızı", Slug = "klasik-kirmizi", IconEmoji = "🌹",
            AccentColor = "#c41e1e", SecondaryColor = "#475569", TextColor = "#1e293b",
            HeadingColor = "#1e293b", HeaderBgColor = "#fef2f2",
            FontFamily = "'Inter', sans-serif", FontSize = 16,
            IsBuiltIn = true, IsActive = true },
        new SiteTheme { Name = "Okyanus Mavisi", Slug = "okyanus-mavisi", IconEmoji = "🌊",
            AccentColor = "#0ea5e9", SecondaryColor = "#475569", TextColor = "#0f172a",
            HeadingColor = "#0c4a6e", HeaderBgColor = "#e0f2fe",
            FontFamily = "'Inter', sans-serif", FontSize = 16,
            IsBuiltIn = true },
        new SiteTheme { Name = "Orman Yeşili", Slug = "orman-yesili", IconEmoji = "🌲",
            AccentColor = "#059669", SecondaryColor = "#374151", TextColor = "#111827",
            HeadingColor = "#064e3b", HeaderBgColor = "#d1fae5",
            FontFamily = "'DM Sans', sans-serif", FontSize = 16,
            IsBuiltIn = true },
        new SiteTheme { Name = "Günbatımı", Slug = "gunbatimi", IconEmoji = "☀️",
            AccentColor = "#f97316", SecondaryColor = "#57534e", TextColor = "#292524",
            HeadingColor = "#7c2d12", HeaderBgColor = "#fff7ed",
            FontFamily = "'Poppins', sans-serif", FontSize = 16,
            IsBuiltIn = true },
        new SiteTheme { Name = "Karanlık Altın", Slug = "karanlik-altin", IconEmoji = "🌙",
            AccentColor = "#eab308", SecondaryColor = "#94a3b8", TextColor = "#e2e8f0",
            HeadingColor = "#f8fafc", HeaderBgColor = "#0f172a",
            FontFamily = "'Plus Jakarta Sans', sans-serif", FontSize = 16,
            IsBuiltIn = true },
        new SiteTheme { Name = "Lavanta", Slug = "lavanta", IconEmoji = "🪻",
            AccentColor = "#8b5cf6", SecondaryColor = "#64748b", TextColor = "#1e293b",
            HeadingColor = "#4c1d95", HeaderBgColor = "#f3e8ff",
            FontFamily = "'Manrope', sans-serif", FontSize = 16,
            IsBuiltIn = true },
        new SiteTheme { Name = "Şeker Pembe", Slug = "seker-pembe", IconEmoji = "🌸",
            AccentColor = "#ec4899", SecondaryColor = "#6b7280", TextColor = "#1f2937",
            HeadingColor = "#831843", HeaderBgColor = "#fdf2f8",
            FontFamily = "'Nunito', sans-serif", FontSize = 16,
            IsBuiltIn = true }
    };

    foreach (var t in builtInThemes)
    {
        if (!await db.SiteThemes.AnyAsync(x => x.Slug == t.Slug))
        {
            db.SiteThemes.Add(t);
        }
    }
    await db.SaveChangesAsync();

    // SEASONAL THEMES SEED (bayramlar / özel günler)
    // Ramazan & Kurban tarihleri hicri takvime göre kaydığı için 0/0 (devre dışı) seed edilir;
    // admin her yıl Themes > Düzenle ekranından tarih aralığını günceller.
    var seasonalThemes = new[]
    {
        new SiteTheme { Name = "Yılbaşı", Slug = "yilbasi", IconEmoji = "🎄",
            AccentColor = "#dc2626", SecondaryColor = "#059669", TextColor = "#f8fafc",
            HeadingColor = "#fbbf24", HeaderBgColor = "#0c1024",
            FontFamily = "'Playfair Display', serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 12, StartDay = 20, EndMonth = 1, EndDay = 7 },
        new SiteTheme { Name = "Sevgililer Günü", Slug = "sevgililer-gunu", IconEmoji = "💝",
            AccentColor = "#e11d48", SecondaryColor = "#be123c", TextColor = "#1e293b",
            HeadingColor = "#881337", HeaderBgColor = "#fff1f2",
            FontFamily = "'Playfair Display', serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 2, StartDay = 14, EndMonth = 2, EndDay = 14 },
        new SiteTheme { Name = "23 Nisan Çocuk Bayramı", Slug = "23-nisan", IconEmoji = "🎈",
            AccentColor = "#f97316", SecondaryColor = "#ec4899", TextColor = "#1e293b",
            HeadingColor = "#4338ca", HeaderBgColor = "#fef9c3",
            FontFamily = "'Nunito', sans-serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 4, StartDay = 22, EndMonth = 4, EndDay = 24 },
        new SiteTheme { Name = "1 Mayıs İşçi Bayramı", Slug = "1-mayis", IconEmoji = "⚒️",
            AccentColor = "#dc2626", SecondaryColor = "#78350f", TextColor = "#1c1917",
            HeadingColor = "#7f1d1d", HeaderBgColor = "#fef2f2",
            FontFamily = "'DM Sans', sans-serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 5, StartDay = 1, EndMonth = 5, EndDay = 1 },
        new SiteTheme { Name = "Anneler Günü", Slug = "anneler-gunu", IconEmoji = "💐",
            AccentColor = "#ec4899", SecondaryColor = "#a855f7", TextColor = "#1e293b",
            HeadingColor = "#831843", HeaderBgColor = "#fdf2f8",
            FontFamily = "'Nunito', sans-serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 5, StartDay = 8, EndMonth = 5, EndDay = 14 },
        new SiteTheme { Name = "19 Mayıs Gençlik ve Spor Bayramı", Slug = "19-mayis", IconEmoji = "🏃",
            AccentColor = "#e30a17", SecondaryColor = "#1e3a8a", TextColor = "#0f172a",
            HeadingColor = "#991b1b", HeaderBgColor = "#dbeafe",
            FontFamily = "'DM Sans', sans-serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 5, StartDay = 18, EndMonth = 5, EndDay = 20 },
        new SiteTheme { Name = "15 Temmuz Demokrasi ve Millî Birlik", Slug = "15-temmuz", IconEmoji = "🕊️",
            AccentColor = "#991b1b", SecondaryColor = "#e2e8f0", TextColor = "#e2e8f0",
            HeadingColor = "#fca5a5", HeaderBgColor = "#0f172a",
            FontFamily = "'Playfair Display', serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 7, StartDay = 15, EndMonth = 7, EndDay = 15 },
        new SiteTheme { Name = "30 Ağustos Zafer Bayramı", Slug = "30-agustos", IconEmoji = "⚔️",
            AccentColor = "#991b1b", SecondaryColor = "#422006", TextColor = "#1c1917",
            HeadingColor = "#7f1d1d", HeaderBgColor = "#fef2f2",
            FontFamily = "'Playfair Display', serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 8, StartDay = 29, EndMonth = 8, EndDay = 31 },
        new SiteTheme { Name = "29 Ekim Cumhuriyet Bayramı", Slug = "29-ekim", IconEmoji = "🇹🇷",
            AccentColor = "#e30a17", SecondaryColor = "#1e293b", TextColor = "#1e293b",
            HeadingColor = "#c80d0d", HeaderBgColor = "#ffffff",
            FontFamily = "'Poppins', sans-serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 10, StartDay = 28, EndMonth = 10, EndDay = 30 },
        new SiteTheme { Name = "10 Kasım Atatürk'ü Anma", Slug = "10-kasim", IconEmoji = "🕯️",
            AccentColor = "#374151", SecondaryColor = "#64748b", TextColor = "#1e293b",
            HeadingColor = "#111827", HeaderBgColor = "#f1f5f9",
            FontFamily = "'Playfair Display', serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 11, StartDay = 10, EndMonth = 11, EndDay = 10,
            IsMusicEnabled = false /* Saygı duruşu — default sessiz */ },
        new SiteTheme { Name = "24 Kasım Öğretmenler Günü", Slug = "24-kasim", IconEmoji = "🍎",
            AccentColor = "#0891b2", SecondaryColor = "#a16207", TextColor = "#1e293b",
            HeadingColor = "#164e63", HeaderBgColor = "#ecfeff",
            FontFamily = "'Plus Jakarta Sans', sans-serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true, StartMonth = 11, StartDay = 24, EndMonth = 11, EndDay = 24 },
        new SiteTheme { Name = "Ramazan Bayramı", Slug = "ramazan-bayrami", IconEmoji = "🌙",
            AccentColor = "#d97706", SecondaryColor = "#0c4a6e", TextColor = "#1e293b",
            HeadingColor = "#78350f", HeaderBgColor = "#fef3c7",
            FontFamily = "'Plus Jakarta Sans', sans-serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true /* tarih admin'den girilecek */ },
        new SiteTheme { Name = "Kurban Bayramı", Slug = "kurban-bayrami", IconEmoji = "🐑",
            AccentColor = "#16a34a", SecondaryColor = "#78350f", TextColor = "#1c1917",
            HeadingColor = "#14532d", HeaderBgColor = "#fef7cd",
            FontFamily = "'Plus Jakarta Sans', sans-serif", FontSize = 16,
            IsBuiltIn = true, IsSeasonal = true /* tarih admin'den girilecek */ }
    };

    foreach (var t in seasonalThemes)
    {
        if (!await db.SiteThemes.AnyAsync(x => x.Slug == t.Slug))
        {
            db.SiteThemes.Add(t);
        }
    }
    await db.SaveChangesAsync();

    // Ensure at least one non-seasonal theme is marked active (manuel seçim fallback)
    if (!await db.SiteThemes.AnyAsync(t => t.IsActive && !t.IsSeasonal))
    {
        var first = await db.SiteThemes.Where(t => !t.IsSeasonal).OrderBy(t => t.Id).FirstOrDefaultAsync();
        if (first != null)
        {
            first.IsActive = true;
            await db.SaveChangesAsync();
        }
    }

    // FRUES PRESET SEED — 5 tema (renk + font + layout/hero/footer kombineli) — sentinel'li, bir kez çalışır.
    const string fruesSeedKey = "frues_themes_seeded";
    var fruesSeeded = await db.SiteSettings.FirstOrDefaultAsync(s => s.Key == fruesSeedKey);
    if (fruesSeeded?.Value != "1")
    {
        var fruesPresets = new[]
        {
            new SiteTheme { Name = "Frues Classic", Slug = "frues-classic", IconEmoji = "🍃",
                AccentColor = "#6B8E5A", SecondaryColor = "#555555", TextColor = "#1A1A1A",
                HeadingColor = "#0F172A", HeaderBgColor = "#FAFAF7",
                FontFamily = "'Poppins', sans-serif", FontSize = 16, IsBuiltIn = true,
                LayoutVariant = LayoutVariant.Frues1, HeroVariant = HeroVariant.Frues1Classic,
                ProductsVariant = ProductsVariant.FruesSageCircles, FooterVariant = FooterVariant.FruesClean4Col },
            new SiteTheme { Name = "Frues Discount", Slug = "frues-discount", IconEmoji = "🍊",
                AccentColor = "#FF6B35", SecondaryColor = "#555555", TextColor = "#1A1A1A",
                HeadingColor = "#0F172A", HeaderBgColor = "#FFFFFF",
                FontFamily = "'Inter', sans-serif", FontSize = 16, IsBuiltIn = true,
                LayoutVariant = LayoutVariant.Frues2, HeroVariant = HeroVariant.Frues2Discount,
                ProductsVariant = ProductsVariant.FruesSageCircles, FooterVariant = FooterVariant.FruesClean4Col },
            new SiteTheme { Name = "Frues Dual", Slug = "frues-dual", IconEmoji = "🍓",
                AccentColor = "#2B5F4A", SecondaryColor = "#555555", TextColor = "#1A1A1A",
                HeadingColor = "#0F172A", HeaderBgColor = "#FAFAF7",
                FontFamily = "'DM Sans', sans-serif", FontSize = 16, IsBuiltIn = true,
                LayoutVariant = LayoutVariant.Frues3, HeroVariant = HeroVariant.Frues3DualCard,
                ProductsVariant = ProductsVariant.FruesSageCircles, FooterVariant = FooterVariant.FruesClean4Col },
            new SiteTheme { Name = "Frues Drama", Slug = "frues-drama", IconEmoji = "🖤",
                AccentColor = "#1A1A1A", SecondaryColor = "#666666", TextColor = "#1A1A1A",
                HeadingColor = "#0F172A", HeaderBgColor = "#FFFFFF",
                FontFamily = "'Playfair Display', serif", FontSize = 16, IsBuiltIn = true,
                LayoutVariant = LayoutVariant.Frues4, HeroVariant = HeroVariant.Frues4FullBleed,
                ProductsVariant = ProductsVariant.FruesSageCircles, FooterVariant = FooterVariant.FruesClean4Col },
            new SiteTheme { Name = "Frues Showcase", Slug = "frues-showcase", IconEmoji = "🍑",
                AccentColor = "#F7B538", SecondaryColor = "#555555", TextColor = "#1A1A1A",
                HeadingColor = "#0F172A", HeaderBgColor = "#FAFAF7",
                FontFamily = "'Manrope', sans-serif", FontSize = 16, IsBuiltIn = true,
                LayoutVariant = LayoutVariant.Frues5, HeroVariant = HeroVariant.Frues5Grid,
                ProductsVariant = ProductsVariant.FruesSageCircles, FooterVariant = FooterVariant.FruesClean4Col },
        };
        foreach (var t in fruesPresets)
        {
            if (!await db.SiteThemes.AnyAsync(x => x.Slug == t.Slug))
                db.SiteThemes.Add(t);
        }
        await db.SaveChangesAsync();

        if (fruesSeeded == null) db.SiteSettings.Add(new SiteSetting { Key = fruesSeedKey, Value = "1" });
        else fruesSeeded.Value = "1";
        await db.SaveChangesAsync();
        Console.WriteLine("✅ Frues preset temaları seed edildi.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"⚠️ Veritabanı başlatma hatası: {ex.Message}");
}

app.Run();
