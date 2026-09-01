using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace GioNextB2C.Web.Sevices
{
    public class PuanService : IPuanService
    {
        public decimal GetBakiye(int userId)
        {
            using var db = new NatraDbContext();
            return db.PuanHareket.Where(h => h.UserId == userId).Sum(h => (decimal?)h.Puan) ?? 0m;
        }

        public List<PuanHareket> GetHareketler(int userId, int limit = 100)
        {
            using var db = new NatraDbContext();
            return db.PuanHareket
                .Where(h => h.UserId == userId)
                .OrderByDescending(h => h.CreatedDate)
                .Take(limit)
                .ToList();
        }

        public (decimal kazanilan, decimal harcanan) GetOzet(int userId)
        {
            using var db = new NatraDbContext();
            var list = db.PuanHareket.Where(h => h.UserId == userId).Select(h => h.Puan).ToList();
            var kazanilan = list.Where(p => p > 0).Sum();
            var harcanan = -list.Where(p => p < 0).Sum();
            return (kazanilan, harcanan);
        }

        public async Task<decimal> SiparistenPuanKazandir(int orderHId)
        {
            using var db = new NatraDbContext();
            var settings = db.Settings.FirstOrDefault();
            if (settings == null || settings.PuanAktif != 1) return 0m;

            var orderH = db.OrderH.FirstOrDefault(o => o.Id == orderHId);
            if (orderH == null) return 0m;

            var orderLines = db.Order.Where(o => o.OrderHId == orderHId).ToList();
            if (!orderLines.Any()) return 0m;

            var userId = orderLines.First().UserID;
            if (userId <= 0) return 0m;

            var existing = db.PuanHareket.FirstOrDefault(h =>
                h.UserId == userId && h.Tip == "kazanim" && h.KaynakEvrak == orderHId.ToString());
            if (existing != null) return 0m;

            var globalOran = settings.PuanGlobalOrani;
            var tlDegeri = settings.PuanTlDegeri > 0 ? settings.PuanTlDegeri : 1m;

            decimal toplamPuan = 0m;
            foreach (var line in orderLines)
            {
                var product = db.Products.FirstOrDefault(p => p.ID == line.ProductID);
                decimal? oran = product?.PuanOrani;
                if (oran == null && product?.KategoriID != null)
                {
                    var category = db.Categories.FirstOrDefault(c => c.ID == product.KategoriID.Value);
                    oran = category?.PuanOrani;
                }
                if (oran == null) oran = globalOran;
                if (oran <= 0) continue;

                var lineTotal = line.Price * line.Quantiy;
                var puan = Math.Round(lineTotal * (oran.Value / 100m) / tlDegeri, 2);
                toplamPuan += puan;
            }

            if (toplamPuan <= 0) return 0m;

            db.PuanHareket.Add(new PuanHareket
            {
                UserId = userId,
                Tip = "kazanim",
                Puan = toplamPuan,
                Aciklama = $"Sipariş #{orderH.OrderNumber ?? orderHId.ToString()} kazanım",
                KaynakEvrak = orderHId.ToString(),
                AdminUser = null,
                CreatedDate = DateTime.Now
            });

            var user = db.User.FirstOrDefault(u => u.ID == userId);
            if (user != null)
            {
                user.PuanBakiyesi = (user.PuanBakiyesi) + toplamPuan;
                user.LastPuanUpdate = DateTime.Now;
            }

            await db.SaveChangesAsync();
            return toplamPuan;
        }

        public async Task<(bool ok, string msg)> HareketEkle(
            int userId, string tip, decimal puan,
            string aciklama, string kaynakEvrak, string adminUser)
        {
            if (userId <= 0) return (false, "Kullanıcı geçersiz");
            if (string.IsNullOrWhiteSpace(tip)) return (false, "Tip boş olamaz");
            if (puan == 0) return (false, "Puan 0 olamaz");

            using var db = new NatraDbContext();

            if (puan < 0)
            {
                var bakiye = db.PuanHareket.Where(h => h.UserId == userId).Sum(h => (decimal?)h.Puan) ?? 0m;
                if (bakiye + puan < 0) return (false, $"Yetersiz bakiye (mevcut {bakiye:N2})");
            }

            db.PuanHareket.Add(new PuanHareket
            {
                UserId = userId,
                Tip = tip,
                Puan = puan,
                Aciklama = aciklama,
                KaynakEvrak = kaynakEvrak,
                AdminUser = adminUser,
                CreatedDate = DateTime.Now
            });

            var user = db.User.FirstOrDefault(u => u.ID == userId);
            if (user != null)
            {
                user.PuanBakiyesi = user.PuanBakiyesi + puan;
                user.LastPuanUpdate = DateTime.Now;
            }

            await db.SaveChangesAsync();
            return (true, "OK");
        }

        public async Task<(bool ok, string msg)> SepetPuanKullan(
            int userId, decimal puanMiktar, decimal sepetTutar, string orderEvrak)
        {
            if (puanMiktar <= 0) return (false, "Geçersiz puan miktarı");

            using var db = new NatraDbContext();
            var settings = db.Settings.FirstOrDefault();
            if (settings == null || settings.PuanAktif != 1) return (false, "Puan sistemi pasif");

            var bakiye = db.PuanHareket.Where(h => h.UserId == userId).Sum(h => (decimal?)h.Puan) ?? 0m;
            if (puanMiktar > bakiye) return (false, $"Yetersiz bakiye ({bakiye:N2})");
            if (settings.PuanMinKullanim > 0 && puanMiktar < settings.PuanMinKullanim)
                return (false, $"Minimum {settings.PuanMinKullanim} puan kullanılabilir");

            var tlDegeri = settings.PuanTlDegeri > 0 ? settings.PuanTlDegeri : 1m;
            var indirimTutar = puanMiktar * tlDegeri;
            var maxIndirim = sepetTutar * (settings.PuanMaxKullanimYuzde / 100m);
            if (indirimTutar > maxIndirim)
                return (false, $"Sepetin en fazla %{settings.PuanMaxKullanimYuzde}'i puanla ödenebilir");

            return await HareketEkle(userId, "harcama-sepet", -puanMiktar,
                $"Sepet indirimi (Sipariş {orderEvrak})", orderEvrak, null);
        }

        public async Task<(bool ok, string msg)> SepetPuanIade(int userId, string orderEvrak)
        {
            using var db = new NatraDbContext();
            var harcama = db.PuanHareket.FirstOrDefault(h =>
                h.UserId == userId && h.Tip == "harcama-sepet" && h.KaynakEvrak == orderEvrak);
            if (harcama == null) return (false, "İlgili hareket bulunamadı");

            return await HareketEkle(userId, "iade", -harcama.Puan,
                $"Sepet iadesi (Sipariş {orderEvrak})", $"iade-{orderEvrak}", null);
        }

        public List<PuanKatalog> GetKatalog(bool yalnizAktif = true)
        {
            using var db = new NatraDbContext();
            var q = db.PuanKatalog.AsQueryable();
            if (yalnizAktif) q = q.Where(k => k.Aktif == 1);
            return q.OrderBy(k => k.Sira).ThenBy(k => k.Id).ToList();
        }

        public async Task<(bool ok, string msg)> KatalogTalepOlustur(int userId, int katalogId)
        {
            using var db = new NatraDbContext();
            var katalog = db.PuanKatalog.FirstOrDefault(k => k.Id == katalogId);
            if (katalog == null) return (false, "Ürün bulunamadı");
            if (katalog.Aktif != 1) return (false, "Ürün satışta değil");
            if (katalog.Stok.HasValue && katalog.Stok.Value <= 0) return (false, "Stokta yok");

            var bakiye = db.PuanHareket.Where(h => h.UserId == userId).Sum(h => (decimal?)h.Puan) ?? 0m;
            if (bakiye < katalog.PuanFiyati) return (false, $"Yetersiz bakiye ({bakiye:N2})");

            var user = db.User.FirstOrDefault(u => u.ID == userId);
            if (user == null) return (false, "Kullanıcı bulunamadı");

            var talep = new PuanKatalogTalep
            {
                UserId = userId,
                KatalogId = katalogId,
                UrunAd = katalog.Ad,
                PuanFiyati = katalog.PuanFiyati,
                Durum = "beklemede",
                Tarih = DateTime.Now
            };
            db.PuanKatalogTalep.Add(talep);

            db.PuanHareket.Add(new PuanHareket
            {
                UserId = userId,
                Tip = "harcama-katalog",
                Puan = -katalog.PuanFiyati,
                Aciklama = $"Puan Dükkanı: {katalog.Ad}",
                KaynakEvrak = $"talep-pending",
                CreatedDate = DateTime.Now
            });

            user.PuanBakiyesi -= katalog.PuanFiyati;
            user.LastPuanUpdate = DateTime.Now;

            if (katalog.Stok.HasValue) katalog.Stok = katalog.Stok.Value - 1;

            await db.SaveChangesAsync();

            // Talep ID şimdi belli, KaynakEvrak'ı güncelle
            var hareket = db.PuanHareket
                .Where(h => h.UserId == userId && h.Tip == "harcama-katalog" && h.KaynakEvrak == "talep-pending")
                .OrderByDescending(h => h.Id)
                .FirstOrDefault();
            if (hareket != null)
            {
                hareket.KaynakEvrak = talep.Id.ToString();
                await db.SaveChangesAsync();
            }

            return (true, "Talep oluşturuldu");
        }

        public List<PuanKatalogTalep> GetTalepler(string durum = null)
        {
            using var db = new NatraDbContext();
            var q = db.PuanKatalogTalep.AsQueryable();
            if (!string.IsNullOrWhiteSpace(durum)) q = q.Where(t => t.Durum == durum);
            return q.OrderByDescending(t => t.Tarih).ToList();
        }

        public async Task<(bool ok, string msg)> TalepDurumGuncelle(int talepId, string yeniDurum, string adminUser)
        {
            using var db = new NatraDbContext();
            var talep = db.PuanKatalogTalep.FirstOrDefault(t => t.Id == talepId);
            if (talep == null) return (false, "Talep bulunamadı");

            var oldDurum = talep.Durum;
            talep.Durum = yeniDurum;
            talep.OnayTarihi = DateTime.Now;
            talep.OnayUser = adminUser;

            if (yeniDurum == "iptal" && oldDurum != "iptal")
            {
                db.PuanHareket.Add(new PuanHareket
                {
                    UserId = talep.UserId,
                    Tip = "iade",
                    Puan = talep.PuanFiyati,
                    Aciklama = $"Katalog talep iptal iade: {talep.UrunAd}",
                    KaynakEvrak = $"iade-talep-{talepId}",
                    AdminUser = adminUser,
                    CreatedDate = DateTime.Now
                });

                var user = db.User.FirstOrDefault(u => u.ID == talep.UserId);
                if (user != null)
                {
                    user.PuanBakiyesi += talep.PuanFiyati;
                    user.LastPuanUpdate = DateTime.Now;
                }

                var katalog = db.PuanKatalog.FirstOrDefault(k => k.Id == talep.KatalogId);
                if (katalog != null && katalog.Stok.HasValue)
                    katalog.Stok = katalog.Stok.Value + 1;
            }

            await db.SaveChangesAsync();
            return (true, "OK");
        }
    }
}
