using System.Text.RegularExpressions;

namespace GioWeb.Services;

/// <summary>
/// Harita iframe src normalizasyonu — Google Maps / Yandex Haritalar (ve düz adres) destekler.
/// B2B.Blazor projesindeki HaritaEmbedSrc helper'ından port edildi.
/// </summary>
public static class MapEmbedHelper
{
    /// <summary>
    /// Girdi → iframe-içine konulabilir src URL'i döner. Boş input null döner.
    /// - Tam iframe HTML yapıştırıldıysa src= değerini çıkarır.
    /// - Yandex /maps/ link ise /map-widget/v1/ formatına otomatik çevirir
    ///   (yandex.com.tr/maps/... iframe X-Frame-Options: DENY → bağlanmayı reddeder).
    /// - http(s):// ile başlayan diğer URL'ler olduğu gibi döner (Google embed dahil).
    /// - Düz adres/yer adı yazıldıysa API'siz Google Maps embed'e çevirir.
    /// </summary>
    public static string? Normalize(string? raw)
    {
        var v = (raw ?? "").Trim();
        if (string.IsNullOrEmpty(v)) return null;

        // 1) <iframe src="..."> yapıştırıldıysa src değerini al
        var m = Regex.Match(v, "src=[\"']([^\"']+)[\"']", RegexOptions.IgnoreCase);
        if (m.Success) v = m.Groups[1].Value.Trim();

        // 2) Yandex haritalar → /maps/ yerine /map-widget/v1/ (iframe için zorunlu)
        if (v.StartsWith("http", StringComparison.OrdinalIgnoreCase) && v.Contains("yandex.", StringComparison.OrdinalIgnoreCase))
        {
            if (!v.Contains("/map-widget/", StringComparison.OrdinalIgnoreCase))
                v = Regex.Replace(v, @"(yandex\.[^/]+)/maps/", "$1/map-widget/v1/", RegexOptions.IgnoreCase);
            return v;
        }

        // 3) Diğer URL'ler (Google embed, OpenStreetMap, vs.) olduğu gibi
        if (v.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || v.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return v;

        // 4) Düz adres → Google Maps API'siz embed
        return $"https://maps.google.com/maps?q={Uri.EscapeDataString(v)}&output=embed";
    }
}
