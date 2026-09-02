using System.Data.Common;
using System.Text;
using System.Text.RegularExpressions;

namespace GioAnaWeb.Core.Catalog;

/// <summary>
/// Bir kaydı bir kanala AÇARKEN karşı tarafın okuduğu alanları doldurur.
///
/// Neden gerekli: <c>products</c> / <c>categories</c> tabloları paylaşılıyor ama iki
/// uygulama aynı bilgiyi FARKLI kolonlarda tutuyor — kategori adı B2C'de
/// <c>Pr_name</c>, GioWeb'de <c>NameTr</c>; kategori sırası <c>Sira</c> ve
/// <c>SortOrder</c>. Bu yüzden kanal bayrağını çevirmek tek başına yetmez:
/// bayrağı açılan kayıt karşı tarafta isimsiz, slug'sız, kategorisiz görünür.
///
/// <see cref="CatalogChannel"/> bayrakların, <see cref="SharedCatalogSchema"/>
/// kolonların tek tanım yeriydi; burası da <b>alan eşlemesinin</b> tek tanım yeri.
///
/// _2026_09_01_MergeWebAndB2CCatalog ve _2026_09_01_MapWebCategoriesToB2C aynı
/// eşlemeyi TOPLU olarak, yalnızca GioWeb → B2C yönünde ve yalnızca bir kez
/// (MigrationHistory ile korunuyor) yapmıştı. Burası tek satır ve iki yön için:
/// yönetici panelde bayrağı her çevirdiğinde çalışır.
///
/// Tüm yazmalar <c>COALESCE(NULLIF(...))</c> ile korunur — karşı tarafta zaten
/// veri varsa dokunulmaz. Bu yüzden aynı kayıt için tekrar tekrar çağrılabilir.
/// </summary>
public static class ChannelPublish
{
    /// <summary>
    /// B2C kategorisini kurumsal sitenin okuduğu alanlara eşler
    /// (<c>ShowOnWeb = 1</c> yapılmadan hemen önce/sonra çağrılır).
    /// </summary>
    public static void CategoryToWeb(DbConnection connection, int id) =>
        Run(connection, "categories", id, cols => Build(cols, new[]
        {
            // GioWeb kategori adını NameTr'den okur; B2C Pr_name'e yazar.
            ("NameTr",    "COALESCE(NULLIF(`NameTr`,''), `Pr_name`)"),
            // Sıra ve aktiflik: iki tarafın ayrı kolonları, aynı anlam.
            ("SortOrder", "COALESCE(NULLIF(`SortOrder`,0), `Sira`, 0)"),
            // B2C üst kategorisi 0 ile "kök" der, GioWeb NULL ile.
            ("ParentId",  "COALESCE(`ParentId`, NULLIF(`Pr_parent`, 0))"),
            // Görsel: B2C paneli BannerPath'e, GioWeb ImageUrl'e yükler.
            ("ImageUrl",  "COALESCE(NULLIF(`ImageUrl`,''), `BannerPath`)"),
        }),
        // Ürünlerdeki ile aynı gerekçe: IsActive `NOT NULL` ve varsayılansız, mağaza
        // tarafından gelen kategori 0 ile doğup web'de görünmez kalırdı.
        preSets: cols => NewToWeb(cols, "categories"),
        slugColumn: "Slug", slugSource: "Pr_name");

    /// <summary>GioWeb kategorisini mağazanın okuduğu alanlara eşler.</summary>
    public static void CategoryToB2C(DbConnection connection, int id) =>
        Run(connection, "categories", id, cols => Build(cols, new[]
        {
            ("Pr_name",    "COALESCE(NULLIF(`Pr_name`,''), `NameTr`)"),
            ("Sira",       "COALESCE(NULLIF(`Sira`,0), `SortOrder`, 0)"),
            // HomeController üst seviye kategorileri Pr_parent == 0 ile arar;
            // GioWeb kökü NULL bırakır, 0'a çeviriyoruz.
            ("Pr_parent",  "COALESCE(`Pr_parent`, `ParentId`, 0)"),
            ("Pr_view",    "COALESCE(`Pr_view`, IF(`IsActive` = 0, 0, 1))"),
            ("BannerPath", "COALESCE(NULLIF(`BannerPath`,''), `ImageUrl`)"),
        }));

