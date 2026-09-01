using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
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
/// </summary>
public static class SharedUploads
{
    /// <summary>appsettings anahtarı. Değer, diğer uygulamanın uploads klasörünün
    /// mutlak yolu (ör. <c>/Users/x/ProjectYZ/GioWeb/GioWeb/wwwroot/uploads</c>).</summary>
    public const string ConfigKey = "SharedUploadsPath";

    /// <summary>
    /// <c>/uploads</c> altında yedek bir statik dosya kaynağı bağlar.
    ///
    /// ÖNEMLİ: <c>UseStaticFiles()</c>'tan SONRA çağrılmalı. ASP.NET statik dosya
    /// middleware'leri sırayla denenir; ilk bulan sunar. Böylece uygulamanın kendi
    /// dosyaları önceliğini korur, yalnızca bulunamayanlar için diğer klasöre bakılır.
    ///
    /// Yol tanımlı değilse ya da klasör yoksa sessizce hiçbir şey yapmaz — yapılandırma
    /// eksikse uygulama yine de açılır.
    /// </summary>
    public static IApplicationBuilder UseSharedUploads(
        this IApplicationBuilder app,
        IConfiguration configuration,
        ILogger? logger = null)
    {
        ArgumentNullException.ThrowIfNull(app);
        ArgumentNullException.ThrowIfNull(configuration);

        var path = configuration[ConfigKey];
        if (string.IsNullOrWhiteSpace(path))
            return app;

        var full = Path.GetFullPath(path);
        if (!Directory.Exists(full))
        {
            logger?.LogWarning(
                "SharedUploadsPath tanımlı ama klasör yok: {Path} — paylaşılan görseller sunulmayacak.",
                full);
            return app;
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

        logger?.LogInformation("Paylaşılan uploads klasörü bağlandı: {Path}", full);
        return app;
    }
}
