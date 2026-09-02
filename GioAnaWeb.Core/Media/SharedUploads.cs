using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace GioAnaWeb.Core.Media;

/// <summary>
/// İki uygulama veritabanını paylaşıyor ama dosya sistemlerini paylaşmıyordu.
/// Kategori görselinin yolu DB'de duruyor (<c>/uploads/categories/xxx.jpg</c>) ama
/// dosyanın kendisi yalnızca onu yükleyen uygulamanın <c>wwwroot</c>'unda oluyordu —
/// diğer tarafta görsel kırık çıkıyordu.
///
/// Çözüm kopyalamak değil: her uygulama kendi <c>wwwroot/uploads</c>'ını sunmaya
/// devam eder, bulamadığında diğer uygulamanın klasörüne düşer. Kopya yok,
/// senkron yok, hangi panelden yüklenirse yüklensin iki taraf da görür.
///
/// Bağın açık olup olmadığı <see cref="GioWebIntegration"/> ile belirlenir.
/// </summary>
public static class SharedUploads
{
    /// <summary>appsettings anahtarı (eski biçim). Yenisi: <c>GioWeb:UploadsPath</c>.</summary>
    public const string ConfigKey = GioWebIntegration.LegacyUploadsKey;

    /// <summary>
    /// <c>/uploads</c> altında yedek bir statik dosya kaynağı bağlar.
    ///
    /// ÖNEMLİ: <c>UseStaticFiles()</c>'tan SONRA çağrılmalı. ASP.NET statik dosya
    /// middleware'leri sırayla denenir; ilk bulan sunar. Böylece uygulamanın kendi
    /// dosyaları önceliğini korur, yalnızca bulunamayanlar için diğer klasöre bakılır.
    ///
    /// Bağ kapalıysa, yol tanımlı değilse ya da klasör yoksa hiçbir şey bağlanmaz —
    /// yapılandırma eksikse uygulama yine de açılır. Klasörün bulunamaması sık yapılan
    /// bir dağıtım hatası olduğu için çözülmüş mutlak yol da loglanır.
    /// </summary>
    public static IApplicationBuilder UseSharedUploads(
        this IApplicationBuilder app,
        IConfiguration configuration,
        ILogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(app);
        ArgumentNullException.ThrowIfNull(configuration);

        if (!GioWebIntegration.IsEnabled(configuration))
        {
            logger?.LogInformation(
                "GioWeb entegrasyonu kapalı (GioWeb:Enabled=false) — paylaşılan uploads klasörü bağlanmadı.");
            return app;
        }

        var contentRoot = app.ApplicationServices.GetService<IWebHostEnvironment>()?.ContentRootPath;
        var candidates = GioWebIntegration.UploadPaths(configuration, contentRoot);

        if (candidates.Count == 0)
            logger?.LogInformation(
                "GioWeb:UploadsPath (ya da {Legacy}) tanımlı değil — paylaşılan uploads klasörü bağlanmadı.",
                GioWebIntegration.LegacyUploadsKey);

        // DİKKAT: burada erken dönülmez. Sunucuda çoğu zaman hiç klasör yolu tanımlı olmuyor
        // (iki site ayrı vhost'ta, ortak dosya sistemi yok) ve asıl çözüm aşağıdaki uzak
        // yedek oluyor. Erken dönmek onu sessizce devre dışı bırakırdı.
        var mounted = 0;
        var missing = new List<string>();

        foreach (var full in candidates)
        {
            if (!Directory.Exists(full))
            {
                // Aday yollardan biri tutarsa diğerlerinin yokluğu normal — uyarıya gerek yok.
                missing.Add(full);
                continue;
            }

            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(full),
                RequestPath = "/uploads",
                // Diğer uygulamanın yüklediği dosya tiplerini de tanı; bilinmeyen uzantı
                // sunulmazsa görsel yine kırık çıkar.
                ContentTypeProvider = new FileExtensionContentTypeProvider(),
                ServeUnknownFileTypes = false
            });

