using Microsoft.EntityFrameworkCore;
using GioWeb.Data;
using GioWeb.Models;

namespace GioWeb.Services;

public class SiteSettingsService
{
    private readonly IDbContextFactory<GioWebDbContext> _dbFactory;
    private Dictionary<string, string?> _cachedSettings = new();
    private DateTime _lastUpdate = DateTime.MinValue;

    public SiteSettingsService(IDbContextFactory<GioWebDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<string> GetSettingAsync(string key, string defaultValue = "")
    {
        if (_cachedSettings.Count == 0 || (DateTime.Now - _lastUpdate).TotalMinutes > 5)
        {
            await RefreshCacheAsync();
        }

        return _cachedSettings.TryGetValue(key, out var val) ? (val ?? defaultValue) : defaultValue;
    }

    /// <summary>
    /// Sync cache okuma — PageTitle/Razor render gibi async lifecycle olmayan yerler için.
    /// Cache boşsa boş döner (ilk async call sonrası dolar).
    /// </summary>
    public string GetCached(string key, string defaultValue = "")
        => _cachedSettings.TryGetValue(key, out var val) ? (val ?? defaultValue) : defaultValue;

    public async Task<string> GetLocalizedSettingAsync(string baseKey, string langCode, string defaultValue = "", bool fallbackToTurkish = true)
    {
        var localizedKey = $"{baseKey}_{langCode.ToLower()}";
        var val = await GetSettingAsync(localizedKey);
        if (string.IsNullOrEmpty(val) && fallbackToTurkish)
        {
            // TR fallback (company_name gibi tek-dil yazılan alanlar için).
            // Menü/başlık gibi her dilin kendi çevirisi olan yerlerde fallbackToTurkish:false geç.
            val = await GetSettingAsync($"{baseKey}_tr");
        }
        return string.IsNullOrEmpty(val) ? defaultValue : val;
    }

    public async Task RefreshCacheAsync()
    {
        try
        {
            using var db = await _dbFactory.CreateDbContextAsync();
            _cachedSettings = await db.SiteSettings.ToDictionaryAsync(s => s.Key, s => s.Value);
            _lastUpdate = DateTime.Now;
        }
        catch { /* Fallback if table not ready */ }
    }

    // ---- Layout / Hero / Footer / Products varyant okuma helper'ları ----
    // Tema varyantları SiteSettings'te string olarak tutulur (örn. "Frues1"), enum'a parse edilir.
    public async Task<LayoutVariant> GetLayoutVariantAsync()
        => ParseEnum<LayoutVariant>(await GetSettingAsync("site_layout_variant"));

    public async Task<HeroVariant> GetHeroVariantAsync()
        => ParseEnum<HeroVariant>(await GetSettingAsync("site_hero_variant"));

    public async Task<ProductsVariant> GetProductsVariantAsync()
        => ParseEnum<ProductsVariant>(await GetSettingAsync("site_products_variant"));

    public async Task<FooterVariant> GetFooterVariantAsync()
        => ParseEnum<FooterVariant>(await GetSettingAsync("site_footer_variant"));

    private static T ParseEnum<T>(string? value) where T : struct, Enum
        => Enum.TryParse<T>(value, ignoreCase: true, out var v) ? v : default;
}
