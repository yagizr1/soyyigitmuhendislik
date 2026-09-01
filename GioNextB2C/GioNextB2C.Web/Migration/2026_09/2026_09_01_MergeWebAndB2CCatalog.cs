using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.Migration._2026_09
{
    /// <summary>
    /// GioWeb (kurumsal site) ile GioNextB2C (mağaza) aynı veritabanını paylaşınca
    /// `products` ve `categories` tabloları çakışıyor: sunucuda
    /// lower_case_table_names=1 olduğu için B2C'nin `Products` tablosu ile
    /// GioWeb'in `products` tablosu AYNI tablo.
    ///
    /// Bu migration iki şemayı tek tabloda birleştirir ve kanal bayrağı ekler:
    ///   ShowOnWeb  → kurumsal sitede görünsün mü
    ///   ShowOnB2C  → mağazada görünsün mü
    ///
    /// Tamamen idempotent: yalnızca eksik kolonları ekler. Saf B2C veritabanında
    /// (ör. dekolotus) B2C kolonları zaten var olduğu için sadece bayraklar eklenir.
    /// </summary>
    public class _2026_09_01_MergeWebAndB2CCatalog : MigrationBase
    {
        public override string GetName() => "_2026_09_01_MergeWebAndB2CCatalog";

        // Tüm iş DoAction'da yapılıyor: kolon varlığı çalışma anında kontrol
        // edilmeli, statik SQL ile idempotent olunamıyor.
        public override string GetQuery(NatraDbContext natraDbContext) => string.Empty;

        /// <summary>B2C'nin `Products` üzerinde beklediği kolonlar (dekolotus şemasından birebir).</summary>
        private static readonly (string Name, string Ddl)[] ProductColumns =
        {
            ("stokKodu", "VARCHAR(50) NULL"),
            ("stokAciklamasi", "LONGTEXT NULL"),
            ("olcuBirimi1", "VARCHAR(50) NULL"),
            ("olcuBirimi2", "VARCHAR(50) NULL"),
            ("carpan", "VARCHAR(50) NULL"),
            ("satisFiyati1", "DECIMAL(18,2) NOT NULL DEFAULT 0"),
            ("satisFiyati2", "DECIMAL(18,2) NOT NULL DEFAULT 0"),
            ("satisIskonto", "DECIMAL(18,2) NOT NULL DEFAULT 0"),
            ("dovizKodu", "VARCHAR(50) NULL"),
            ("dovizSatisFiyati1", "DECIMAL(18,2) NOT NULL DEFAULT 0"),
            ("barkod1", "VARCHAR(50) NULL"),
            ("gmno", "VARCHAR(50) NULL"),
            ("marka", "VARCHAR(50) NULL"),
            ("grup", "VARCHAR(50) NULL"),
            ("urunCinsi", "VARCHAR(50) NULL"),
            ("dovizSatisFiyati2", "DECIMAL(18,2) NOT NULL DEFAULT 0"),
            ("grup2", "VARCHAR(50) NULL"),
            ("grup3", "VARCHAR(50) NULL"),
            ("grup4", "VARCHAR(50) NULL"),
            ("resim", "VARCHAR(350) NULL"),
            ("satisYap", "INT(11) NULL"),
            ("recdate", "DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP"),
            ("mrecdate", "DATETIME NULL"),
            ("B2C", "TINYINT(1) NOT NULL DEFAULT 0"),
            ("StokBakiye", "DECIMAL(18,2) NOT NULL DEFAULT 0"),
            ("Vitrinurun", "INT(11) NULL"),
            ("B2Ceklendi", "INT(11) NULL"),
            ("B2Cguncellenecek", "INT(11) NULL"),
            ("AnaID", "INT(11) NULL"),
            ("AnaID2", "INT(11) NULL"),
            ("AnaID3", "INT(11) NULL"),
            ("AnaID4", "INT(11) NULL"),
            ("KategoriID", "INT(11) NULL"),
            ("KategoriID2", "INT(11) NULL"),
            ("KategoriID3", "INT(11) NULL"),
            ("KategoriID4", "INT(11) NULL"),
            ("KategoriAdi", "VARCHAR(50) NULL"),
            ("KategoriAdi2", "VARCHAR(50) NULL"),
            ("KategoriAdi3", "VARCHAR(50) NULL"),
            ("KategoriAdi4", "VARCHAR(50) NULL"),
            ("StokAciklamaB2C", "VARCHAR(150) NULL"),
            ("Aciklama", "LONGTEXT NULL"),
            ("uuid", "VARCHAR(40) NULL"),
            ("SatisKDV", "DECIMAL(18,0) NULL"),
            ("B2CMaxMiktar", "INT(11) NULL"),
            ("stokKoduEn", "VARCHAR(50) NULL"),
            ("stokAciklamasiEn", "VARCHAR(150) NULL"),
            ("markaEn", "VARCHAR(50) NULL"),
            ("kategoriAdiEn", "VARCHAR(150) NULL"),
            ("kategoriAdi2En", "VARCHAR(150) NULL"),
            ("kategoriAdi3En", "VARCHAR(150) NULL"),
            ("stokAciklamaB2CEn", "VARCHAR(150) NULL"),
            ("b2cSatisFiyati", "DECIMAL(10,2) NULL"),
        };

        /// <summary>B2C'nin `Categories` üzerinde beklediği kolonlar.</summary>
        private static readonly (string Name, string Ddl)[] CategoryColumns =
        {
            ("Pr_name", "VARCHAR(50) NULL"),
            ("Pr_parent", "INT(11) NULL"),
            ("Pr_id", "INT(11) NULL"),
            ("Pr_View", "INT(11) NULL"),
            ("Tipi", "INT(11) NULL"),
            ("Seviye", "INT(11) NULL"),
            ("n11ID", "INT(11) NULL"),
            ("n11CatTree", "VARCHAR(350) NULL"),
            ("Sira", "INT(11) NULL"),
            ("BannerPath", "VARCHAR(250) NULL"),
            // GioWeb kategori görselini buraya yazar. Saf B2C veritabanında bu kolon
            // yoktur; Category.ImageUrl eşlemesi her iki tarafta da çalışsın diye eklenir.
            ("ImageUrl", "VARCHAR(500) NULL"),
        };


        public override void DoAction(NatraDbContext db)
        {
            var products = ExistingColumns(db, "products");
            var categories = ExistingColumns(db, "categories");

            // Kolon eklemeden ÖNCE tablonun kime ait olduğunu tespit et:
            // GioWeb satırlarının Slug'ı dolu, B2C satırlarının stokKodu dolu.
            var hadSlug = products.Contains("Slug");
            var hadStokKodu = products.Contains("stokKodu");

            AddMissing(db, "products", ProductColumns, products);
            AddMissing(db, "categories", CategoryColumns, categories);

            var flagsAreNew = !products.Contains("ShowOnWeb");

            // Kanal kolonlarının tanımı GioAnaWeb.Core'da — iki uygulama da oradan
            // okur, böylece bir taraf kolonu değiştirdiğinde diğeri sessizce ayrışmaz.
            GioAnaWeb.Core.Catalog.SharedCatalogSchema.Ensure(db.Database.GetDbConnection());

            if (flagsAreNew)
            {
                BackfillFlags(db, hadSlug, hadStokKodu);
                if (hadSlug) MirrorWebRowsIntoB2CFields(db);
            }
        }

        /// <summary>
        /// Mevcut satırların hangi kanala ait olduğunu veriden çıkarır.
        /// Karışık (birleşmiş) veritabanında her satır kendi kaynağına göre işaretlenir.
        /// </summary>
        private static void BackfillFlags(NatraDbContext db, bool hadSlug, bool hadStokKodu)
        {
            // Slug'ı dolu satırlar GioWeb'in vitrin ürünleri. Saf B2C veritabanında
            // Slug kolonu hiç yoktur; orada hiçbir satır web'e ait değildir.
            var web = hadSlug ? "(Slug IS NOT NULL AND Slug <> '')" : "0";
            db.Database.ExecuteSqlRaw($"UPDATE `products` SET `ShowOnWeb` = IF({web},1,0);");

            // Mağaza tarafına dokunulmuyor: `B2C` kolonu ERP senkronunun ürettiği
            // mevcut bayrak. GioWeb satırları varsayılan 0 ile zaten gizli.
            _ = hadStokKodu;

            // Kategoriler: GioWeb tarafı Slug, B2C tarafı Pr_name doldurur.
            // Slug kolonu yoksa bu saf bir B2C veritabanıdır — tüm kategoriler mağazaya ait.
            var cats = ExistingColumns(db, "categories");
            if (cats.Contains("Slug"))
            {
                db.Database.ExecuteSqlRaw(
                    "UPDATE `categories` SET " +
                    "`ShowOnWeb` = IF(Slug IS NOT NULL AND Slug <> '',1,0), " +
                    "`ShowOnB2C` = IF(Pr_name IS NOT NULL AND Pr_name <> '',1,0);");
            }
            else
            {
                db.Database.ExecuteSqlRaw("UPDATE `categories` SET `ShowOnWeb` = 0, `ShowOnB2C` = 1;");
            }
        }

        /// <summary>
        /// GioWeb ürünlerinin B2C tarafındaki karşılık alanlarını doldurur; böylece
        /// bir ürünü mağazada göstermek istediğinde tek yapman gereken ShowOnB2C=1.
        /// Fiyat/stok yine de elle gözden geçirilmeli.
        /// </summary>
        private static void MirrorWebRowsIntoB2CFields(NatraDbContext db)
        {
            var c = ExistingColumns(db, "products");
            var sets = new List<string>
            {
                "`stokKodu` = COALESCE(NULLIF(`stokKodu`,''), " +
                (c.Contains("ProductCode") ? "NULLIF(`ProductCode`,''), " : "") +
                "CONCAT('WEB-', `Id`))"
            };

            if (c.Contains("NameTr"))
            {
                sets.Add("`stokAciklamasi` = COALESCE(NULLIF(`stokAciklamasi`,''), `NameTr`)");
                sets.Add("`StokAciklamaB2C` = COALESCE(NULLIF(`StokAciklamaB2C`,''), LEFT(`NameTr`,150))");
            }
            if (c.Contains("Price"))
            {
                sets.Add("`satisFiyati1` = IF(`satisFiyati1` = 0, COALESCE(`Price`,0), `satisFiyati1`)");
                sets.Add("`b2cSatisFiyati` = COALESCE(`b2cSatisFiyati`, `Price`)");
            }
            if (c.Contains("Brand")) sets.Add("`marka` = COALESCE(NULLIF(`marka`,''), `Brand`)");
            if (c.Contains("CreatedAt")) sets.Add("`recdate` = COALESCE(`recdate`, `CreatedAt`)");
            if (c.Contains("CategoryId")) sets.Add("`KategoriID` = COALESCE(`KategoriID`, `CategoryId`)");

            db.Database.ExecuteSqlRaw(
                $"UPDATE `products` SET {string.Join(", ", sets)} WHERE `ShowOnWeb` = 1;");
        }

        private static void AddMissing(NatraDbContext db, string table,
            (string Name, string Ddl)[] wanted, HashSet<string> existing)
        {
            var adds = wanted.Where(w => !existing.Contains(w.Name))
                             .Select(w => $"ADD COLUMN `{w.Name}` {w.Ddl}")
                             .ToList();
            if (adds.Count == 0) return;

            db.Database.ExecuteSqlRaw($"ALTER TABLE `{table}` {string.Join(", ", adds)};");
            foreach (var w in wanted) existing.Add(w.Name);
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