    /// <summary>B2C ürününü kurumsal sitenin okuduğu alanlara eşler.</summary>
    public static void ProductToWeb(DbConnection connection, int id) =>
        Run(connection, "products", id, cols => Build(cols, new[]
        {
            // B2C'de ürün adı yok: kısa ad StokAciklamaB2C, uzun ad stokAciklamasi.
            ("NameTr",     "COALESCE(NULLIF(`NameTr`,''), NULLIF(`StokAciklamaB2C`,''), NULLIF(`stokAciklamasi`,''), `stokKodu`)"),
            ("ProductCode","COALESCE(NULLIF(`ProductCode`,''), `stokKodu`)"),
            ("CategoryId", "COALESCE(`CategoryId`, NULLIF(`KategoriID`,0), NULLIF(`AnaID`,0))"),
            ("Price",      "IF(COALESCE(`Price`,0) = 0, COALESCE(NULLIF(`B2Csatisfiyati`,0), `satisFiyati1`, 0), `Price`)"),
            ("CreatedAt",  "COALESCE(`CreatedAt`, `recdate`)"),
            // Görsel: mağaza `resim`e, kurumsal site `ImageUrl`e yazar — kategorideki
            // BannerPath/ImageUrl çiftinin ürün karşılığı. NULLIF'in ikinci katmanı
            // literal 'null' string'i içindir: eski ERP akışı resim alanına bunu
            // yazabiliyordu ve boşluk kontrolleri onu yakalamaz.
            ("ImageUrl",   "COALESCE(NULLIF(`ImageUrl`,''), NULLIF(NULLIF(`resim`,''),'null'))"),
        }),
        // IsMaster ve IsActive'in ikisi de `NOT NULL DEFAULT 0` (IsActive'de varsayılan
        // hiç yok). Mağaza tarafı bu kolonları bilmeden INSERT ettiği için ERP'den gelen
        // ürün 0/0 ile doğuyor: GioWeb ürün listesi yalnızca IsMaster olanları gösterir,
        // site de yalnızca IsActive olanları — yani ürün web'e açılsa bile görünmez.
        //
        // Koşulsuz 1 yazmak ise GioWeb'in KENDİ verisini bozar: IsMaster=0 satırların
        // hepsi koleksiyon alt ürünleri, IsActive=0 olanlar da bilinçle yayından
        // kaldırılmış kayıtlar olabilir.
        //
        // Ayrım: NameTr boşsa GioWeb bu satırı hiç tanımamış demektir. Bu yüzden asıl
        // eşlemeden ÖNCE çalışır — eşleme NameTr'yi dolduracağı için sonrasında bu
        // ayrım yapılamaz.
        preSets: cols => NewToWeb(cols, "products"),
        slugColumn: "Slug", slugSource: "StokAciklamaB2C", slugFallback: "stokKodu");

    /// <summary>GioWeb ürününü mağazanın okuduğu alanlara eşler.</summary>
    public static void ProductToB2C(DbConnection connection, int id) =>
        Run(connection, "products", id, cols => Build(cols, new[]
        {
            // stokKodu B2C'nin doğal anahtarı — boş kalamaz. ERP'deki gerçek bir
            // kodla çakışmasın diye WEB- öneki veriyoruz.
            ("stokKodu",          "COALESCE(NULLIF(`stokKodu`,''), NULLIF(`ProductCode`,''), CONCAT('WEB-', `Id`))"),
            ("stokAciklamasi",    "COALESCE(NULLIF(`stokAciklamasi`,''), `NameTr`)"),
            ("StokAciklamaB2C",   "COALESCE(NULLIF(`StokAciklamaB2C`,''), LEFT(`NameTr`,150))"),
            ("satisFiyati1",      "IF(`satisFiyati1` = 0, COALESCE(`Price`,0), `satisFiyati1`)"),
            ("B2Csatisfiyati",    "IF(COALESCE(`B2Csatisfiyati`,0) = 0, COALESCE(`Price`,0), `B2Csatisfiyati`)"),
            ("KategoriID",        "COALESCE(NULLIF(`KategoriID`,0), `CategoryId`)"),
            ("recdate",           "COALESCE(`recdate`, `CreatedAt`)"),
            // Ters yön: bkz. ProductToWeb'deki ImageUrl notu.
            ("resim",             "COALESCE(NULLIF(NULLIF(`resim`,''),'null'), `ImageUrl`)"),
        }));

