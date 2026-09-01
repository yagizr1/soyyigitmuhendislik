using System.Data;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Dinamik sayfa render — admin'den /admin/pages ile eklenen sayfaları slug üzerinden gösterir.
    /// Örn: /sertifika → Slug='sertifika' olan Page kaydını render eder.
    /// </summary>
    public class PageController : Controller
    {
        public class PageVm
        {
            public string PageName { get; set; }
            public string PageContent { get; set; }
            public string CoverImagePath { get; set; }
            public string MetaTitle { get; set; }
            public string MetaDescription { get; set; }
        }

        // Raw ADO.NET — Page tablosunda NULL int kolonlar EF Core'u patlatabiliyor
        public IActionResult View(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug)) return NotFound();
            PageVm vm = null;
            using (var db = new NatraDbContext())
            {
                var conn = db.Database.GetDbConnection();
                if (conn.State != ConnectionState.Open) conn.Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT `PageName`,`PageContent`,`CoverImagePath`,`MetaTitle`,`MetaDescription` FROM `Page` WHERE `Slug`=@s LIMIT 1;";
                var p = cmd.CreateParameter(); p.ParameterName = "@s"; p.DbType = DbType.String; p.Value = slug; cmd.Parameters.Add(p);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    vm = new PageVm
                    {
                        PageName = r.IsDBNull(0) ? "" : r.GetString(0),
                        PageContent = r.IsDBNull(1) ? "" : r.GetString(1),
                        CoverImagePath = r.IsDBNull(2) ? null : r.GetString(2),
                        MetaTitle = r.IsDBNull(3) ? null : r.GetString(3),
                        MetaDescription = r.IsDBNull(4) ? null : r.GetString(4)
                    };
                }
            }
            if (vm == null) return NotFound();
            return View("View", vm);
        }
    }
}
