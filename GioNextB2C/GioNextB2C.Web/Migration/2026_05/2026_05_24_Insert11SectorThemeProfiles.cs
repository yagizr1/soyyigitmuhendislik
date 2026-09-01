using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// Faz 2.C — 11 sektöre özel tema profili. 2026 trend renkleri (Pantone Cloud Dancer, Pinterest Jade/Plum/Persimmon, Rose Gold luxury).
    /// Web araştırma sonucuna göre her sektörün karakterini taşıyan modern paletler.
    /// </summary>
    public class _2026_05_24_Insert11SectorThemeProfiles : MigrationBase
    {
        public override string GetName() => "_2026_05_24_Insert11SectorThemeProfiles";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
INSERT IGNORE INTO `ThemeProfile`
(`Code`,`DisplayName`,`PrimaryColor`,`SecondaryColor`,`AccentColor`,`TextColor`,`BackgroundColor`,`FontFamily`,`ButtonStyle`,`HeaderStyle`,`FooterStyle`,`IsDark`,`ThumbnailPath`,`IsActive`,`SortOrder`,`CreatedAt`)
VALUES
-- Mobilya: Earthy neutrals (Corduroy/Bison Hide) + Pantone Cloud Dancer + Jade aksan (2026 furniture trend)
('sector-mobilya',     '🪑 Mobilya — Earthy & Jade',            '#8b6f47', '#c9a87c', '#3d6b5e', '#2c2418', '#f5f4ee', 'Cormorant Garamond, Georgia, serif', 'rounded', 'sticky',     'light',    0, NULL, 1, 200, NOW()),

-- Otomotiv: Satin metallic purple + electric blue + dark luxury (2026 auto trend)
('sector-otomotiv',    '🚗 Otomotiv — Satin Metallic',          '#1c1c2e', '#4a3f6b', '#00d4ff', '#e8e8f0', '#0a0a14', 'Rajdhani, Inter, sans-serif',        'square',  'fixed',      'dark',     1, NULL, 1, 201, NOW()),

-- Beyaz Eşya: Clean minimal Cool Blue + Cloud Dancer (Pinterest 2026 + temizlik algısı)
('sector-beyaz-esya',  '🔌 Beyaz Eşya — Cool Blue Minimal',     '#3a86ff', '#8ecae6', '#219ebc', '#023047', '#f5f4ee', 'Inter, system-ui, sans-serif',       'rounded', 'sticky',     'light',    0, NULL, 1, 202, NOW()),

-- Elektronik: Plum Noir + Cool Blue + Tech (Pinterest 2026)
('sector-elektronik',  '💻 Elektronik — Plum Noir & Tech',       '#3a0ca3', '#4361ee', '#7209b7', '#e0e1dd', '#0d1b2a', 'Space Grotesk, JetBrains Mono, monospace','square','fixed','dark', 1, NULL, 1, 203, NOW()),

-- Bitkisel/Organik: Wasabi + Forest + Cream (Pinterest 2026 Wasabi + earthy)
('sector-bitkisel',    '🌿 Bitkisel & Organik — Wasabi Forest', '#588157', '#a3b18a', '#dad7cd', '#344e41', '#fefae0', 'Source Sans 3, Inter, sans-serif',   'rounded', 'transparent','light',    0, NULL, 1, 204, NOW()),

-- Kozmetik: Rose Gold + Onyx Black + Champagne (luxury beauty 2026)
('sector-kozmetik',    '💄 Kozmetik — Rose Gold Luxury',         '#b76e79', '#1a1a1a', '#d4af6e', '#3a2e2e', '#fdf6f0', 'Playfair Display, Cormorant, serif', 'pill',    'sticky',     'dark',     0, NULL, 1, 205, NOW()),

-- Züccaciye: Cloud Dancer + Brass + Smoky Jewel (cam şeffaflık + altın tonu)
('sector-zuccaciye',   '🍷 Züccaciye — Brass & Cloud',           '#9e8045', '#cdac63', '#5a6c7d', '#2c3e50', '#f5f4ee', 'Lora, Playfair Display, serif',      'rounded', 'transparent','minimal',  0, NULL, 1, 206, NOW()),

-- El Aletleri: Persimmon + Industrial Black + Steel (Pinterest 2026 Persimmon)
('sector-el-aletleri', '🔧 El Aletleri — Persimmon & Steel',     '#e85d04', '#1a1a1a', '#ffba08', '#ffffff', '#212529', 'Roboto Condensed, Oswald, sans-serif','square','fixed', 'dark',  1, NULL, 1, 207, NOW()),

-- Hırdavat: Steel grey + Persimmon orange + dark (endüstriyel B2B)
('sector-hirdavat',    '🔩 Hırdavat — Endüstriyel Steel',        '#495867', '#ff6b35', '#fcb900', '#1d2731', '#dee2e6', 'IBM Plex Sans, Roboto, sans-serif',  'square',  'fixed',      'dark',     0, NULL, 1, 208, NOW()),

-- Kırtasiye/Kitap: Ink navy + Plum + Gold + Kraft cream (Pinterest 2026 Plum Noir)
('sector-kirtasiye',   '📚 Kırtasiye & Kitap — Ink Plum',        '#1a1a2e', '#7d4e57', '#e0a96d', '#1a1a2e', '#fdf8f0', 'Merriweather, Lora, Georgia, serif', 'rounded', 'sticky',     'light',    0, NULL, 1, 209, NOW()),

-- Gıda: Tomato Red + Jade Green + Cream (Pinterest 2026 Jade + taze gıda)
('sector-gida',        '🍎 Gıda & Market — Tomato Jade',         '#d62828', '#1a936f', '#fcbf49', '#264653', '#f4f1de', 'Nunito, Quicksand, sans-serif',      'pill',    'sticky',     'light',    0, NULL, 1, 210, NOW());
";
    }
}
