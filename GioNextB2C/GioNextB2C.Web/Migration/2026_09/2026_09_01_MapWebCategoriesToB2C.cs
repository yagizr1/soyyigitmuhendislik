using System;
using System.Data;
using System.Collections.Generic;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.Migration._2026_09
{
    /// <summary>
    /// GioWeb'den gelen kategori ve ürünleri B2C'nin okuduğu alanlara eşler.
    ///
    /// Şemalar _2026_09_01_MergeWebAndB2CCatalog ile birleşti ama alanlar boş kaldı:
    ///   • B2C kategori adını Pr_name'den okur — GioWeb NameTr'ye yazar
    ///   • Üst seviye kategori sorgusu Pr_parent == 0 arar — GioWeb ParentId NULL bırakır
    ///   • /urunler?subcat={cat.ID} filtresi x.AnaID == subcat ile çalışır — AnaID NULL
    ///
    /// Bu yüzden ShowOnB2C=1 yapmak tek başına yetmiyordu: kategori adsız görünür,
    /// içine girince hiçbir ürün listelenmezdi.
    ///
    /// Yalnızca B2C alanı BOŞ olan satırlara yazar; B2C'den girilmiş veriyi ezmez.
    /// ShowOnB2C'ye dokunmaz — hangi kategorinin mağazada görüneceği içerik kararıdır,
    /// bu migration sadece görünebilir hale getirir.
    /// </summary>
    public class _2026_09_01_MapWebCategoriesToB2C : MigrationBase
    {
        public override string GetName() => "_2026_09_01_MapWebCategoriesToB2C";

        // Kolon varlığı çalışma anında kontrol edilmeli: saf B2C veritabanında
        // GioWeb kolonları (NameTr, ParentId, CategoryId...) hiç yoktur.
        public override string GetQuery(NatraDbContext natraDbContext) => string.Empty;

        public override void DoAction(NatraDbContext db)
        {
            var cats = ExistingColumns(db, "categories");
            var prods = ExistingColumns(db, "products");

            // GioWeb kolonları yoksa bu saf bir B2C veritabanıdır — eşlenecek bir şey yok.
            if (!cats.Contains("NameTr")) return;

            var catSets = new List<string>
            {
                "`Pr_name` = COALESCE(NULLIF(`Pr_name`,''), `NameTr`)"
            };
            // Üst seviye: HomeController Pr_parent == 0 arıyor, FruesHeader == 0 || == null.
            // 0 yazmak iki sorguyu da karşılar.
            catSets.Add(cats.Contains("ParentId")
                ? "`Pr_parent` = COALESCE(`Pr_parent`, IFNULL(`ParentId`, 0))"
                : "`Pr_parent` = COALESCE(`Pr_parent`, 0)");
            if (cats.Contains("IsActive"))
                catSets.Add("`Pr_view` = COALESCE(`Pr_view`, IFNULL(`IsActive`, 1))");
            if (cats.Contains("SortOrder"))
                catSets.Add("`Sira` = COALESCE(`Sira`, `SortOrder`)");

            db.Database.ExecuteSqlRaw(
                $"UPDATE `categories` SET {string.Join(", ", catSets)} " +
                "WHERE `NameTr` IS NOT NULL AND `NameTr` <> '';");

            // Ürün → kategori bağı. Pr_id bilinçli olarak NULL bırakılıyor:
            // doldurulursa /kategori/{slug}/{Pr_id} rotası canlanır ve bilinen
            // NULL int hatasını geri getirir.
            if (prods.Contains("CategoryId"))
            {
                var prodSets = new List<string> { "p.`AnaID` = COALESCE(p.`AnaID`, p.`CategoryId`)" };
                if (cats.Contains("NameTr"))
                    prodSets.Add("p.`KategoriAdi` = COALESCE(NULLIF(p.`KategoriAdi`,''), LEFT(c.`NameTr`,50))");

                db.Database.ExecuteSqlRaw(
                    "UPDATE `products` p JOIN `categories` c ON c.`Id` = p.`CategoryId` " +
                    $"SET {string.Join(", ", prodSets)} WHERE p.`CategoryId` IS NOT NULL;");
            }
        }

        /// <summary>Tablonun kolon adlarını büyük/küçük harf duyarsız kümede döner.</summary>
        private static HashSet<string> ExistingColumns(NatraDbContext db, string table)
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var conn = db.Database.GetDbConnection();
            var opened = false;
            if (conn.State == ConnectionState.Closed) { conn.Open(); opened = true; }
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText =
                    "SELECT COLUMN_NAME FROM information_schema.COLUMNS " +
                    "WHERE TABLE_SCHEMA = DATABASE() AND LOWER(TABLE_NAME) = @t";
                var p = cmd.CreateParameter();
                p.ParameterName = "@t";
                p.Value = table.ToLowerInvariant();
                cmd.Parameters.Add(p);

                using var r = cmd.ExecuteReader();
                while (r.Read()) set.Add(r.GetString(0));
            }
            finally
            {
                if (opened) conn.Close();
            }
            return set;
        }
    }
}