    // ---------------------------------------------------------------------

    /// <summary>
    /// Yalnızca gerçekten VAR OLAN kolonlar için SET parçası üretir.
    ///
    /// Saf bir B2C veritabanında GioWeb kolonları (NameTr, SortOrder...) hiç yoktur;
    /// saf bir GioWeb veritabanında da B2C kolonları yoktur. Kolon listesine göre
    /// süzmezsek "Unknown column" ile patlarız — oysa o durumda yapılacak bir eşleme
    /// zaten yoktur.
    /// </summary>
    private static string Build(HashSet<string> columns, (string Column, string Expression)[] pairs)
    {
        var sets = new List<string>();
        foreach (var (column, expression) in pairs)
        {
            if (!columns.Contains(column)) continue;
            // İfadenin referans verdiği kolonlardan biri yoksa o eşleme atlanır.
            if (ReferencedColumns(expression).Any(r => !columns.Contains(r))) continue;
            sets.Add($"`{column}` = {expression}");
        }
        return string.Join(", ", sets);
    }

    /// <summary>
    /// Kurumsal sitenin "bu satır bende var" saydığı bayrakları, YALNIZCA GioWeb'in
    /// o satırı hiç tanımadığı durumda açar (NameTr boş ⇒ mağaza tarafından geliyor).
    /// GioWeb'in kendi kararlarını (pasife alınmış ürün, alt ürün) ezmez.
    /// </summary>
    private static string NewToWeb(HashSet<string> columns, string table)
    {
        if (!columns.Contains("NameTr")) return "";
        const string isNew = "`NameTr` IS NULL OR `NameTr` = ''";

        var sets = new List<string>();
        if (columns.Contains("IsActive"))
            sets.Add($"`IsActive` = IF({isNew}, 1, `IsActive`)");
        // IsMaster yalnızca ürünlerde var — kategoride ana/alt ayrımı yok.
        if (table == "products" && columns.Contains("IsMaster"))
            sets.Add($"`IsMaster` = IF({isNew}, 1, `IsMaster`)");
        return string.Join(", ", sets);
    }

    private static IEnumerable<string> ReferencedColumns(string expression) =>
        Regex.Matches(expression, "`([^`]+)`").Select(m => m.Groups[1].Value);

    private static void Run(
        DbConnection connection,
        string table,
        int id,
        Func<HashSet<string>, string> setBuilder,
        Func<HashSet<string>, string>? preSets = null,
        string? slugColumn = null,
        string? slugSource = null,
        string? slugFallback = null)
    {
        ArgumentNullException.ThrowIfNull(connection);
        if (id <= 0) return;

        var opened = false;
        if (connection.State != System.Data.ConnectionState.Open)
        {
            connection.Open();
            opened = true;
        }

        try
        {
            var columns = ExistingColumns(connection, table);
            if (columns.Count == 0) return;

            var pre = preSets?.Invoke(columns);
            if (!string.IsNullOrEmpty(pre))
                Execute(connection, $"UPDATE `{table}` SET {pre} WHERE `Id` = @id;", id);

            var sets = setBuilder(columns);
            if (!string.IsNullOrEmpty(sets))
                Execute(connection, $"UPDATE `{table}` SET {sets} WHERE `Id` = @id;", id);

            // Slug SQL'de üretilemez: Türkçe karakter katlaması ve ardışık tire
            // temizliği gerekiyor. Değeri C# tarafında üretip parametre geçiyoruz.
            if (slugColumn != null && columns.Contains(slugColumn))
                FillSlug(connection, table, id, slugColumn, slugSource, slugFallback, columns);
        }
        catch
        {
            // Eşleme bir kolaylık: başarısız olsa da bayrağın kendisi yazılmış olmalı.
            // Kayıt karşı tarafta eksik görünür ama panel çalışmaya devam eder.
        }
        finally
        {
            if (opened) connection.Close();
        }
    }

