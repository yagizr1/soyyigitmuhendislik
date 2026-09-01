using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;

namespace GioNextB2C.Web.Migration._2026_05
{
    /// <summary>
    /// Faz 2.D — Koyu temalarda buton kontrast düzeltmeleri + sektör sayısını 10'a indirme (Hırdavat ↔ El Aletleri birleştirildi).
    /// </summary>
    public class _2026_05_25_FixThemeContrastAndConsolidate : MigrationBase
    {
        public override string GetName() => "_2026_05_25_FixThemeContrastAndConsolidate";

        public override string GetQuery(NatraDbContext natraDbContext) => @"
-- 1) Royal Navy: Primary'i altın yap → buton kontrast
UPDATE `ThemeProfile` SET
  `PrimaryColor`='#d4af37',
  `SecondaryColor`='#1e3a5f',
  `AccentColor`='#f5f4ee',
  `BackgroundColor`='#0a2540',
  `TextColor`='#f5f4ee'
WHERE `Code`='royal-navy';

-- 2) Plum Noir: parlak magenta primary
UPDATE `ThemeProfile` SET
  `PrimaryColor`='#f72585',
  `SecondaryColor`='#7209b7',
  `AccentColor`='#4cc9f0',
  `BackgroundColor`='#1a1a2e',
  `TextColor`='#e9ecef'
WHERE `Code`='plum-noir';

-- 3) Otomotiv Satin: electric blue primary, koyu zemin
UPDATE `ThemeProfile` SET
  `PrimaryColor`='#00d4ff',
  `SecondaryColor`='#7b00ff',
  `AccentColor`='#e74c3c',
  `BackgroundColor`='#0a0a14',
  `TextColor`='#f5f4ee'
WHERE `Code`='sector-otomotiv';

-- 4) Elektronik Plum & Tech: parlak mavi primary
UPDATE `ThemeProfile` SET
  `PrimaryColor`='#4cc9f0',
  `SecondaryColor`='#4361ee',
  `AccentColor`='#f72585',
  `BackgroundColor`='#0d1b2a',
  `TextColor`='#e9ecef'
WHERE `Code`='sector-elektronik';

-- 5) Bioluminescent: parlak primary
UPDATE `ThemeProfile` SET
  `PrimaryColor`='#80ffdb',
  `SecondaryColor`='#7400b8',
  `AccentColor`='#ff006e',
  `BackgroundColor`='#03071e',
  `TextColor`='#caf0f8'
WHERE `Code`='bioluminescent';

-- 6) El Aletleri: parlak persimmon, koyu zemin
UPDATE `ThemeProfile` SET
  `DisplayName`='🔧 El Aletleri & Hırdavat — Persimmon Steel',
  `PrimaryColor`='#ffba08',
  `SecondaryColor`='#e85d04',
  `AccentColor`='#dc2f02',
  `BackgroundColor`='#212529',
  `TextColor`='#ffffff'
WHERE `Code`='sector-el-aletleri';

-- 7) Sektör sayısını 10'a indir: Hırdavat'ı sil (El Aletleri ile birleştirildi)
DELETE FROM `ThemeProfile` WHERE `Code`='sector-hirdavat';
";
    }
}
