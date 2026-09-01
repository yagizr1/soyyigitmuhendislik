using System.Text.RegularExpressions;

namespace GioNextB2C.Web.Migration
{
    /// <summary>
    /// SQL Server raw SQL'ini MySQL syntax'ına çeviren statik yardımcı.
    /// 30+ migration dosyasını elle değiştirmek yerine merkezi tek noktada
    /// dönüşüm yapılır. MigrationBase.GetMySqlQuery() bunu kullanır.
    /// </summary>
    public static class MySqlSqlTranslator
    {
        public static string Translate(string sqlServerSql)
        {
            if (string.IsNullOrWhiteSpace(sqlServerSql)) return sqlServerSql;

            var sql = sqlServerSql;

            // 1) "if not exists (select * from sysobjects where name='X' and xtype='U') BEGIN ... END"
            //    → BEGIN/END sarmalayıcısını kaldır, içerideki CREATE TABLE'a IF NOT EXISTS ekle
            sql = Regex.Replace(
                sql,
                @"if\s+not\s+exists\s*\(\s*select\s*\*\s*from\s*sysobjects\s+where\s+name\s*=\s*'(?<name>[^']+)'\s+and\s+xtype\s*=\s*'U'\s*\)\s*BEGIN(?<body>[\s\S]*?)\bEND\b",
                m =>
                {
                    var body = m.Groups["body"].Value;
                    body = Regex.Replace(
                        body,
                        @"CREATE\s+TABLE\s*(?:\[dbo\]\.|dbo\.)?\[?(?<tbl>[A-Za-z_][A-Za-z0-9_]*)\]?",
                        "CREATE TABLE IF NOT EXISTS `${tbl}`",
                        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                    return body;
                },
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 2) "IF OBJECT_ID('dbo.X', 'U') IS NOT NULL DROP TABLE dbo.X" → "DROP TABLE IF EXISTS X"
            sql = Regex.Replace(
                sql,
                @"IF\s+OBJECT_ID\s*\(\s*'(?:dbo\.)?(?<tbl>[^']+)'\s*,\s*'U'\s*\)\s+IS\s+NOT\s+NULL\s+DROP\s+TABLE\s+(?:dbo\.)?[A-Za-z_][A-Za-z0-9_]*",
                m => $"DROP TABLE IF EXISTS `{m.Groups["tbl"].Value}`",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 3) "IF COL_LENGTH('dbo.X', 'Y') IS NULL ALTER TABLE ..." → "ALTER TABLE ..."
            //    MigrationHistory tekrar çalıştırmaz; ilk denemede sütun mevcut değil.
            sql = Regex.Replace(
                sql,
                @"IF\s+COL_LENGTH\s*\(\s*'[^']+'\s*,\s*'[^']+'\s*\)\s+IS\s+NULL\s+",
                "",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 4) "if exists(select count(*) from X having COUNT(*) = 0) BEGIN INSERT INTO Y(cols) VALUES(vals) END"
            //    → "INSERT INTO Y(cols) SELECT vals FROM dual WHERE NOT EXISTS (SELECT 1 FROM Y);"
            sql = Regex.Replace(
                sql,
                @"if\s+exists\s*\(\s*select\s+count\s*\(\s*\*\s*\)\s+from\s+(?:dbo\.)?(?<tbl>\w+)\s+having\s+COUNT\s*\(\s*\*\s*\)\s*=\s*0\s*\)\s*BEGIN\s+INSERT\s+INTO\s+(?:dbo\.)?\w+\s*\((?<cols>[^\)]+)\)\s*VALUES\s*\((?<vals>[\s\S]+?)\)\s*\bEND\b",
                m => $"INSERT INTO `{m.Groups["tbl"].Value}` ({m.Groups["cols"].Value}) SELECT {m.Groups["vals"].Value} FROM dual WHERE NOT EXISTS (SELECT 1 FROM `{m.Groups["tbl"].Value}`);",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 5) "if not exists(select * from X where col='val') BEGIN INSERT INTO X(cols) VALUES(vals) END"
            //    → "INSERT INTO X(cols) SELECT vals FROM dual WHERE NOT EXISTS (SELECT 1 FROM X WHERE col='val');"
            sql = Regex.Replace(
                sql,
                @"if\s+not\s+exists\s*\(\s*select\s*\*\s*from\s*(?:dbo\.)?\[?(?<tbl>\w+)\]?\s+where\s+(?<wherecol>\w+)\s*=\s*'(?<whereval>[^']*)'\s*\)\s*BEGIN\s+INSERT\s+INTO\s+(?:dbo\.)?\[?\w+\]?\s*\((?<cols>[^\)]+)\)\s*VALUES\s*\((?<vals>[^\)]+)\)\s*\bEND\b",
                m => $"INSERT INTO `{m.Groups["tbl"].Value}` ({m.Groups["cols"].Value}) SELECT {m.Groups["vals"].Value} FROM dual WHERE NOT EXISTS (SELECT 1 FROM `{m.Groups["tbl"].Value}` WHERE {m.Groups["wherecol"].Value} = '{m.Groups["whereval"].Value}');",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 6) "[dbo]." ve "dbo." önek
            sql = Regex.Replace(sql, @"\[dbo\]\.", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"\bdbo\.", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 7a) Köşeli parantez içinde TIP anahtar kelimesi olanlar — backtick DEĞİL, baş/sonu boşluklu
            //     Örn: "[ID][int] IDENTITY..."  →  "`ID` int IDENTITY..."
            //     "[Aciklama] [varchar](max)" → "`Aciklama` varchar(max)"
            sql = Regex.Replace(
                sql,
                @"\[(?<t>int|bigint|smallint|tinyint|bit|decimal|numeric|varchar|nvarchar|char|nchar|text|ntext|datetime|datetime2|date|time|money|smallmoney|image|uniqueidentifier|float|real|binary|varbinary|bigserial|serial)\]",
                " ${t} ",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 7b) Kalan [X] → `X` (tablo, kolon, constraint adı)
            sql = Regex.Replace(sql, @"\[(?<name>[^\]]+)\]", "`${name}`");

            // 8) IDENTITY(1,1) → AUTO_INCREMENT
            sql = Regex.Replace(sql, @"IDENTITY\s*\(\s*\d+\s*,\s*\d+\s*\)", "AUTO_INCREMENT", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 9) Tip dönüşümleri (sıra önemli — max'lı tipler önce); etrafa boşluk eklenir
            sql = Regex.Replace(sql, @"\bnvarchar\s*\(\s*max\s*\)", " LONGTEXT ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"\bvarchar\s*\(\s*max\s*\)", " LONGTEXT ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"\bnvarchar\s*\(\s*(\d+)\s*\)", "VARCHAR($1)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"\bnchar\s*\(\s*(\d+)\s*\)", "CHAR($1)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"\bbit\b", "TINYINT(1)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            // datetime → DATETIME (zaten uyumlu, sadece okunabilirlik)
            sql = Regex.Replace(sql, @"\bdatetime\b(?!\s*\()", "DATETIME", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 10) Tarih/zaman fonksiyonları
            sql = Regex.Replace(sql, @"GETDATE\s*\(\s*\)", "NOW()", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"NEWID\s*\(\s*\)", "UUID()", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 11) WITH(PAD_INDEX...) clause kaldır (SQL Server index opsiyonları)
            sql = Regex.Replace(sql, @"WITH\s*\(\s*PAD_INDEX[^)]*\)", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);

            // 12) ON [PRIMARY] / ON `PRIMARY` ve TEXTIMAGE_ON [PRIMARY] kaldır
            sql = Regex.Replace(sql, @"\s*TEXTIMAGE_ON\s*`?PRIMARY`?", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"\s*ON\s*`?PRIMARY`?", "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 13) CONSTRAINT `PK_X` PRIMARY KEY CLUSTERED → PRIMARY KEY (boşluk olmayabilir)
            sql = Regex.Replace(sql, @"CONSTRAINT\s*`[^`]+`\s*PRIMARY\s+KEY\s+CLUSTERED", "PRIMARY KEY", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"PRIMARY\s+KEY\s+CLUSTERED", "PRIMARY KEY", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 14) NONCLUSTERED / CLUSTERED INDEX → INDEX
            sql = Regex.Replace(sql, @"CREATE\s+NONCLUSTERED\s+INDEX", "CREATE INDEX", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"CREATE\s+CLUSTERED\s+INDEX", "CREATE INDEX", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 15) ALTER TABLE X ADD CONSTRAINT `DF_X` DEFAULT((Y)) FOR `Z`
            //     → ALTER TABLE X ALTER `Z` SET DEFAULT Y  (boşluk olmayabilir)
            sql = Regex.Replace(
                sql,
                @"ALTER\s+TABLE\s*`?(?<tbl>\w+)`?\s*ADD\s+CONSTRAINT\s*`[^`]+`\s*DEFAULT\s*\(\s*\(?\s*(?<val>[^\)\s]+?)\s*\)?\s*\)\s*FOR\s*`?(?<col>\w+)`?",
                "ALTER TABLE `${tbl}` ALTER `${col}` SET DEFAULT ${val}",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 16) ALTER TABLE X ALTER COLUMN Y → ALTER TABLE X MODIFY COLUMN Y
            sql = Regex.Replace(sql, @"ALTER\s+TABLE\s*(`?\w+`?)\s+ALTER\s+COLUMN\s+", "ALTER TABLE $1 MODIFY COLUMN ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 17) Çoklu deyimler arasında ; eksikse ekle (SQL Server toleranslı, MySQL değil)
            sql = Regex.Replace(sql, @"(?<=\))\s*(?=ALTER\s+TABLE\b)", "; ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"(?<=NULL)\s+(?=(?:ALTER\s+TABLE|UPDATE|INSERT\s+INTO|DELETE\s+FROM|CREATE\s+(?:TABLE|INDEX)|DROP\s+TABLE)\b)", "; ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            sql = Regex.Replace(sql, @"(?<=\d)\s+(?=ALTER\s+TABLE\b)", "; ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            // INSERT/DELETE blokları arasında: ")" sonrası "INSERT" / "DELETE" / "UPDATE" varsa ;
            sql = Regex.Replace(sql, @"(?<=\))\s*(?=INSERT\b|DELETE\s+FROM\b|UPDATE\b)", "; ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            // "Delete from X" sonrası direkt "INSERT" geliyorsa (Cities.json gibi) ; ekle
            sql = Regex.Replace(sql, @"(DELETE\s+FROM\s+`?\w+`?)\s+(?=INSERT\b)", "$1; ", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

            // 18) Çoklu boşlukları sadeleştir
            sql = Regex.Replace(sql, @"[ \t]+", " ");

            return sql;
        }
    }
}
