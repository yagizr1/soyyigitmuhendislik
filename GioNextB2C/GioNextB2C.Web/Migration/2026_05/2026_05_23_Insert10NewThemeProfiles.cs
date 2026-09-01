using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// Faz 2.B — 10 yeni etkileyici tema profili (2026 Pantone Cloud Dancer + Pinterest Cool Blue/Jade/Plum/Wasabi/Persimmon palette).
    /// </summary>
    public class _2026_05_23_Insert10NewThemeProfiles : MigrationBase
    {
        public override string GetName() => "_2026_05_23_Insert10NewThemeProfiles";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
INSERT IGNORE INTO `ThemeProfile`
(`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`ThumbnailPath`,`IsActive`,`SortOrder`,`CreatedAt`)
VALUES
-- Pantone 2026 Color of the Year: Cloud Dancer (#F5F4EE) — soft, airy, reset
('cloud-dancer',      'Cloud Dancer — Pantone 2026',             '#3d6b5e', '#a3b18a', '#cdac63', '#1a1a1a', '#f5f4ee', 'Inter, system-ui, sans-serif',      'rounded',  'sticky',     'light',    0, NULL, 1, 100, NOW()),
-- Pinterest 2026: Cool Blue + Cloud Dancer
('cool-blue',         'Cool Blue — Pinterest 2026',              '#3a86ff', '#8ecae6', '#fb8500', '#023047', '#f5f4ee', 'Manrope, Inter, sans-serif',        'rounded',  'sticky',     'light',    0, NULL, 1, 101, NOW()),
-- Pinterest 2026: Jade — derinlikli yeşil
('jade-modern',       'Jade Modern — Derinlik',                  '#1a936f', '#88d498', '#f4d35e', '#114b5f', '#f3e9d2', 'Manrope, Inter, sans-serif',        'pill',     'sticky',     'light',    0, NULL, 1, 102, NOW()),
-- Pinterest 2026: Plum Noir — koyu mor lüks
('plum-noir',         'Plum Noir — Smoky Jewel',                 '#3a0ca3', '#4361ee', '#f72585', '#e0e1dd', '#1a1a2e', 'Cormorant Garamond, serif',         'rounded',  'fixed',      'dark',     1, NULL, 1, 103, NOW()),
-- Pinterest 2026: Wasabi — earthy yeşil
('wasabi-earth',      'Wasabi Earth — Doğal',                    '#588157', '#a3b18a', '#dda15e', '#3a5a40', '#fefae0', 'Source Sans 3, Inter, sans-serif',  'rounded',  'transparent','light',    0, NULL, 1, 104, NOW()),
-- Pinterest 2026: Persimmon — sıcak turuncu
('persimmon-warm',    'Persimmon Warm — Sıcak Enerji',           '#e85d04', '#f48c06', '#370617', '#370617', '#fff5e1', 'Poppins, Nunito, sans-serif',       'pill',     'sticky',     'light',    0, NULL, 1, 105, NOW()),
-- Bioluminescent gradient (2026 web trend)
('bioluminescent',    'Bioluminescent — Glow Tech',              '#7400b8', '#0096c7', '#80ffdb', '#caf0f8', '#03071e', 'Space Grotesk, sans-serif',         'rounded',  'fixed',      'dark',     1, NULL, 1, 106, NOW()),
-- Royal Navy + Gold (luxury klasiği)
('royal-navy',        'Royal Navy — Gold Edition',               '#0a2540', '#1e3a5f', '#d4af37', '#f5f4ee', '#0a2540', 'Cormorant Garamond, Playfair, serif','rounded', 'fixed',      'dark',     1, NULL, 1, 107, NOW()),
-- Pastel Dream — Gen-Z pastel
('pastel-dream',      'Pastel Dream — Soft Pop',                 '#ffafcc', '#cdb4db', '#bde0fe', '#5a4a6a', '#fff0f5', 'Quicksand, Nunito, sans-serif',     'pill',     'sticky',     'light',    0, NULL, 1, 108, NOW()),
-- Minimal Mono — siyah/beyaz minimalizm
('minimal-mono',      'Minimal Mono — Pure',                     '#000000', '#ffffff', '#1a936f', '#1a1a1a', '#f5f4ee', 'Inter, Helvetica, sans-serif',      'square',   'sticky',     'minimal',  0, NULL, 1, 109, NOW());
";
    }
}
