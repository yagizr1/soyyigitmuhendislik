using System;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GioNextB2C.Web.Authorize
{
    /// <summary>
    /// Faz 6 — Admin koruması. Mevcut Session.GetString("role") = "1" pattern'iyle uyumlu;
    /// ek olarak yeni RoleId FK'i de kontrol eder. Yetkisiz erişim → /account/login.
    /// </summary>
    public class AdminAuthorize : Attribute, IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var session = context.HttpContext.Session;
            var role = session.GetString("role");

            // Mevcut sistemle geriye uyumlu: UserRole == 1 ise admin
            if (role == "1") return;

            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }

    /// <summary>
    /// Faz 6 — Belirli rol(ler) için. Örn: [RoleAuthorize("Admin")] veya [RoleAuthorize("Admin","Manager")].
    /// Role.Name (Admin/Manager/Editor/Customer) ile eşleşir.
    /// </summary>
    public class RoleAuthorize : Attribute, IAuthorizationFilter
    {
        private readonly string[] _allowedRoles;
        public RoleAuthorize(params string[] roles) { _allowedRoles = roles ?? Array.Empty<string>(); }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var session = context.HttpContext.Session;
            var roleIdStr = session.GetString("roleId");
            var legacyRole = session.GetString("role");

            // Geriye uyumlu kısayol: legacy role=1 ⇒ Admin sayılır
            if (legacyRole == "1" && _allowedRoles.Contains("Admin")) return;

            if (int.TryParse(roleIdStr, out var roleId))
            {
                using var db = new NatraDbContext();
                var roleName = db.Role.Where(r => r.RoleId == roleId).Select(r => r.Name).FirstOrDefault();
                if (!string.IsNullOrEmpty(roleName) && _allowedRoles.Contains(roleName)) return;
            }

            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }

    /// <summary>
    /// Faz 6 — Granular permission (örn: "blog.edit", "products.delete").
    /// Permission.Code'unu RolePermission ↔ User.RoleId üzerinden kontrol eder.
    /// </summary>
    public class PermissionAuthorize : Attribute, IAuthorizationFilter
    {
        private readonly string _permission;
        public PermissionAuthorize(string permission) { _permission = permission; }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var session = context.HttpContext.Session;
            var legacyRole = session.GetString("role");
            // Admin (legacy=1) tüm yetkilere sahip
            if (legacyRole == "1") return;

            var roleIdStr = session.GetString("roleId");
            if (!int.TryParse(roleIdStr, out var roleId))
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            using var db = new NatraDbContext();
            var hasPermission = (from rp in db.RolePermission
                                 join p in db.Permission on rp.PermissionId equals p.PermissionId
                                 where rp.RoleId == roleId && p.Code == _permission
                                 select p.PermissionId).Any();
            if (hasPermission) return;

            context.Result = new ForbidResult();
        }
    }
}
