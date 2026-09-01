using System.ComponentModel.DataAnnotations;

namespace GioWeb.Models;

public class Announcement
{
    public int Id { get; set; }
    
    public string? TitleTr { get; set; }
    public string? TitleEn { get; set; }
    public string? TitleDe { get; set; }
    public string? TitleFr { get; set; }
    public string? TitleEs { get; set; }
    public string? TitleIt { get; set; }
    public string? TitlePt { get; set; }
    public string? TitleAr { get; set; }
    
    public string? DescriptionTr { get; set; }
    public string? DescriptionEn { get; set; }
    public string? DescriptionDe { get; set; }
    public string? DescriptionFr { get; set; }
    public string? DescriptionEs { get; set; }
    public string? DescriptionIt { get; set; }
    public string? DescriptionPt { get; set; }
    public string? DescriptionAr { get; set; }
    
    public string? ImageUrl { get; set; }
    public string? ActionUrl { get; set; } // Click link
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ExpiryDate { get; set; } // Optional hide after
    
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }

    public string GetTitle(string lang) => lang switch {
        "en" => !string.IsNullOrEmpty(TitleEn) ? TitleEn : TitleTr,
        "de" => !string.IsNullOrEmpty(TitleDe) ? TitleDe : TitleTr,
        "fr" => !string.IsNullOrEmpty(TitleFr) ? TitleFr : TitleTr,
        "es" => !string.IsNullOrEmpty(TitleEs) ? TitleEs : TitleTr,
        "it" => !string.IsNullOrEmpty(TitleIt) ? TitleIt : TitleTr,
        "pt" => !string.IsNullOrEmpty(TitlePt) ? TitlePt : TitleTr,
        "ar" => !string.IsNullOrEmpty(TitleAr) ? TitleAr : TitleTr,
        _ => TitleTr
    };

    public string? GetDescription(string lang) => lang switch {
        "en" => !string.IsNullOrEmpty(DescriptionEn) ? DescriptionEn : DescriptionTr,
        "de" => !string.IsNullOrEmpty(DescriptionDe) ? DescriptionDe : DescriptionTr,
        "fr" => !string.IsNullOrEmpty(DescriptionFr) ? DescriptionFr : DescriptionTr,
        "es" => !string.IsNullOrEmpty(DescriptionEs) ? DescriptionEs : DescriptionTr,
        "it" => !string.IsNullOrEmpty(DescriptionIt) ? DescriptionIt : DescriptionTr,
        "pt" => !string.IsNullOrEmpty(DescriptionPt) ? DescriptionPt : DescriptionTr,
        "ar" => !string.IsNullOrEmpty(DescriptionAr) ? DescriptionAr : DescriptionTr,
        _ => DescriptionTr
    };
}
