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
/// Tamamen idempotent: <c>ADD COLUMN IF NOT EXISTS</c> kullanır (MariaDB/MySQL 10.0+),
/// var olan kolona ve veriye dokunmaz. Her açılışta güvenle çalıştırılabilir.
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
    };

    /// <summary>Çalıştırılacak DDL cümleleri. Kendi SQL yürütme mekanizması olan
    /// uygulamalar (ör. GioWeb'in syncStatements listesi) bunu doğrudan kullanır.</summary>
    public static IEnumerable<string> Statements() =>
        Columns.Select(c =>
            $"ALTER TABLE `{c.Table}` ADD COLUMN IF NOT EXISTS `{c.Column}` {c.Ddl}");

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
