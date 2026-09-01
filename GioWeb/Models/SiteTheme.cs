using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

[Table("site_themes")]
public class SiteTheme
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    [Required, MaxLength(100)]
    public string Slug { get; set; } = "";

    [MaxLength(16)]
    public string? IconEmoji { get; set; }

    // Colors (hex with leading #)
    [MaxLength(16)] public string AccentColor    { get; set; } = "#c41e1e";
    [MaxLength(16)] public string SecondaryColor { get; set; } = "#475569";
    [MaxLength(16)] public string TextColor      { get; set; } = "#1e293b";
    [MaxLength(16)] public string HeadingColor   { get; set; } = "#1e293b";
    [MaxLength(16)] public string HeaderBgColor  { get; set; } = "#fdf2e9";

    [MaxLength(200)] public string FontFamily   { get; set; } = "'Inter', sans-serif";
    public int FontSize { get; set; } = 16;

    public bool IsActive  { get; set; } = false;  // Şu an uygulanmış olan tema
    public bool IsBuiltIn { get; set; } = false;  // Seed ile gelen, silinemez

    // --- Seasonal (bayram/özel gün temaları) ---
    // Bu tema belirli bir tarih aralığında otomatik uygulansın mı?
    public bool IsSeasonal { get; set; } = false;

    // Seasonal tema şu an etkin mi? (admin bugün için geçici devre dışı bırakabilir)
    // Non-seasonal temalarda kullanılmaz; default true.
    public bool IsEnabled { get; set; } = true;

    // Yıl tutulmaz. 0/0 = o taraf belirsiz → seasonal tema devre dışı.
    // StartMonth > EndMonth (ör. 12/20 → 1/7) yıl geçişli dönem olarak işlenir.
    public int StartMonth { get; set; } = 0;
    public int StartDay   { get; set; } = 0;
    public int EndMonth   { get; set; } = 0;
    public int EndDay     { get; set; } = 0;

    // --- Fon müziği ---
    [MaxLength(500)]
    public string? BackgroundMusicUrl { get; set; }
    public bool IsMusicEnabled { get; set; } = false;

    // --- Layout/Hero/Products/Footer varyantları ---
    // Tema "preset"i olarak renk + font + layout DOM kompozisyonunu bir arada paketler.
    // Default (0) = mevcut sayfa düzeni; Frues* değerleri Frues-esinli alternatif componentlere geçer.
    public LayoutVariant   LayoutVariant   { get; set; } = LayoutVariant.Default;
    public HeroVariant     HeroVariant     { get; set; } = HeroVariant.Default;
    public ProductsVariant ProductsVariant { get; set; } = ProductsVariant.Default;
    public FooterVariant   FooterVariant   { get; set; } = FooterVariant.Default;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