    private static void FillSlug(
        DbConnection connection, string table, int id, string slugColumn,
        string? source, string? fallback, HashSet<string> columns)
    {
        var sources = new[] { source, fallback }.Where(s => s != null && columns.Contains(s)).ToArray();
        if (sources.Length == 0) return;

        var select = string.Join(", ", sources.Select(s => $"`{s}`"));
        string? raw = null;

        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText = $"SELECT {select} FROM `{table}` WHERE `Id` = @id AND (`{slugColumn}` IS NULL OR `{slugColumn}` = '') LIMIT 1;";
            AddId(cmd, id);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return; // Slug zaten dolu — dokunma.
            for (var i = 0; i < sources.Length && string.IsNullOrWhiteSpace(raw); i++)
                raw = reader.IsDBNull(i) ? null : reader.GetString(i);
        }

        var slug = Slugify(raw);
        if (string.IsNullOrEmpty(slug)) return;

        // Slug tekil olmalı: aynı slug başka bir satırdaysa id ekle.
        using (var cmd = connection.CreateCommand())
        {
            cmd.CommandText =
                $"UPDATE `{table}` SET `{slugColumn}` = " +
                $"IF(EXISTS(SELECT 1 FROM (SELECT `Id` FROM `{table}` WHERE `{slugColumn}` = @slug AND `Id` <> @id) x), " +
                $"CONCAT(@slug, '-', `Id`), @slug) " +
                $"WHERE `Id` = @id AND (`{slugColumn}` IS NULL OR `{slugColumn}` = '');";
            AddId(cmd, id);
            var p = cmd.CreateParameter();
            p.ParameterName = "@slug";
            p.Value = slug;
            cmd.Parameters.Add(p);
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Türkçe karakterleri katlayan URL uzantısı üreticisi. Panel bileşenlerindeki
    /// yerel kopyaların yerini alır — slug kuralı iki uygulamada da aynı olmalı,
    /// yoksa aynı kayıt iki sitede farklı adresle görünür.
    /// </summary>
    public static string Slugify(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "";

        // Türkçe harfler ToLowerInvariant'tan ÖNCE katlanmalı: "İ" (U+0130) invariant
        // küçültmede birleşik noktalı bir diziye dönüşüyor ve ASCII süzgecinde
        // kayboluyor — "İstanbul" → "stanbul" olurdu.
        var lowered = name
            .Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i')
            .Replace('Ç', 'c').Replace('ç', 'c')
            .Replace('Ğ', 'g').Replace('ğ', 'g')
            .Replace('Ö', 'o').Replace('ö', 'o')
            .Replace('Ş', 's').Replace('ş', 's')
            .Replace('Ü', 'u').Replace('ü', 'u')
            .ToLowerInvariant();

        var sb = new StringBuilder(lowered.Length);
        foreach (var ch in lowered)
            sb.Append(char.IsLetterOrDigit(ch) && ch < 128 ? ch : '-');

        return Regex.Replace(sb.ToString(), "-+", "-").Trim('-');
    }

    private static HashSet<string> ExistingColumns(DbConnection connection, string table)
    {
        var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            using var cmd = connection.CreateCommand();
            cmd.CommandText = $"SHOW COLUMNS FROM `{table}`;";
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) found.Add(reader.GetString(0));
        }
        catch
        {
            // Tablo yoksa boş küme döner; çağıran hiçbir şey yapmaz.
        }
        return found;
    }

    private static void Execute(DbConnection connection, string sql, int id)
    {
        using var cmd = connection.CreateCommand();
        cmd.CommandText = sql;
        AddId(cmd, id);
        cmd.ExecuteNonQuery();
    }

    private static void AddId(DbCommand cmd, int id)
    {
        var p = cmd.CreateParameter();
        p.ParameterName = "@id";
        p.Value = id;
        cmd.Parameters.Add(p);
    }
}
