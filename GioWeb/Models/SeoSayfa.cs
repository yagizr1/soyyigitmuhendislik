using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioWeb.Models;

/// <summary>
/// Ürün / kategori / CMS sayfası için sayfa bazlı SEO kaydı.
/// Google SERP başlığı, meta açıklama, canonical ve Open Graph görseli.
/// </summary>
[Table("seo_sayfa")]
public class SeoSayfa
{
    public const string TipUrun = "urun";
    public const string TipKategori = "kategori";
    public const string TipSayfa = "sayfa";

    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>urun | kategori | sayfa</summary>
    [Required, MaxLength(30)]
    [Column("sayfa_tipi")]
    public string SayfaTipi { get; set; } = TipUrun;

    /// <summary>İlgili ürün / kategori / pages.id</summary>
    [Column("kayit_id")]
    public int KayitId { get; set; }

    [Required, MaxLength(200)]
    [Column("slug")]
    public string Slug { get; set; } = "";

    [MaxLength(70)]
    [Column("seo_baslik")]
    public string? SeoBaslik { get; set; }

    [MaxLength(170)]
    [Column("meta_aciklama")]
    public string? MetaAciklama { get; set; }

    [MaxLength(300)]
    [Column("canonical_url")]
    public string? CanonicalUrl { get; set; }

    [MaxLength(500)]
    [Column("og_gorsel")]
    public string? OgGorsel { get; set; }

    [Column("noindex")]
    public bool Noindex { get; set; }

    [Column("guncelleme")]
    public DateTime Guncelleme { get; set; } = DateTime.UtcNow;
}
