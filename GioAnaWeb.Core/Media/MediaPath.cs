namespace GioAnaWeb.Core.Media;

/// <summary>
/// Görsel yolu normalleştirme — tek tanım yeri.
///
/// Aynı mantık vitrinde dört ayrı view'a (<c>FruesCategoryShowcase</c>, <c>FruesHomeHero</c>,
/// <c>FruesCartDrawer</c>, <c>CategoryFrues</c>) ve birkaç controller'a kopyalanmıştı; hepsi
/// buraya bağlanır. İki tuzağı birden kapatır:
/// <list type="bullet">
///   <item>baştaki <c>/</c> eksikse eklenir — DB'de <c>uploads/x.jpg</c> gibi değerler var;</item>
///   <item>literal <c>"null"</c> string'i boş sayılır — eski ERP akışı bu değeri yazabiliyordu
///         ve <c>IsNullOrWhiteSpace</c> onu yakalamaz.</item>
/// </list>
/// </summary>
public static class MediaPath
{
    /// <summary>
    /// Kullanılabilir bir görsel yolu döner; değer yoksa <c>null</c>.
    /// Mutlak URL'ler (<c>http://</c>, <c>https://</c>, <c>data:</c>) olduğu gibi bırakılır.
    /// </summary>
    public static string? Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;

        var path = value.Trim();
        if (path.Length == 0) return null;
        if (string.Equals(path, "null", StringComparison.OrdinalIgnoreCase)) return null;

        if (path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("//", StringComparison.Ordinal) ||
            path.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            return path;

        return "/" + path.TrimStart('/');
    }

    /// <summary>Sırayla dener, ilk kullanılabilir olanı döner; hiçbiri yoksa <c>null</c>.</summary>
    public static string? FirstUsable(params string?[] candidates)
    {
        foreach (var c in candidates)
        {
            var normalized = Normalize(c);
            if (normalized != null) return normalized;
        }
        return null;
    }
}
