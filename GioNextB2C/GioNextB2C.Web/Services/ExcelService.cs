using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using ClosedXML.Excel;

namespace GioNextB2C.Web.Services
{
    /// <summary>
    /// Generic Excel export/import. Reflection ile her IEnumerable<T> serileştirilir.
    /// Faz 4: çıktı odaklı; ileride dry-run import eklenir.
    /// </summary>
    public interface IExcelService
    {
        byte[] Export<T>(IEnumerable<T> items, string sheetName = "Sheet1", IEnumerable<string> excludeProperties = null);
        List<Dictionary<string, string>> Import(Stream xlsxStream, int sheetIndex = 1);
    }

    public class ExcelService : IExcelService
    {
        public byte[] Export<T>(IEnumerable<T> items, string sheetName = "Sheet1", IEnumerable<string> excludeProperties = null)
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add(sheetName ?? "Sheet1");

            var props = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead && (excludeProperties == null || !excludeProperties.Contains(p.Name)))
                .Where(p => IsSimpleType(p.PropertyType))
                .ToList();

            // Header
            for (int i = 0; i < props.Count; i++)
            {
                ws.Cell(1, i + 1).Value = props[i].Name;
                ws.Cell(1, i + 1).Style.Font.Bold = true;
                ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#667eea");
                ws.Cell(1, i + 1).Style.Font.FontColor = XLColor.White;
            }

            // Data
            int row = 2;
            foreach (var item in items)
            {
                for (int i = 0; i < props.Count; i++)
                {
                    var v = props[i].GetValue(item);
                    if (v == null) ws.Cell(row, i + 1).Value = "";
                    else if (v is DateTime dt) ws.Cell(row, i + 1).Value = dt;
                    else if (v is decimal d) ws.Cell(row, i + 1).Value = d;
                    else if (v is double db) ws.Cell(row, i + 1).Value = db;
                    else if (v is int ii) ws.Cell(row, i + 1).Value = ii;
                    else if (v is bool b) ws.Cell(row, i + 1).Value = b ? "Evet" : "Hayır";
                    else ws.Cell(row, i + 1).Value = v.ToString();
                }
                row++;
            }
            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(1);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }

        public List<Dictionary<string, string>> Import(Stream xlsxStream, int sheetIndex = 1)
        {
            var rows = new List<Dictionary<string, string>>();
            using var wb = new XLWorkbook(xlsxStream);
            var ws = wb.Worksheet(sheetIndex);
            if (ws == null) return rows;

            var headers = new List<string>();
            var firstRow = ws.FirstRowUsed();
            if (firstRow == null) return rows;
            foreach (var cell in firstRow.Cells())
                headers.Add(cell.GetString());

            foreach (var row in ws.RowsUsed().Skip(1))
            {
                var dict = new Dictionary<string, string>();
                for (int i = 0; i < headers.Count; i++)
                    dict[headers[i]] = row.Cell(i + 1).GetString();
                rows.Add(dict);
            }
            return rows;
        }

        private static bool IsSimpleType(Type t)
        {
            t = Nullable.GetUnderlyingType(t) ?? t;
            return t.IsPrimitive || t.IsEnum
                || t == typeof(string) || t == typeof(decimal) || t == typeof(DateTime)
                || t == typeof(DateTimeOffset) || t == typeof(Guid) || t == typeof(TimeSpan);
        }
    }
}
