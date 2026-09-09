using System.Data.Common;

namespace GioAnaWeb.Core.Catalog;

/// <summary>
/// Paylaşılan <c>products</c> / <c>categories</c> tablolarının kanal kolonlarının
/// TEK tanım yeri.
///
/// Neden gerekli: iki uygulama da aynı tabloya kendi kolonlarını ekliyordu —
/// B2C kendi migration sisteminden, GioWeb <c>Program.cs</c>'teki "column sync"
/// listesinden. İki taraf aynı kolonu farklı tipte tanımlarsa hangisi önce açılırsa
/// o kazanıyordu; bu sessiz bir ayrışma kaynağıydı. Artık ikisi de burayı çağırır.
///
/// İki iş yapar: kanal kolonlarını açar ve paylaşılan tablodaki zorunlu kolonlara
/// varsayılan değer verir (bkz. <see cref="Defaults"/> — bu olmadan karşı tarafın
/// INSERT'i strict modda reddedilir).
///
/// Tamamen idempotent: <c>ADD COLUMN IF NOT EXISTS</c> / <c>ALTER COLUMN IF EXISTS</c>
/// kullanır, var olan kolona ve veriye dokunmaz. Her açılışta güvenle çalıştırılabilir.
/// </summary>
public static class SharedCatalogSchema
{
    /// <summary>
    /// Kanal kolonları ve DDL'leri.
    ///
    /// Varsayılan değerler bilinçli olarak asimetrik:
    ///   • <c>ShowOnWeb</c> DEFAULT 1 — GioWeb kolonu bilmeden INSERT ettiğinde
    ///     kaydı kendi sitesinde görünür tutar.
    ///   • <c>categories.ShowOnB2C</c> DEFAULT 0 — GioWeb'in eklediği kategori
    ///     mağazada kendiliğinden belirmesin. B2C'den eklenenler entity varsayılanı
    ///     (true) ile geldiği için görünür olur.
    /// <c>products.B2C</c> burada yok: o kolon B2C'nin kendi şemasının parçası,
    /// ERP senkronu yönetir; buradan tanımlamak sahipliği bulanıklaştırırdı.
    /// </summary>
    private static readonly (string Table, string Column, string Ddl)[] Columns =
    {
        ("products",   CatalogChannel.ProductOnWeb,  "tinyint(1) NOT NULL DEFAULT 1"),
        ("categories", CatalogChannel.CategoryOnWeb, "tinyint(1) NOT NULL DEFAULT 1"),
        ("categories", CatalogChannel.CategoryOnB2C, "tinyint(1) NOT NULL DEFAULT 0"),
        // GioWeb ürün görselini buraya yazar. Saf bir B2C veritabanında bu kolon yoktur;
        // Products.ImageUrl eşlemesi her iki tarafta da çalışsın diye eklenir.
        // categories.ImageUrl için aynısı MergeWebAndB2CCatalog'da yapılmıştı.
        ("products",   "ImageUrl",                   "varchar(500) NULL"),
        // Marka bağı. GioWeb'in `brands` tablosuna işaret eder ve GioWeb tarafından
        // yazılır, ama MAĞAZA da okuyor: bir marka pasife alındığında o markanın
        // ürünleri iki sitede de görünmez oluyor, mağaza bu kararı bu kolon üzerinden
        // veriyor. Nullable — markası olmayan ürün kuraldan etkilenmez ve ERP'nin
        // kolonu bilmeyen INSERT'i strict modda reddedilmez.
        // Yabancı anahtar KISITI yok (GioWeb de ham DDL ile açıyor): kolon boşta kalan
        // bir id taşıyabilir, o yüzden görünürlük kuralı "markası pasif OLMAYAN" diye
        // olumsuz yazıldı — kayıp marka satırı ürünü sitede yok etmesin.
        ("products",   "BrandId",                    "int NULL"),
    };

