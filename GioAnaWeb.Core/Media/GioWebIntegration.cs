using Microsoft.Extensions.Configuration;

namespace GioAnaWeb.Core.Media;

/// <summary>
/// Kurumsal site (GioWeb) entegrasyonunun tek anahtarı.
///
/// İki uygulama aynı veritabanını paylaşıyor ama ayrı dosya sistemlerinde çalışıyor.
/// Mağaza, kurumsal sitenin <c>uploads</c> klasörünü yedek statik kaynak olarak bağlayarak
/// oradan yüklenen görselleri gösterebiliyor. Ne var ki kurumsal site ileride yenilenebilir
/// ya da tamamen kaldırılabilir — o zaman mağazanın bu bağa takılıp kalmaması gerekir.
///
/// Bu yüzden bağ tek bir anahtarla açılıp kapanır:
/// <code>
/// "GioWeb": { "Enabled": true, "UploadsPath": "…/GioWeb/wwwroot/uploads" }
/// </code>
///
/// <c>Enabled</c> yazılmamışsa <b>true</b> kabul edilir — mevcut kurulumlar davranış değiştirmez.
/// Kapatıldığında mağaza yalnızca kendi <c>wwwroot</c>'una bakar; görseli kendi klasörüne ekler,
/// değiştirir ve siler.
/// </summary>
public static class GioWebIntegration
{
    /// <summary>appsettings bölümü.</summary>
    public const string SectionKey = "GioWeb";

    /// <summary>Eski tek-anahtar biçimi; <c>GioWeb:UploadsPath</c> yoksa buraya düşülür.</summary>
    public const string LegacyUploadsKey = "SharedUploadsPath";

    /// <summary>
    /// Kurumsal site bağı açık mı? Anahtar hiç yoksa ya da okunamıyorsa <b>true</b>.
    /// Yalnızca açıkça <c>false</c> yazılmışsa kapanır — sessizce devre dışı kalmasın.
    /// </summary>
    public static bool IsEnabled(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var raw = configuration[$"{SectionKey}:Enabled"];
        if (string.IsNullOrWhiteSpace(raw)) return true;
        return !bool.TryParse(raw, out var enabled) || enabled;
    }

    /// <summary>
    /// Kurumsal sitenin genel adresi (ör. <c>https://www.proffice.com.tr</c>).
    /// Dosya yerelde de paylaşılan klasörlerde de bulunamadığında istek buraya yönlendirilir.
    ///
    /// Boş/tanımsızsa <c>null</c> döner ve uzak yedek devre dışı kalır — yerelde çalışırken
    /// dışarı istek gitmesin diye varsayılan KAPALI. <c>GioWeb:Enabled=false</c> ise zaten
    /// tüm entegrasyon kapalıdır.
    /// </summary>
    /// <remarks>
    /// Yalnız mutlak http/https adresi kabul edilir; başka bir şey yazılmışsa sessizce
    /// yanlış davranmak yerine <c>null</c> döner (çağıran uyarı loglar).
    /// </remarks>
    public static string? RemoteBaseUrl(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var raw = configuration[$"{SectionKey}:RemoteBaseUrl"];
        if (string.IsNullOrWhiteSpace(raw)) return null;
        if (!IsEnabled(configuration)) return null;

        var trimmed = raw.Trim().TrimEnd('/');
        if (trimmed.Length == 0) return null;

        return Uri.TryCreate(trimmed, UriKind.Absolute, out var uri)
               && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? trimmed
            : null;
    }

    /// <summary>
    /// Kurumsal sitenin uploads klasörü için aday yollar. Yapılandırmada tek bir string ya da
    /// dizi olabilir; göreli yollar <paramref name="contentRoot"/>'a göre çözülür — sunucuda
    /// mutlak Windows yolu yazmak zorunda kalınmasın.
    /// </summary>
    /// <remarks>
    /// Var olup olmadıkları burada kontrol edilmez; çağıran taraf hangi yolun bulunmadığını
    /// loglayabilsin diye ham (ama mutlaklaştırılmış) liste döner.
    /// </remarks>
    public static IReadOnlyList<string> UploadPaths(IConfiguration configuration, string? contentRoot)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var raw = new List<string>();

        var section = configuration.GetSection($"{SectionKey}:UploadsPath");
        if (!string.IsNullOrWhiteSpace(section.Value))
        {
            raw.Add(section.Value);
        }
        else
        {
            // Dizi biçimi: GioWeb:UploadsPath:0, :1 …
            foreach (var child in section.GetChildren())
                if (!string.IsNullOrWhiteSpace(child.Value))
                    raw.Add(child.Value!);
        }

        if (raw.Count == 0)
        {
            var legacy = configuration[LegacyUploadsKey];
            if (!string.IsNullOrWhiteSpace(legacy)) raw.Add(legacy!);
        }

        var resolved = new List<string>(raw.Count);
        foreach (var path in raw)
        {
            var trimmed = path.Trim();
            if (trimmed.Length == 0) continue;

            var full = Path.IsPathRooted(trimmed) || string.IsNullOrWhiteSpace(contentRoot)
                ? Path.GetFullPath(trimmed)
                : Path.GetFullPath(Path.Combine(contentRoot, trimmed));

            if (!resolved.Contains(full, StringComparer.OrdinalIgnoreCase))
                resolved.Add(full);
        }

        return resolved;
    }
}
