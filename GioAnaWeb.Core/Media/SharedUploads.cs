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
        {
            logger?.LogInformation(
                "GioWeb:UploadsPath (ya da {Legacy}) tanımlı değil — paylaşılan uploads klasörü bağlanmadı.",
                GioWebIntegration.LegacyUploadsKey);
            return app;
        }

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

        if (mounted == 0)
            logger?.LogWarning(
                "GioWeb uploads için {Count} aday yol denendi, hiçbiri bulunamadı: {Paths}. " +
                "Kurumsal siteden yüklenen görseller bu uygulamada 404 verecek — " +
                "GioWeb:UploadsPath ayarını sunucudaki gerçek klasöre yöneltin.",
                candidates.Count, string.Join(" | ", missing));
        else if (missing.Count > 0)
            logger?.LogDebug("Bulunamayan aday uploads yolları: {Paths}", string.Join(" | ", missing));

        return app;
    }
}
