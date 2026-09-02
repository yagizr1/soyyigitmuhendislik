using Microsoft.Extensions.Configuration;

namespace GioAnaWeb.Core.Media;

/// <summary>
/// Uygulamanın KENDİ <c>wwwroot/uploads</c> klasöründeki dosyaları silmek için.
///
/// Neden koşullu: <see cref="GioWebIntegration"/> açıkken <c>/uploads</c> altındaki bir dosya
/// kurumsal siteye ait olabilir ve orası da onu gösteriyor olabilir — silmek karşı sitenin
/// görselini kırar. Bu yüzden fiziksel silme yalnızca bağ KAPALIYKEN yapılır; o durumda mağaza
/// kendi görsellerinin tek sahibidir ve ekleme/değiştirme/silme bütünüyle onun işidir.
///
/// Bağ açıkken davranış eskisi gibi kalır: yalnızca veritabanındaki referans temizlenir,
/// dosya diskte durur.
/// </summary>
public static class LocalUploads
{
    /// <summary>Fiziksel silme bu kurulumda serbest mi.</summary>
    public static bool CanDelete(IConfiguration configuration) =>
        !GioWebIntegration.IsEnabled(configuration);

    /// <summary>
    /// Verilen web yolunu (<c>/uploads/products/xxx.jpg</c>) uygulamanın kendi wwwroot'undan siler.
    /// Siler ve <c>true</c> döner; silmediyse <paramref name="reason"/> nedenini söyler.
    /// </summary>
    /// <remarks>
    /// Güvenlik: yalnızca <c>/uploads/</c> altındaki yollar kabul edilir ve çözülmüş tam yolun
    /// gerçekten o klasörün içinde kaldığı doğrulanır — <c>..</c> ile dışarı çıkılamaz.
    /// Mutlak URL'ler (başka bir sunucudaki görsel) hiç dokunulmadan atlanır.
    /// </remarks>
    public static bool TryDelete(
        IConfiguration configuration,
        string? webRootPath,
        string? webPath,
        out string reason)
    {
        reason = "";

        if (configuration == null || string.IsNullOrWhiteSpace(webRootPath))
        {
            reason = "wwwroot yolu bilinmiyor";
            return false;
        }

        if (!CanDelete(configuration))
        {
            reason = "GioWeb entegrasyonu açık — dosya karşı siteye ait olabilir, yalnızca referans temizlendi";
            return false;
        }

        var normalized = MediaPath.Normalize(webPath);
        if (normalized == null)
        {
            reason = "yol boş";
            return false;
        }

        if (!normalized.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            reason = "yalnızca /uploads altındaki dosyalar silinir";
            return false;
        }

        var uploadsRoot = Path.GetFullPath(Path.Combine(webRootPath, "uploads"));
        var relative = normalized.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var full = Path.GetFullPath(Path.Combine(webRootPath, relative));

        if (!full.StartsWith(uploadsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            reason = "yol uploads klasörünün dışına çıkıyor";
            return false;
        }

        if (!File.Exists(full))
        {
            reason = "dosya zaten yok";
            return false;
        }

        try
        {
            File.Delete(full);
            return true;
        }
        catch (Exception ex)
        {
            reason = ex.Message;
            return false;
        }
    }
}
