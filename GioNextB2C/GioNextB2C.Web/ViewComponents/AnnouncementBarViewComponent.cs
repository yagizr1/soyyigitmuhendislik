using System;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Faz 5 — Top bar / inline duyuru (Announcement.DisplayLocation = 0:TopBar, 2:Inline).
    /// </summary>
    public class AnnouncementBarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int displayLocation = 0)
        {
            using var db = new NatraDbContext();
            var now = DateTime.Now;
            var items = db.Announcement
                .Where(a => a.IsActive && a.DisplayLocation == displayLocation
                    && (a.StartDate == null || a.StartDate <= now)
                    && (a.EndDate == null || a.EndDate >= now))
                .OrderBy(a => a.SortOrder)
                .Take(5)
                .ToList();
            return View(items);
        }
    }
}
