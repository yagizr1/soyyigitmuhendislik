using System;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Faz 5 — Ürün yorumu (rating + body) ekleme/listeleme. Onay admin'de yapılır.
    /// </summary>
    public class ProductReviewController : Controller
    {
        private readonly NatraDbContext _db;
        private readonly INotificationDispatcher _notify;
        public ProductReviewController(NatraDbContext db, INotificationDispatcher notify) { _db = db; _notify = notify; }

        private int? CurrentUserId()
        {
            var v = HttpContext.Session.GetString("userid");
            return int.TryParse(v, out var id) ? id : (int?)null;
        }

        [HttpPost]
        [Route("productreview/add")]
        public IActionResult Add(int productId, byte rating, string title, string body)
        {
            var uid = CurrentUserId();
            if (uid == null) return Json(new { success = false, requireLogin = true, message = "Yorum yapmak için giriş yapmalısınız." });
            if (rating < 1 || rating > 5) return Json(new { success = false, message = "Puan 1-5 arası olmalı." });
            if (string.IsNullOrWhiteSpace(body)) return Json(new { success = false, message = "Yorum boş olamaz." });

            var review = new ProductReview
            {
                ProductId = productId,
                UserId = uid.Value,
                Rating = rating,
                Title = title?.Length > 200 ? title.Substring(0, 200) : title,
                Body = body,
                IsApproved = false,
                CreatedDate = DateTime.Now
            };
            _db.ProductReview.Add(review);
            _db.SaveChanges();

            try { _notify.NotifyAsync("PendingReview", "Yeni yorum onay bekliyor", $"Ürün #{productId} için {rating}★ yorum geldi.", "/manager/dynamic", "info").Wait(); } catch { }

            return Json(new { success = true, message = "Yorumunuz alındı, onay sonrası yayınlanacak." });
        }

        [Route("productreview/list")]
        public IActionResult List(int productId)
        {
            var reviews = _db.ProductReview
                .Where(r => r.ProductId == productId && r.IsApproved)
                .OrderByDescending(r => r.CreatedDate)
                .Select(r => new {
                    r.ReviewId, r.Rating, r.Title, r.Body, r.AdminReply,
                    Date = r.CreatedDate.ToString("dd.MM.yyyy")
                })
                .ToList();
            var avg = reviews.Any() ? reviews.Average(r => (double)r.Rating) : 0;
            return Json(new { reviews, average = Math.Round(avg, 1), count = reviews.Count });
        }
    }
}
