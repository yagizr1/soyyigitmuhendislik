using System;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Authorize;
using GioNextB2C.Web.Sevices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GioNextB2C.Web.Controllers
{
    /// <summary>
    /// Admin puan yönetimi API endpoint'leri — bakiyeler, manuel işlem, talepler, katalog.
    /// </summary>
    [AdminAuthorize]
    public class AdminRewardsController : Controller
    {
        private readonly IPuanService _puanService;

        public AdminRewardsController(IPuanService puanService)
        {
            _puanService = puanService;
        }

        private string CurrentAdmin()
        {
            return HttpContext.Session.GetString("username") ?? "admin";
        }

        [Route("admin/rewards/bakiyeler")]
        public IActionResult Bakiyeler(string q = null)
        {
            using var db = new NatraDbContext();
            var users = db.User.AsQueryable();
            if (!string.IsNullOrWhiteSpace(q))
                users = users.Where(u => u.UserName.Contains(q) || u.UserEmail.Contains(q));

            var rows = users.OrderByDescending(u => u.PuanBakiyesi)
                            .Take(200)
                            .Select(u => new
                            {
                                id = u.ID,
                                userName = u.UserName,
                                email = u.UserEmail,
                                phone = u.UserPhone,
                                bakiye = u.PuanBakiyesi,
                                sonGuncelleme = u.LastPuanUpdate
                            })
                            .ToList();
            return Json(new { rows });
        }

        [Route("admin/rewards/hareketler")]
        public IActionResult Hareketler(int userId)
        {
            var list = _puanService.GetHareketler(userId, 200);
            return Json(new { rows = list });
        }

        [HttpPost]
        [Route("admin/rewards/hareket-ekle")]
        public async Task<IActionResult> HareketEkle(int userId, string tip, decimal puan, string aciklama)
        {
            var r = await _puanService.HareketEkle(userId, tip ?? "duzeltme", puan, aciklama, null, CurrentAdmin());
            return Json(new { success = r.ok, message = r.msg });
        }

        [Route("admin/rewards/katalog-list")]
        public IActionResult KatalogList()
        {
            var list = _puanService.GetKatalog(false);
            return Json(new { rows = list });
        }

        [HttpPost]
        [Route("admin/rewards/katalog-save")]
        public IActionResult KatalogSave(int id, string ad, string aciklama, decimal puanFiyati,
                                          string resimUrl, int? stok, byte aktif, int sira)
        {
            using var db = new NatraDbContext();
            PuanKatalog k;
            if (id > 0)
            {
                k = db.PuanKatalog.FirstOrDefault(x => x.Id == id);
                if (k == null) return Json(new { success = false, message = "Bulunamadı" });
            }
            else
            {
                k = new PuanKatalog { CreatedDate = DateTime.Now };
                db.PuanKatalog.Add(k);
            }
            k.Ad = ad;
            k.Aciklama = aciklama;
            k.PuanFiyati = puanFiyati;
            k.ResimUrl = resimUrl;
            k.Stok = stok;
            k.Aktif = aktif;
            k.Sira = sira;
            db.SaveChanges();
            return Json(new { success = true, id = k.Id });
        }

        [HttpPost]
        [Route("admin/rewards/katalog-delete")]
        public IActionResult KatalogDelete(int id)
        {
            using var db = new NatraDbContext();
            var k = db.PuanKatalog.FirstOrDefault(x => x.Id == id);
            if (k == null) return Json(new { success = false });
            db.PuanKatalog.Remove(k);
            db.SaveChanges();
            return Json(new { success = true });
        }

        [Route("admin/rewards/talepler")]
        public IActionResult Talepler(string durum = null)
        {
            using var db = new NatraDbContext();
            var q = db.PuanKatalogTalep.AsQueryable();
            if (!string.IsNullOrWhiteSpace(durum)) q = q.Where(t => t.Durum == durum);
            var rows = q.OrderByDescending(t => t.Tarih).Take(200)
                .Select(t => new
                {
                    id = t.Id,
                    userId = t.UserId,
                    userName = db.User.Where(u => u.ID == t.UserId).Select(u => u.UserName).FirstOrDefault(),
                    urunAd = t.UrunAd,
                    puanFiyati = t.PuanFiyati,
                    durum = t.Durum,
                    tarih = t.Tarih,
                    onayTarihi = t.OnayTarihi,
                    onayUser = t.OnayUser
                }).ToList();
            return Json(new { rows });
        }

        [HttpPost]
        [Route("admin/rewards/talep-durum")]
        public async Task<IActionResult> TalepDurum(int talepId, string durum)
        {
            var r = await _puanService.TalepDurumGuncelle(talepId, durum, CurrentAdmin());
            return Json(new { success = r.ok, message = r.msg });
        }
    }
}