            mounted++;
            logger?.LogInformation("Paylaşılan uploads klasörü bağlandı: {Path}", full);
        }

        // Uzak yedek varsa "404 verecek" uyarısı yanıltıcı olur; ops boşuna sorun arar.
        var remoteConfigured = GioWebIntegration.RemoteBaseUrl(configuration) != null;

        if (mounted == 0 && candidates.Count > 0 && !remoteConfigured)
            logger?.LogWarning(
                "GioWeb uploads için {Count} aday yol denendi, hiçbiri bulunamadı: {Paths}. " +
                "Kurumsal siteden yüklenen görseller bu uygulamada 404 verecek — " +
                "GioWeb:UploadsPath ayarını sunucudaki gerçek klasöre yöneltin.",
                candidates.Count, string.Join(" | ", missing));
        else if (mounted == 0 && candidates.Count > 0)
            logger?.LogInformation(
                "GioWeb uploads klasörlerinden hiçbiri bulunamadı ({Paths}) — bulunamayan dosyalar " +
                "uzak yedeğe yönlendirilecek.", string.Join(" | ", missing));
        else if (missing.Count > 0)
            logger?.LogDebug("Bulunamayan aday uploads yolları: {Paths}", string.Join(" | ", missing));

        return app.UseRemoteUploadFallback(configuration, logger);
    }

    /// <summary>
    /// Son çare: dosya ne uygulamanın kendi <c>wwwroot</c>'unda ne de bağlanmış paylaşılan
    /// klasörlerde bulunduysa, isteği kurumsal sitenin aynı adresine <b>302</b> ile yönlendirir.
    ///
    /// Neden gerekiyor: iki site ayrı sunucularda/vhost'larda durabiliyor ve dosya sistemini
    /// paylaşmıyor. Canlıda ölçüldü — aynı <c>/uploads/products/…</c> yolu kurumsal sitede 200,
    /// mağazada 404 veriyordu. Klasör bağlama (<c>GioWeb:UploadsPath</c>) böyle bir kurulumda
    /// çözüm olamıyor.
    ///
    /// Kopyalama yok, proxy yok: tarayıcı görseli doğrudan kurumsal siteden alır.
    /// <c>GioWeb:RemoteBaseUrl</c> tanımlı değilse hiçbir şey eklenmez — varsayılan KAPALI,
    /// yerelde çalışırken dışarı istek gitmez.
    ///
    /// ÖNEMLİ: statik dosya bağlamalarından SONRA çağrılmalı; yereldeki dosya her zaman öncelikli.
    /// </summary>
    public static IApplicationBuilder UseRemoteUploadFallback(
        this IApplicationBuilder app,
        IConfiguration configuration,
        ILogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(app);
        ArgumentNullException.ThrowIfNull(configuration);

        var configured = configuration[$"{GioWebIntegration.SectionKey}:RemoteBaseUrl"];
        var remoteBase = GioWebIntegration.RemoteBaseUrl(configuration);

        if (remoteBase == null)
        {
            // Yazılmış ama geçersizse sessiz kalmak yanlış olur.
            if (!string.IsNullOrWhiteSpace(configured) && GioWebIntegration.IsEnabled(configuration))
                logger?.LogWarning(
                    "GioWeb:RemoteBaseUrl geçersiz ({Value}) — mutlak http/https adresi olmalı. " +
                    "Uzak görsel yedeği devre dışı.", configured);
            return app;
        }

        // Yalnız ana bilgisayar değil, PORT da karşılaştırılmalı: iki site aynı makinede
        // farklı portlarda çalışabiliyor (yerelde 5001 ve 5243) ve sadece host'a bakmak
        // yönlendirmeyi haksız yere "kendi kendine" sanıp tamamen engelliyordu.
        var remoteAuthority = new Uri(remoteBase).Authority;

        logger?.LogInformation(
            "Uzak görsel yedeği etkin: yerelde bulunamayan /uploads dosyaları {Base} adresine yönlendirilecek.",
            remoteBase);

        app.Use(async (context, next) =>
        {
            if (!IsRedirectableUploadRequest(context, remoteAuthority))
            {
                await next();
                return;
            }

            // Hedef YALNIZCA doğrulanmış yoldan kurulur; yetki (host+port) başlangıçta
            // ayrıştırılmış sabit adresten gelir, dolayısıyla açık yönlendirme yapısal olarak
            // imkânsız. Segmentler ayrıca yüzde-kodlanır: "?", "#", "/", "@" gibi karakterler
            // hedefe sorgu/parça/ikinci yetki olarak sızamasın. GUID adlarda kodlama etkisiz.
            var segments = context.Request.Path.Value!.Split('/', StringSplitOptions.RemoveEmptyEntries);
            var target = remoteBase + "/" + string.Join('/', segments.Select(Uri.EscapeDataString)) + "?src=gioweb";

            // 302 (kalıcı değil): dosyalar ileride yerele kopyalanırsa tarayıcı önbelleğe
            // alınmış kalıcı bir yönlendirmeye takılıp kalmasın.
            context.Response.StatusCode = StatusCodes.Status302Found;
            context.Response.Headers["Location"] = target;
            // Aynı görsel için her sayfada yeniden 302 turu atılmasın; kısa tutuluyor ki
            // dosya yerele kopyalandığında davranış bir saat içinde kendiliğinden düzelsin.
            context.Response.Headers["Cache-Control"] = "public, max-age=3600";

            logger?.LogDebug("Uzak yedek: {Path} -> {Target}", context.Request.Path.Value, target);
        });

        return app;
    }

    private static readonly string[] RedirectableExtensions =
        { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".svg", ".avif", ".bmp", ".ico" };

    /// <summary>
    /// İstek uzak siteye yönlendirilebilir mi. Tek bir yerde toplandı ki güvenlik koşulları
    /// gözden kaçmasın.
    /// </summary>
    private static bool IsRedirectableUploadRequest(HttpContext context, string remoteAuthority)
    {
        var request = context.Request;

        // 1) Yalnız okuma yöntemleri.
        if (!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method))
            return false;

        // 2) Zaten yönlendirilmiş istek geri gelmişse zinciri kır.
        if (request.Query.ContainsKey("src")) return false;

        // 3) Kendi kendine yönlendirme (sonsuz döngü) olmasın. Uri.Authority varsayılan portu
        //    zaten atar, yani "https://a.com" ile "a.com:443" aynı sayılır.
        var requestAuthority = new UriBuilder(request.Scheme, request.Host.Host, request.Host.Port ?? -1).Uri.Authority;
        if (string.Equals(requestAuthority, remoteAuthority, StringComparison.OrdinalIgnoreCase))
            return false;

        var path = request.Path.Value;
        if (string.IsNullOrEmpty(path)) return false;

        // 4) /uploads altında kalmalı. PathString kod çözülmüş hâli tutar, yani %2e%2e burada
        //    zaten ".." olarak görünür; ikisi de aşağıda eleniyor.
        if (!path.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase)) return false;

        // 5) Traversal ve ters eğik çizgi reddedilir — hedef adres yalnız bu yoldan kurulduğu
        //    için buradan sızacak bir ".." karşı sitede başka bir kaynağa işaret edebilirdi.
        if (path.Contains("..", StringComparison.Ordinal)) return false;
        // Çift eğik çizgi gerçek bir dosya yolunda anlamsız; protokol-göreli adres denemelerinin
        // klasik biçimi olduğu için baştan eleniyor.
        if (path.Contains("//", StringComparison.Ordinal)) return false;
        if (path.Contains('\\')) return false;

        // 6) Yalnız görsel/medya uzantıları; diğerleri bugünkü gibi 404 kalsın.
        var dot = path.LastIndexOf('.');
        if (dot < 0) return false;
        var ext = path[dot..];

        foreach (var allowed in RedirectableExtensions)
            if (string.Equals(ext, allowed, StringComparison.OrdinalIgnoreCase))
                return true;

        return false;
    }
}