    /// <summary>
    /// Paylaşılan tabloya karşı tarafın BİLMEDİĞİ zorunlu kolonlar için varsayılan değerler.
    ///
    /// Sorun: <c>categories.NameTr</c>, <c>products.Slug</c> gibi kolonlar GioWeb'in
    /// modelinden <c>EnsureCreatedAsync</c> ile <c>NOT NULL</c> ve VARSAYILANSIZ olarak
    /// yaratıldı. Sunucu <c>STRICT_TRANS_TABLES</c> modunda olduğu için, bu kolonları
    /// tanımayan mağaza tarafının INSERT'i "Field 'NameTr' doesn't have a default value"
    /// ile reddediliyordu — yani tablolar birleştikten sonra B2C paneli yeni kategori/ürün
    /// ekleyemiyor, ERP senkronu da INSERT yapamıyordu.
    ///
    /// GioWeb'in syncStatements listesi bu kolonları zaten varsayılanlı tanımlıyor ama
    /// <c>ADD COLUMN IF NOT EXISTS</c> olduğu için kolon var olduğunda hiçbir şey yapmıyor;
    /// varsayılan hiç uygulanmıyordu. Bu yüzden ayrıca <c>ALTER COLUMN ... SET DEFAULT</c>
    /// gerekiyor — yalnızca varsayılanı değiştirir, tipe/nullability'ye ve veriye dokunmaz.
    ///
    /// Ters yön (GioWeb'in bilmediği B2C kolonları) sorun değil: <c>stokKodu</c> ve
    /// arkadaşları <c>NULL</c> ya da varsayılanlı tanımlı.
    /// </summary>
    private static readonly (string Table, string Column, string Default)[] Defaults =
    {
        ("categories", "NameTr",     "''"),
        ("categories", "SortOrder",  "0"),
        ("categories", "IsActive",   "1"),
        ("products",   "Slug",       "''"),
        ("products",   "Price",      "0"),
        ("products",   "IsFeatured", "0"),
        // IsActive = 1: kayıt kurumsal sitede yine de görünmez, görünürlüğü ShowOnWeb
        // belirler. 0 olsaydı web'e açıldığında ikinci bir bayrağı da çevirmek gerekirdi.
        ("products",   "IsActive",   "1"),
        ("products",   "SortOrder",  "0"),
        ("products",   "CreatedAt",  "CURRENT_TIMESTAMP(6)"),
    };

    /// <summary>
    /// Aynı bilgiyi tutan ama iki tarafta farklı genişlikte tanımlanmış kolonlar.
    ///
    /// <c>products.ImageUrl</c> varchar(500) iken karşılığı <c>products.resim</c> varchar(350),
    /// <c>categories.ImageUrl</c> varchar(500) iken <c>categories.BannerPath</c> varchar(250).
    /// Sunucu STRICT modda: uzun bir değer eşlenirken UPDATE patlar ve
    /// <see cref="ChannelPublish"/> hatayı yuttuğu için AYNI cümledeki diğer tüm alanlar da
    /// yazılmamış olur — sessiz ve teşhisi zor bir kayıp. Dar olanı genişletmek bunu kapatır;
    /// veriye dokunmaz, yalnızca üst sınırı yükseltir.
    /// </summary>
    private static readonly (string Table, string Column, string Ddl)[] Widen =
    {
        ("products",   "resim",      "varchar(500) NULL"),
        ("categories", "BannerPath", "varchar(500) NULL"),
    };

    /// <summary>Çalıştırılacak DDL cümleleri. Kendi SQL yürütme mekanizması olan
    /// uygulamalar (ör. GioWeb'in syncStatements listesi) bunu doğrudan kullanır.</summary>
    public static IEnumerable<string> Statements()
    {
        foreach (var c in Columns)
            yield return $"ALTER TABLE `{c.Table}` ADD COLUMN IF NOT EXISTS `{c.Column}` {c.Ddl}";

        // IF EXISTS: saf bir B2C veritabanında GioWeb kolonları hiç yoktur.
        foreach (var d in Defaults)
            yield return $"ALTER TABLE `{d.Table}` ALTER COLUMN IF EXISTS `{d.Column}` SET DEFAULT {d.Default}";

        // MODIFY COLUMN IF EXISTS: MariaDB 10.0+ destekler, kolon yoksa sessizce geçer.
        foreach (var w in Widen)
            yield return $"ALTER TABLE `{w.Table}` MODIFY COLUMN IF EXISTS `{w.Column}` {w.Ddl}";
    }

    /// <summary>
    /// Kanal kolonlarını açık bir bağlantı üzerinde garanti eder.
    /// Tek tek çalıştırılır: bir cümle patlarsa (ör. tablo henüz yok) diğerleri sürer.
    /// </summary>
    public static void Ensure(DbConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        var opened = false;
        if (connection.State != System.Data.ConnectionState.Open)
        {
            connection.Open();
            opened = true;
        }

        try
        {
            foreach (var sql in Statements())
            {
                try
                {
                    using var cmd = connection.CreateCommand();
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }
                catch
                {
                    // Tablo yoksa ya da yetki elvermiyorsa diğer kolonları engelleme.
                }
            }
        }
        finally
        {
            if (opened) connection.Close();
        }
    }
}
