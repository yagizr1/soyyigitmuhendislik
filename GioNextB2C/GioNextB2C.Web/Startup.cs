using Microsoft.Extensions.Hosting;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using QuestPDF;
using QuestPDF.Infrastructure;
using Microsoft.AspNetCore.Builder;
using GioAnaWeb.Core.Ai;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.Bussiness.Concrete;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioAnaWeb.Core.Media;
using GioNextB2C.Web.Sevices;
using GioNextB2C.Web.Services;
using GioNextB2C.Web.Migration;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Migration._2022_03;
using System.Data;
using Microsoft.Extensions.Logging;
using GioNextB2C.Web.Middleware;
using Radzen;
using Polly;
using Polly.Extensions.Http;

namespace GioNextB2C.Web
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddScoped<IProductDal, EfProductDal>();
            services.AddScoped<IProductService, ProductManager>();
            services.AddScoped<ICategoryDal, EfCategoryDal>();
            services.AddScoped<ICategoryService, CategoryManager>();
            services.AddSingleton<IBasketService, BasketManager>();
            services.AddScoped<IBasketSessionService, BasketSessionService>();
            services.AddScoped<IPuanService, PuanService>();
            services.AddHttpClient();
            services.AddScoped<ITelegramNotifier, TelegramNotifier>();
            services.AddScoped<IOrderNotificationService, OrderNotificationService>();
            services.AddScoped<GioNextB2C.Web.Sevices.Analytics.IAnalyticsService, GioNextB2C.Web.Sevices.Analytics.AnalyticsService>();
            services.AddScoped<GioNextB2C.Web.Sevices.Analytics.IForecastService, GioNextB2C.Web.Sevices.Analytics.ForecastService>();
            services.AddScoped<GioNextB2C.Web.Sevices.Analytics.ITargetService, GioNextB2C.Web.Sevices.Analytics.TargetService>();
            services.AddScoped<GioNextB2C.Web.Sevices.Analytics.ICustomerSegmentJobService, GioNextB2C.Web.Sevices.Analytics.CustomerSegmentJobService>();
            services.AddScoped<GioNextB2C.Web.Sevices.Analytics.IAiInsightService, GioNextB2C.Web.Sevices.Analytics.AiInsightService>();
            services.AddScoped<GioNextB2C.Web.Sevices.Analytics.IAnalyticsPdfService, GioNextB2C.Web.Sevices.Analytics.AnalyticsPdfService>();
            services.AddScoped<GioNextB2C.Web.Sevices.Ai.IBulkTranslationService, GioNextB2C.Web.Sevices.Ai.BulkTranslationService>();
            services.AddSingleton<GioNextB2C.Web.Sevices.Localization.AppLocalizer>();
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<ITeknikTipDal, EfTeknikTipDal>();
            services.AddScoped<ITeknikTipService, TeknikTipManager>();
            services.AddScoped<IBrandingDal, EfBrandingDal>();
            services.AddScoped<IBrandingService, BrandingManager>();
            services.AddScoped<IModelDal, EfModelDal>();
            services.AddScoped<IModelServices, ModelManager>();
            services.AddScoped<IAlternatifDal, EfAlternatifDal>();
            services.AddScoped<IAlternatifService, AlternatifManager>();
            services.AddScoped<IUserDal, EfUserDal>();
            services.AddScoped<IUserService, UserManager>();
            services.AddScoped<IResimDal, EfResimDal>();
            services.AddScoped<IResimService, ResimManager>();
            services.AddScoped<IOrderDal, EfOrderDal>();
            services.AddScoped<IOrderService, OrderManager>();
            services.AddScoped<IOrdersHDal, EfOrdersHDal>();
            services.AddScoped<IOrdersHService, OrdersHManager>();
            services.AddScoped<IStokDal, EfStokDal>();
            services.AddScoped<IStokService, StokManager>();
            services.AddScoped<IDistrictDal, EfDistrictDal>();
            services.AddScoped<IDistrictService, DistrictManager>();
            services.AddScoped<ICityDal, EfCityDal>();
            services.AddScoped<ICityService, CityManager>();
            services.AddScoped<IBannerDal, EfBannerDal>();
            services.AddScoped<IBannerService, BannerManager>();
            services.AddScoped<ISettingsDal, EfSettingsDal>();
            services.AddScoped<ISettingsService, SettingsManager>();
            services.AddScoped<IKargoDal, EfKargoDal>();
            services.AddScoped<IKargoService, KargoManager>();
            services.AddScoped<IBankDal, EfBankDal>();
            services.AddScoped<IBankService, BankManager>();
            services.AddScoped<IBasketLineDal, EfBasketLineDal>();
            services.AddScoped<IBasketLineService, BasketLineManager>();
            services.AddScoped<IOrderMailAddressService, OrderMailAddressManager>();
            services.AddScoped<IOrderMailAddressDal, EfOrderMailAddressDal>();
            services.AddScoped<IMailLogService, MailLogManager>();
            services.AddScoped<IMailLogDal, EfMailLogDal>();     
            services.AddScoped<ISearchKeywordService, SearchKeywordManager>();
            services.AddScoped<ISearchKeywordDal, EfSearchKeywordDal>();
            services.AddScoped<ISearchKeywordMapService, SearchKeywordMapManager>();
            services.AddScoped<ISearchKeywordMapDal, EfSearchKeywordMapDal>();
            services.AddScoped<IProductImagesService, ProductImagesManager>();
            services.AddScoped<IProductImagesDal, EfProductImagesDal>();
            // Kurumsal sitenin galerisi (paylaşılan product_images) — ProductImagesManager
            // okuma anında bununla birleştiriyor, böylece tek düzeltme her çağırana yayılıyor.
            services.AddScoped<IWebProductImageDal, EfWebProductImageDal>();

            // 2026_05 — Yeni entity'ler için DI kayıtları (Faz 1)
            services.AddScoped<IThemeProfileDal, EfThemeProfileDal>();
            services.AddScoped<IThemeProfileService, ThemeProfileManager>();
            services.AddScoped<ISliderDal, EfSliderDal>();
            services.AddScoped<ISliderService, SliderManager>();
            services.AddScoped<IAnnouncementDal, EfAnnouncementDal>();
            services.AddScoped<IAnnouncementService, AnnouncementManager>();
            services.AddScoped<IHeroBlockDal, EfHeroBlockDal>();
            services.AddScoped<IHeroBlockService, HeroBlockManager>();
            services.AddScoped<IBlogPostDal, EfBlogPostDal>();
            services.AddScoped<IBlogPostService, BlogPostManager>();
            services.AddScoped<IBlogTagDal, EfBlogTagDal>();
            services.AddScoped<IBlogTagService, BlogTagManager>();
            services.AddScoped<IBlogPostTagDal, EfBlogPostTagDal>();
            services.AddScoped<IBlogPostTagService, BlogPostTagManager>();
            services.AddScoped<ILookbookDal, EfLookbookDal>();
            services.AddScoped<ILookbookService, LookbookManager>();
            services.AddScoped<ILookbookItemDal, EfLookbookItemDal>();
            services.AddScoped<ILookbookItemService, LookbookItemManager>();
            services.AddScoped<IProductGalleryImageDal, EfProductGalleryImageDal>();
            services.AddScoped<IProductGalleryImageService, ProductGalleryImageManager>();

            services.AddScoped<IWishlistDal, EfWishlistDal>();
            services.AddScoped<IWishlistService, WishlistManager>();
            services.AddScoped<ICouponDal, EfCouponDal>();
            services.AddScoped<ICouponService, CouponManager>();
            services.AddScoped<IProductReviewDal, EfProductReviewDal>();
            services.AddScoped<IProductReviewService, ProductReviewManager>();
            services.AddScoped<IStockMovementDal, EfStockMovementDal>();
            services.AddScoped<IStockMovementService, StockMovementManager>();

            services.AddScoped<IAiChatHistoryDal, EfAiChatHistoryDal>();
            services.AddScoped<IAiChatHistoryService, AiChatHistoryManager>();
            services.AddScoped<IAiContentSuggestionDal, EfAiContentSuggestionDal>();
            services.AddScoped<IAiContentSuggestionService, AiContentSuggestionManager>();
            services.AddScoped<IProductEmbeddingDal, EfProductEmbeddingDal>();
            services.AddScoped<IProductEmbeddingService, ProductEmbeddingManager>();
            services.AddScoped<IRecommendationLogDal, EfRecommendationLogDal>();
            services.AddScoped<IRecommendationLogService, RecommendationLogManager>();

            services.AddScoped<IRoleDal, EfRoleDal>();
            services.AddScoped<IRoleService, RoleManager>();
            services.AddScoped<IPermissionDal, EfPermissionDal>();
            services.AddScoped<IPermissionService, PermissionManager>();
            services.AddScoped<IRolePermissionDal, EfRolePermissionDal>();
            services.AddScoped<IRolePermissionService, RolePermissionManager>();
            services.AddScoped<IAuditLogDal, EfAuditLogDal>();
            services.AddScoped<IAuditLogService, AuditLogManager>();
            services.AddScoped<IAdminNotificationDal, EfAdminNotificationDal>();
            services.AddScoped<IAdminNotificationService, AdminNotificationManager>();

            // Faz 9 — Katalog genişletme
            services.AddScoped<IProductVariantDal, EfProductVariantDal>();
            services.AddScoped<IProductVariantService, ProductVariantManager>();
            services.AddScoped<ICollectionDal, EfCollectionDal>();
            services.AddScoped<ICollectionService, CollectionManager>();
            services.AddScoped<IProductCollectionDal, EfProductCollectionDal>();
            services.AddScoped<IProductCollectionService, ProductCollectionManager>();
            services.AddScoped<IColorSwatchGroupDal, EfColorSwatchGroupDal>();
            services.AddScoped<IColorSwatchGroupService, ColorSwatchGroupManager>();
            services.AddScoped<IColorSwatchDal, EfColorSwatchDal>();
            services.AddScoped<IColorSwatchService, ColorSwatchManager>();

            // Faz 13 — Sanal POS / Ödeme sağlayıcı
            services.AddScoped<IPaymentProviderDal, EfPaymentProviderDal>();
            services.AddScoped<IPaymentProviderService, PaymentProviderManager>();
            services.AddScoped<GioNextB2C.Web.Services.Pos.IPaytrService, GioNextB2C.Web.Services.Pos.PaytrService>();

            // Faz 4 — Güçlü admin servisleri
            services.AddScoped<GioNextB2C.Web.Services.INotificationDispatcher, GioNextB2C.Web.Services.NotificationDispatcher>();
            services.AddSingleton<GioNextB2C.Web.Services.AuditSaveInterceptor>();
            services.AddScoped<GioNextB2C.Web.Services.IExcelService, GioNextB2C.Web.Services.ExcelService>();
            services.AddScoped<GioNextB2C.Web.Services.IStockSyncService, GioNextB2C.Web.Services.StockSyncService>();
            services.AddScoped<GioNextB2C.Web.Services.ShippingCalculator>();
            services.AddHttpClient();
            services.AddScoped<GioNextB2C.Web.Services.Ai.IImageAiProvider, GioNextB2C.Web.Services.Ai.ReplicateImageProvider>();
            services.AddSingleton<GioNextB2C.Web.Services.ILocalizationService, GioNextB2C.Web.Services.LocalizationService>();

            // AI sağlayıcı katmanı artık GioAnaWeb.Core/Ai'de — Groq, OpenAI, Anthropic, Gemini,
            // OpenRouter, DeepSeek ve Ollama tek zincirde; sıra, yedekleme, 429 beklemesi ve
            // günlük kota orada. Panel ayarları (ai.json) aşağıdaki adaptörle okunuyor.
            services.AddSingleton<GioNextB2C.Web.Services.AISettingsService>();
            services.AddSingleton<GioAnaWeb.Core.Ai.IAiSettingsSource,
                                  GioNextB2C.Web.Services.Ai.AiSettingsSourceAdapter>();
            services.AddGioAi(Configuration);
            // Halka açık AI uçlarında kötüye kullanımı yavaşlatan hız sınırı.
            services.AddSingleton<GioNextB2C.Web.Services.RateLimiter>();
            services.AddScoped<GioNextB2C.Web.Services.Ai.IAiAssistantService, GioNextB2C.Web.Services.Ai.AiAssistantService>();
            services.AddScoped<GioNextB2C.Web.Services.Ai.IAiContentService, GioNextB2C.Web.Services.Ai.AiContentService>();
            services.AddScoped<GioNextB2C.Web.Services.Ai.ISemanticSearchService, GioNextB2C.Web.Services.Ai.SemanticSearchService>();

            services.Configure<Microsoft.AspNetCore.Builder.RequestLocalizationOptions>(options =>
            {
                var supported = new[] { "tr-TR", "en-US", "ar", "de-DE", "fr-FR", "ru-RU", "es-ES", "it-IT" };
                var cultures = System.Array.ConvertAll(supported, c => new System.Globalization.CultureInfo(c));
                options.DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("tr-TR");
                options.SupportedCultures = cultures;
                options.SupportedUICultures = cultures;
            });
            // Global default thread culture — TL simgesi (₺) için tr-TR; UseRequestLocalization öncesi bile geçerli.
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = new System.Globalization.CultureInfo("tr-TR");
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = new System.Globalization.CultureInfo("tr-TR");

            // NatraERP REST haberleşmesi: konfigürasyon appsettings.json "NatraERP" section'ından okunur.
            // NatraERP servisinin AuthMiddleware'i Basic <token> bekliyor; biz de Basic header gönderiyoruz.
            var natraSection = Configuration.GetSection("NatraERP");
            var natraBaseUrl = natraSection["BaseUrl"] ?? "https://localhost:5001";
            var natraToken = natraSection["AuthToken"] ?? string.Empty;
            var natraTimeout = int.TryParse(natraSection["TimeoutSeconds"], out var t) ? t : 10;

            services.AddHttpClient("natra", client =>
            {
                client.BaseAddress = new Uri(natraBaseUrl);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", natraToken);
                client.Timeout = TimeSpan.FromSeconds(natraTimeout);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
            {
                // dev ortamında self-signed sertifikalara tolerans
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            })
            .AddPolicyHandler(GetRetryPolicy())
            .AddPolicyHandler(GetCircuitBreakerPolicy());

            services.AddScoped<INatraERPClient, NatraERPClient>();

            services.AddSession(opts =>
            {
                opts.IdleTimeout = TimeSpan.FromDays(30);
                opts.Cookie.IsEssential = true;
                opts.Cookie.HttpOnly = true;
                opts.Cookie.Name = ".NB2C.Session";
                opts.Cookie.MaxAge = TimeSpan.FromDays(30);
            });
            services.AddDataProtection();
            services.AddDistributedMemoryCache();
            // Yanıt sıkıştırma. Ölçüm: canlıda bootstrap.css her istekte 228 KB
            // sıkıştırmasız iniyordu ve hiçbir yanıtta content-encoding yoktu;
            // yerel CSS+JS toplamı 752 KB. Brotli/gzip bunu tipik olarak 4-6 kata
            // kadar küçültür ve ilk boyamayı görünür biçimde hızlandırır.
            // EnableForHttps şart: site tamamen HTTPS üzerinden çalışıyor.
            services.AddResponseCompression(o =>
            {
                o.EnableForHttps = true;
                o.Providers.Add<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProvider>();
                o.Providers.Add<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProvider>();
                o.MimeTypes = Microsoft.AspNetCore.ResponseCompression.ResponseCompressionDefaults.MimeTypes
                    .Concat(new[] { "image/svg+xml", "application/json", "application/manifest+json" });
            });
            services.Configure<Microsoft.AspNetCore.ResponseCompression.BrotliCompressionProviderOptions>(
                o => o.Level = System.IO.Compression.CompressionLevel.Fastest);
            services.Configure<Microsoft.AspNetCore.ResponseCompression.GzipCompressionProviderOptions>(
                o => o.Level = System.IO.Compression.CompressionLevel.Fastest);

            services.AddMvc(options => options.EnableEndpointRouting = false)
                    .AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null)
                    .AddRazorRuntimeCompilation();

            services.AddServerSideBlazor();
            services.AddRadzenComponents();
            services.AddDbContext<NatraDbContext>();

            // Faz 8 — SignalR canlı destek
            services.AddSignalR();

            // Sağlık kontrolü: NatraERP'ye basit bir HEAD/GET pingi (NatraERP /health endpoint sunmuyor,
            // bu yüzden swagger.json üzerinden 200 dönüyorsa healthy sayıyoruz). Sadece GioNextB2C tarafı.
            services.AddHealthChecks();
        }

        private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(3, retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
        }

        private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
        {
            return HttpPolicyExtensions
                .HandleTransientHttpError()
                .CircuitBreakerAsync(5, TimeSpan.FromSeconds(30));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, Microsoft.AspNetCore.Hosting.IWebHostEnvironment env, ILogger<Startup> logger)
        {
            if (env.EnvironmentName == "Development")
            {
            app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // 404 gibi gövdesiz durum kodlarını da markalı hata sayfasına yönlendir.
            // Bu satır yoktu: olmayan bir ürün adresi bembeyaz, header'sız bir sayfa
            // döndürüyordu (canlıda ölçüldü: /urun/olmayan-urun/999999 → 500, 0 bayt).
            // ReExecute, URL'i değiştirmeden hata sayfasını render eder.
            app.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}");

            // Security headers for all responses - EN ERKEN ÇALIŞMALI
            // Response başlamadan önce header'ları set etmek için en başta çalıştır
            app.UseMiddleware<SecurityHeadersMiddleware>();

            // Enforce HTTPS redirection
            app.UseHttpsRedirection();

            // Basic IP rate limiting to mitigate simple abuse / attacks
            app.UseMiddleware<IpRateLimitingMiddleware>();

            // Faz 6 — Localization middleware (cookie-based)
            var locOpts = app.ApplicationServices.GetService(typeof(Microsoft.Extensions.Options.IOptions<Microsoft.AspNetCore.Builder.RequestLocalizationOptions>)) as Microsoft.Extensions.Options.IOptions<Microsoft.AspNetCore.Builder.RequestLocalizationOptions>;
            if (locOpts != null) app.UseRequestLocalization(locOpts.Value);

            app.UseSession();
            // Faz F — Beni Hatırla: kalıcı cookie'den session'ı rehydrate et
            app.UseMiddleware<GioNextB2C.Web.Middleware.RememberMeMiddleware>();
            // Sıkıştırma statik dosyalardan ÖNCE olmalı, yoksa CSS/JS sıkıştırılmadan geçer.
            app.UseResponseCompression();

            // Statik dosyalara önbellek başlığı. Ölçüm: canlıda hiçbir statik yanıtta
            // Cache-Control yoktu, yani her ziyarette 752 KB CSS/JS ve 3.4 MB görsel
            // yeniden iniyordu. Sürümlü dosyalar (?v=...) uzun ömürlü; /uploads bir
            // hafta, çünkü panelden aynı adla yeni dosya yüklenebiliyor.
            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx =>
                {
                    var path = ctx.Context.Request.Path.Value ?? "";
                    var uploads = path.StartsWith("/uploads", StringComparison.OrdinalIgnoreCase);
                    var seconds = uploads ? 604800 : 31536000;   // 7 gün : 1 yıl
                    ctx.Context.Response.Headers["Cache-Control"] =
                        "public,max-age=" + seconds + (uploads ? "" : ",immutable");
                }
            });

            // Kendi wwwroot'unda bulunamayan /uploads dosyalarını kurumsal sitenin
            // klasöründen sun. Veritabanı paylaşılıyor ama dosya sistemi paylaşılmıyor;
            // bu olmadan GioWeb'den yüklenen kategori/ürün görselleri kırık çıkar.
            // UseStaticFiles'tan SONRA — kendi dosyaları önceliğini korusun.
            app.UseSharedUploads(Configuration, logger);

            // Run database migrations (both development and production, but with error handling)
            try
            {
            RunMigrations();
            }
            catch (Exception ex)
            {
                // Log error but don't prevent application startup
                logger.LogError(ex, "Error while running migrations during startup. Application will continue.");
            }

            // Belirli kolonları garanti etmek için ek kontrol — MigrationHistory atlatma durumlarına karşı
            try
            {
                using var natraDb = new NatraDbContext();
                var cs = natraDb.Database.GetDbConnection().ConnectionString;

                // Paylaşılan katalog şeması: kanal kolonları + zorunlu kolonların
                // varsayılanları. _2026_09_01_MergeWebAndB2CCatalog bunu zaten çağırıyor
                // ama o migration tek seferlik (MigrationHistory) — sözleşme sonradan
                // genişlediğinde çalışmış veritabanına ulaşamaz. Idempotent olduğu için
                // her açılışta tekrar çalıştırmak güvenli.
                GioAnaWeb.Core.Catalog.SharedCatalogSchema.Ensure(natraDb.Database.GetDbConnection());

                EnsureColumn(cs, "Settings", "LogoSmall", "TEXT NULL", logger);
                EnsureColumn(cs, "Settings", "AboutText", "TEXT NULL", logger);
                EnsureColumn(cs, "Settings", "TooltipStyle", "VARCHAR(20) NULL", logger);
                EnsureColumn(cs, "Settings", "CardHoverEffect", "VARCHAR(20) NULL", logger);
                EnsureColumn(cs, "Settings", "HeroAlign", "VARCHAR(10) NULL", logger);
                EnsureColumn(cs, "Settings", "FeaturesVisible", "TINYINT(1) NULL", logger);
                EnsureColumn(cs, "Settings", "CategoryShowcaseCount", "INT NULL", logger);
                EnsureColumn(cs, "Settings", "CategoryMegaMenu", "VARCHAR(20) NULL", logger);
                EnsureColumn(cs, "Settings", "RibbonDiscountOn", "TINYINT(1) NULL", logger);
                EnsureColumn(cs, "Settings", "RibbonDiscountColor", "VARCHAR(20) NULL", logger);
                EnsureColumn(cs, "Settings", "RibbonSaleOn", "TINYINT(1) NULL", logger);
                EnsureColumn(cs, "Settings", "RibbonSaleColor", "VARCHAR(20) NULL", logger);
                EnsureColumn(cs, "Settings", "RibbonRequestOn", "TINYINT(1) NULL", logger);
                // TEXT, VARCHAR değil: Settings 141 kolona ulaştı ve MySQL'in 65535 baytlık
                // satır sınırına dayandı ("Row size too large"). TEXT satırda yalnız işaretçi
                // tutar, sınıra neredeyse hiç yüklenmez — AboutText de aynı sebeple TEXT.
                EnsureColumn(cs, "Settings", "RibbonRequestText", "TEXT NULL", logger);
                EnsureColumn(cs, "Settings", "RibbonRequestColor", "VARCHAR(20) NULL", logger);
                EnsureColumn(cs, "Settings", "ProductOptionsSection", "TINYINT(1) NULL", logger);
                // TEXT, VARCHAR değil: VARCHAR(20) denendi ve MySQL "Row size too large"
                // ile reddetti — Settings tablosu 65535 baytlık satır sınırına dayanmış
                // durumda. TEXT satırda yalnız işaretçi tutar (bkz. RibbonRequestText).
                EnsureColumn(cs, "Settings", "ProductThumbsPosition", "TEXT NULL", logger);
                // Ürün kartı bilgi katmanı — dördü de TINYINT(1), satır sınırına yüklenmesin.
                EnsureColumn(cs, "Settings", "CardPriceRequestLabel", "TINYINT(1) NULL", logger);
                EnsureColumn(cs, "Settings", "CardDiscountPercent", "TINYINT(1) NULL", logger);
                EnsureColumn(cs, "Settings", "CardStockBadge", "TINYINT(1) NULL", logger);
                EnsureColumn(cs, "Order", "ProductVariantId", "INT NULL", logger);
                EnsureColumn(cs, "Order", "VariantSummary", "VARCHAR(255) NULL", logger);
                foreach (var l in new[] { "En", "Ar", "De", "Fr", "Ru", "Es", "It" })
                {
                    EnsureColumn(cs, "Categories", $"Pr_name{l}", "TEXT NULL", logger);
                    EnsureColumn(cs, "Page", $"PageName{l}", "VARCHAR(255) NULL", logger);
                    EnsureColumn(cs, "Page", $"PageContent{l}", "MEDIUMTEXT NULL", logger);
                }

                // Frontend nav menü tablosu + default seed
                EnsureNavMenuTable(cs, logger);

                // Page.PageID AUTO_INCREMENT garanti et + ID=0 olan eski "Yeni Sayfa" kayıtlarını düzelt
                EnsurePageAutoIncrement(cs, logger);
            }
            catch (Exception ex) { logger.LogError(ex, "EnsureColumn check failed"); }

            try
            {
                SeedFruesThemes();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Frues ThemeProfile seed başarısız oldu — uygulama devam edecek.");
            }

            // Resolve default theme/action in a resilient way
            // Use an existing action name as a safe default (e.g. 'marketv1')
            string sablon = "marketv1"; // safe default
            try
            {
                using (NatraDbContext themedb = new NatraDbContext())
                {
            GioNextB2C.Web.Models.SettingsViewModel themesettings = new GioNextB2C.Web.Models.SettingsViewModel();
            themesettings.SettingsList = themedb.Settings.ToList();
            foreach (var itheme in themesettings.SettingsList)
                    {
                        if (!string.IsNullOrWhiteSpace(itheme.Theme))
            {
                sablon = itheme.Theme;
            }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log and continue with default action so the app can start even if DB is not reachable
                logger.LogError(ex, "Error while reading theme settings during startup. Using default theme.");
            }

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                        name: "default",
                        template: "{controller=Home}/{action=" + sablon + "}");

                routes.MapRoute(
                         name: "manager",
                         template: "{controller=Manager}/{action=Index}");

                routes.MapRoute(
                    name: "productlist",
                    template: "{controller=Products}/{action=ProductList}");

                routes.MapRoute(
                    name: "urun",
                    template: "{controller=Home}/{action=ProductDetail}/{id?}");
                routes.MapRoute(
                  name: "Home/urun/title/id",
                  template: "{controller=Home}/{action=ProductDetail}/title/{id?}");

                routes.MapRoute(
                    name: "kategori",
                    template: "{controller=Home}/{action=Category}/{id?}");

                routes.MapRoute(
                   name: "home/kategori",
                   template: "{controller=Home}/{action=Category}/{id?}");

                routes.MapRoute(
                    name: "test",
                    template: "{controller=Home}/{action=ApiAsync}/{id?}");

                routes.MapRoute(
                    name: "basketadd",
                    template: "{controller=Basket}/{action=BasketAdd}");

                routes.MapRoute(
                    name: "modeller",
                    template: "{controller=Home}/{action=Modeller}");

                routes.MapRoute(
                    name: "kasalar",
                    template: "{controller=Home}/{action=Kasalar}");
                routes.MapRoute(
                    name: "yil",
                    template: "{controller=Home}/{action=Yil}");

                routes.MapRoute(
                    name: "motor",
                    template: "{controller=Home}/{action=Motor}");

                routes.MapRoute(
                    name: "vites",
                    template: "{controller=Home}/{action=Vites}");

                routes.MapRoute(
                    name: "yakit",
                    template: "{controller=Home}/{action=Yakit}");

                routes.MapRoute(
                    name: "beygir",
                    template: "{controller=Home}/{action=Beygir}");

                routes.MapRoute(
                    name: "ara",
                    template: "{controller=Home}/{action=Search}");

                // Dinamik sayfa slug — /sertifika, /hakkimizda gibi admin'den eklenen sayfalar
                // EN SONDA, regex constraint ile: _blazor, _content, api, admin, manager, vs. hariç
                routes.MapRoute(
                    name: "page-slug",
                    template: "{slug}",
                    defaults: new { controller = "Page", action = "View" },
                    constraints: new { slug = @"^(?!_|api$|admin$|manager$|health$|hubs$|cart$|login$|logout$|favorilerim$|puanlarim$|urunler$|kategoriler$|search$|iletisim$|Blog$).+$" });
            });

            app.UseRouting();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapHealthChecks("/health");
                // Faz 8 — Canlı destek hub
                endpoints.MapHub<GioNextB2C.Web.Hubs.SupportHub>("/hubs/support");
            });
        }

        private static void EnsureNavMenuTable(string connectionString, Microsoft.Extensions.Logging.ILogger logger)
        {
            try
            {
                using var conn = new MySqlConnector.MySqlConnection(connectionString);
                conn.Open();

                // Tabloyu yoksa oluştur
                using (var create = conn.CreateCommand())
                {
                    create.CommandText = @"
CREATE TABLE IF NOT EXISTS `NavMenuItem` (
    `NavMenuItemId` INT NOT NULL AUTO_INCREMENT,
    `ParentId` INT NULL,
    `Label` VARCHAR(100) NOT NULL,
    `Url` VARCHAR(255) NOT NULL,
    `SortOrder` INT NOT NULL DEFAULT 0,
    `IsVisible` TINYINT(1) NOT NULL DEFAULT 1,
    `IsSystem` TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (`NavMenuItemId`),
    INDEX `IX_NavMenuItem_ParentId` (`ParentId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;";
                    create.ExecuteNonQuery();
                }
                // Sonradan eklenen kolon için EnsureColumn (eski şeması olan kurulumlar için)
                using (var add = conn.CreateCommand())
                {
                    add.CommandText = "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='NavMenuItem' AND COLUMN_NAME='ParentId';";
                    var has = System.Convert.ToInt32(add.ExecuteScalar()) > 0;
                    if (!has)
                    {
                        using var alter = conn.CreateCommand();
                        alter.CommandText = "ALTER TABLE `NavMenuItem` ADD COLUMN `ParentId` INT NULL, ADD INDEX `IX_NavMenuItem_ParentId` (`ParentId`);";
                        alter.ExecuteNonQuery();
                        logger.LogInformation("NavMenuItem.ParentId column added");
                    }
                }

                // Boşsa default seed
                int count;
                using (var c = conn.CreateCommand())
                {
                    c.CommandText = "SELECT COUNT(*) FROM `NavMenuItem`;";
                    count = System.Convert.ToInt32(c.ExecuteScalar());
                }
                if (count == 0)
                {
                    // Üst menü — TitleCase (Shopify Frues home-3 stiline uygun)
                    var top = new (string label, string url, int order, bool visible, bool system)[]
                    {
                        ("Ana Sayfa",   "/",            1, true,  true),
                        ("Kurumsal",    "#",            2, true,  true),
                        ("Ürünler",     "/urunler",     3, true,  true),
                        ("Kategoriler", "/kategoriler", 4, false, true),
                        ("Blog",        "/Blog",        5, true,  true),
                        ("İletişim",    "/iletisim",    6, true,  true)
                    };
                    int kurumsalId = 0;
                    foreach (var s in top)
                    {
                        using var ins = conn.CreateCommand();
                        ins.CommandText = "INSERT INTO `NavMenuItem` (`Label`,`Url`,`SortOrder`,`IsVisible`,`IsSystem`) VALUES (@l,@u,@o,@v,@s); SELECT LAST_INSERT_ID();";
                        ins.Parameters.AddWithValue("@l", s.label);
                        ins.Parameters.AddWithValue("@u", s.url);
                        ins.Parameters.AddWithValue("@o", s.order);
                        ins.Parameters.AddWithValue("@v", s.visible ? 1 : 0);
                        ins.Parameters.AddWithValue("@s", s.system ? 1 : 0);
                        var newId = System.Convert.ToInt32(ins.ExecuteScalar());
                        if (s.label == "KURUMSAL") kurumsalId = newId;
                    }

                    // KURUMSAL altı dropdown
                    if (kurumsalId > 0)
                    {
                        var sub = new (string label, string url, int order, bool visible)[]
                        {
                            ("Hakkımızda",        "/hakkimizda",        1, true),
                            ("Tesislerimiz",      "/tesislerimiz",      2, true),
                            ("Kalite Politikası", "/kalite-politikasi", 3, true),
                            ("İhracat",           "/ihracat",           4, true)
                        };
                        foreach (var s in sub)
                        {
                            using var ins = conn.CreateCommand();
                            ins.CommandText = "INSERT INTO `NavMenuItem` (`ParentId`,`Label`,`Url`,`SortOrder`,`IsVisible`,`IsSystem`) VALUES (@p,@l,@u,@o,@v,0);";
                            ins.Parameters.AddWithValue("@p", kurumsalId);
                            ins.Parameters.AddWithValue("@l", s.label);
                            ins.Parameters.AddWithValue("@u", s.url);
                            ins.Parameters.AddWithValue("@o", s.order);
                            ins.Parameters.AddWithValue("@v", s.visible ? 1 : 0);
                            ins.ExecuteNonQuery();
                        }
                    }
                    logger.LogInformation("NavMenuItem seed completed (top {Top}, KURUMSAL submenu 4).", top.Length);
                }

                // Eski ALL-CAPS sistem etiketlerini TitleCase'e çevir (tek seferlik fix)
                try
                {
                    var labelFix = new (string oldLabel, string newLabel)[]
                    {
                        ("ANA SAYFA",   "Ana Sayfa"),
                        ("KURUMSAL",    "Kurumsal"),
                        ("ÜRÜNLER",     "Ürünler"),
                        ("KATEGORİLER", "Kategoriler"),
                        ("BLOG",        "Blog"),
                        ("İLETİŞİM",    "İletişim")
                    };
                    foreach (var f in labelFix)
                    {
                        using var upd = conn.CreateCommand();
                        upd.CommandText = "UPDATE `NavMenuItem` SET `Label`=@new WHERE `Label`=@old AND `IsSystem`=1;";
                        upd.Parameters.AddWithValue("@new", f.newLabel);
                        upd.Parameters.AddWithValue("@old", f.oldLabel);
                        upd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex) { logger.LogWarning(ex, "NavMenu label TitleCase fix failed (non-fatal)"); }
            }
            catch (Exception ex) { logger.LogError(ex, "EnsureNavMenuTable failed"); }
        }

        private static void EnsurePageAutoIncrement(string connectionString, Microsoft.Extensions.Logging.ILogger logger)
        {
            try
            {
                using var conn = new MySqlConnector.MySqlConnection(connectionString);
                conn.Open();

                // 1) ID=0 olan tüm sayfaları sil (yeni eklenip kaydetlemeyenler de dahil)
                using (var cmdClean = conn.CreateCommand())
                {
                    cmdClean.CommandText = "DELETE FROM `Page` WHERE `PageID`=0 OR `PageID` IS NULL;";
                    var n = cmdClean.ExecuteNonQuery();
                    logger.LogInformation("EnsurePageAutoIncrement: {N} adet ID=0/NULL sayfa silindi.", n);
                }

                // 2) PageID kolonu AUTO_INCREMENT mi?
                bool isAutoInc = false;
                using (var cmdCheck = conn.CreateCommand())
                {
                    cmdCheck.CommandText = "SELECT EXTRA FROM information_schema.columns WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='Page' AND COLUMN_NAME='PageID';";
                    using var r = cmdCheck.ExecuteReader();
                    if (r.Read())
                    {
                        var extra = r.IsDBNull(0) ? "" : r.GetString(0);
                        isAutoInc = extra.ToLowerInvariant().Contains("auto_increment");
                        logger.LogInformation("EnsurePageAutoIncrement: PageID EXTRA = '{Extra}', isAutoInc={IsAuto}", extra, isAutoInc);
                    }
                }
                if (!isAutoInc)
                {
                    // 3) Önce PRIMARY KEY var mı garantile
                    try
                    {
                        using var cmdPk = conn.CreateCommand();
                        cmdPk.CommandText = "ALTER TABLE `Page` ADD PRIMARY KEY (`PageID`);";
                        cmdPk.ExecuteNonQuery();
                        logger.LogInformation("EnsurePageAutoIncrement: PRIMARY KEY eklendi.");
                    }
                    catch (Exception pkEx) { logger.LogInformation("PK zaten olabilir: {Msg}", pkEx.Message); }

                    // 4) AUTO_INCREMENT yap
                    using var cmdAlter = conn.CreateCommand();
                    cmdAlter.CommandText = "ALTER TABLE `Page` MODIFY `PageID` INT NOT NULL AUTO_INCREMENT;";
                    cmdAlter.ExecuteNonQuery();
                    logger.LogInformation("EnsurePageAutoIncrement: PageID AUTO_INCREMENT yapıldı.");
                }
            }
            catch (Exception ex) { logger.LogWarning(ex, "EnsurePageAutoIncrement failed: {Msg}", ex.Message); }
        }

        private static void EnsureColumn(string connectionString, string table, string column, string typeDef, Microsoft.Extensions.Logging.ILogger logger)
        {
            try
            {
                using var conn = new MySqlConnector.MySqlConnection(connectionString);
                conn.Open();
                using var check = conn.CreateCommand();
                check.CommandText = $"SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@t AND COLUMN_NAME=@c;";
                check.Parameters.AddWithValue("@t", table);
                check.Parameters.AddWithValue("@c", column);
                var exists = System.Convert.ToInt32(check.ExecuteScalar()) > 0;
                if (exists) return;
                using var add = conn.CreateCommand();
                add.CommandText = $"ALTER TABLE `{table}` ADD COLUMN `{column}` {typeDef};";
                add.ExecuteNonQuery();
                logger.LogInformation("EnsureColumn: added {Table}.{Column}", table, column);
            }
            catch (Exception ex) { logger.LogError(ex, "EnsureColumn failed for {Table}.{Column}", table, column); }
        }

        private void SeedFruesThemes()
        {
            using var db = new NatraDbContext();
            var existing = db.ThemeProfile.Where(t => t.Code.StartsWith("frues")).Select(t => t.Code).ToList();
            var seeds = new[]
            {
                new GioNextB2C.Db.Entities.Concrete.ThemeProfile { Code = "frues1-classic",  DisplayName = "Frues Classic",  PrimaryColor = "#6B8E5A", SecondaryColor = "#FAFAF7", AccentColor = "#6B8E5A", TextColor = "#1A1A1A", BackgroundColor = "#FFFFFF", FontFamily = "Poppins",          ButtonStyle = "dark",  HeaderStyle = "transparent-blur", FooterStyle = "clean-4col", IsDark = false, IsActive = true, SortOrder = 100, CreatedAt = DateTime.UtcNow, ThumbnailPath = "/Content/assets-frontend/img/themes/frues1-classic.png" },
                new GioNextB2C.Db.Entities.Concrete.ThemeProfile { Code = "frues2-discount", DisplayName = "Frues Discount", PrimaryColor = "#FF6B35", SecondaryColor = "#FFFFFF", AccentColor = "#FF6B35", TextColor = "#1A1A1A", BackgroundColor = "#FFFFFF", FontFamily = "Inter",            ButtonStyle = "round", HeaderStyle = "transparent-blur", FooterStyle = "clean-4col", IsDark = false, IsActive = true, SortOrder = 101, CreatedAt = DateTime.UtcNow, ThumbnailPath = "/Content/assets-frontend/img/themes/frues2-discount.png" },
                new GioNextB2C.Db.Entities.Concrete.ThemeProfile { Code = "frues3-dual",     DisplayName = "Frues Dual",     PrimaryColor = "#1F8B8B", SecondaryColor = "#EFF7F7", AccentColor = "#1F8B8B", TextColor = "#1A1A1A", BackgroundColor = "#FFFFFF", FontFamily = "DM Sans",          ButtonStyle = "card",  HeaderStyle = "transparent-blur", FooterStyle = "clean-4col", IsDark = false, IsActive = true, SortOrder = 102, CreatedAt = DateTime.UtcNow, ThumbnailPath = "/Content/assets-frontend/img/themes/frues3-dual.png" },
                new GioNextB2C.Db.Entities.Concrete.ThemeProfile { Code = "frues4-drama",    DisplayName = "Frues Drama",    PrimaryColor = "#D4AF37", SecondaryColor = "#0F0F0F", AccentColor = "#D4AF37", TextColor = "#F5F5F0", BackgroundColor = "#1A1A1A", FontFamily = "Playfair Display", ButtonStyle = "dark",  HeaderStyle = "dark",             FooterStyle = "dark",       IsDark = true,  IsActive = true, SortOrder = 103, CreatedAt = DateTime.UtcNow, ThumbnailPath = "/Content/assets-frontend/img/themes/frues4-drama.png" },
                new GioNextB2C.Db.Entities.Concrete.ThemeProfile { Code = "frues5-showcase", DisplayName = "Frues Showcase", PrimaryColor = "#C9A646", SecondaryColor = "#FAF8F2", AccentColor = "#C9A646", TextColor = "#1A1A1A", BackgroundColor = "#FFFFFF", FontFamily = "Manrope",          ButtonStyle = "gold",  HeaderStyle = "transparent-blur", FooterStyle = "clean-4col", IsDark = false, IsActive = true, SortOrder = 104, CreatedAt = DateTime.UtcNow, ThumbnailPath = "/Content/assets-frontend/img/themes/frues5-showcase.png" },
            };
            var toAdd = seeds.Where(s => !existing.Contains(s.Code, StringComparer.OrdinalIgnoreCase)).ToList();
            if (toAdd.Count > 0)
            {
                db.ThemeProfile.AddRange(toAdd);
                db.SaveChanges();
            }
        }

        private void RunMigrations()
        {
            using (NatraDbContext natraDbContext = new NatraDbContext())
            {
                try
                {
                    var exists = CheckMigrationHistoryTable(natraDbContext);
                    //henüz migration tablosu yoktur
                    if (exists == false)
                    {
                        var migrationHistoryTable = new _2022_03_06_CreateMigrationHistoryTable();
                        natraDbContext.Database.ExecuteSqlRaw(migrationHistoryTable.GetMySqlQuery(natraDbContext));

                        natraDbContext.MigrationHistory.Add(new MigrationHistory { IsExecuted = true, MigrationName = migrationHistoryTable.GetName() });
                        natraDbContext.SaveChanges();
                    }

                    var migrationList = MigrationList.GetMigrations();
                    foreach (var migration in migrationList)
                    {
                        try
                        {
                            if (natraDbContext.MigrationHistory.FirstOrDefault(x => x.MigrationName == migration.GetName()) == null)
                            {
                                var migrationQuery = migration.GetMySqlQuery(natraDbContext);
                                if (!string.IsNullOrWhiteSpace(migrationQuery))
                                {
                                    natraDbContext.Database.ExecuteSqlRaw(migrationQuery);
                                }
                                natraDbContext.MigrationHistory.Add(new MigrationHistory { IsExecuted = true, MigrationName = migration.GetName() });
                                migration.DoAction(natraDbContext);
                            }
                        }
                        catch (Exception ex)
                        {
                            natraDbContext.MigrationHistory.Add(new MigrationHistory { IsExecuted = false, MigrationName = migration.GetName(), ErrorMessage = ex.Message });
                        }
                        finally
                        {
                            natraDbContext.SaveChanges();
                        }
                    }
                }
                catch (Exception ex)
                {
                }
            }
        }

        private static bool CheckMigrationHistoryTable(NatraDbContext natraDbContext)
        {
            bool exists = false;

            var conn = natraDbContext.Database.GetDbConnection();
            if (conn.State.Equals(ConnectionState.Closed)) conn.Open();
            using (var command = conn.CreateCommand())
            {
                command.CommandText = @"
                         SELECT 1 FROM information_schema.tables
                         WHERE table_schema = DATABASE()
                           AND table_name = 'MigrationHistory'
                         LIMIT 1";
                exists = command.ExecuteScalar() != null;
            }

            if (conn != null && (conn.State.Equals(ConnectionState.Open))) conn.CloseAsync();

            return exists;
        }
    }
}
