using System;
using System.Collections.Generic;
using System.Linq;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;

using GioNextB2C.Web.Helpers;

namespace GioNextB2C.Web.ViewComponents
{
    /// <summary>
    /// Frues home hero — variant 1-5 farklı düzenler (Classic, Discount, Dual, FullBleed, Grid).
    /// Banner tablosundan BannerType=1 (homepage slider) verisini render eder.
    /// </summary>
    public class FruesHomeHeroViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int variant = 1)
        {
            using var db = new NatraDbContext();
            List<Banner> sliders;
            try
            {
                sliders = Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AsNoTracking(db.Banner).Where(b => b.BannerType == 1
                        // Yönetim ekranındaki Aktif/Pasif anahtarı ve tarih aralığı vitrinde
                        // hiç dikkate alınmıyordu: pasife alınan banner sitede görünmeye devam
                        // ediyor, süresi biten kampanya kendiliğinden kalkmıyordu.
                        && b.IsActive
                        && (b.StartDate == null || b.StartDate <= DateTime.Now)
                        && (b.EndDate == null || b.EndDate >= DateTime.Now))
                    // Sıralama yönetim ekranıyla BİREBİR aynı olmalı (BannerGrid: Position ASC, BannerID DESC).
                    // Önceden yalnız BannerID DESC kullanılıyordu: panelde ilk sırada duran banner
                    // sitede sona düşüyor, en son eklenen büyük kart oluyordu.
                    .OrderBy(b => b.Position).ThenByDescending(b => b.BannerID).Take(5)
                    .Select(b => new Banner {
                        BannerID = b.BannerID, BannerTitle = b.BannerTitle, BannerUrl = b.BannerUrl, BannerType = b.BannerType,
                        BannerPath = b.BannerPath, MobileImagePath = b.MobileImagePath, ButtonText = b.ButtonText, IsActive = b.IsActive,
                        StartDate = b.StartDate, EndDate = b.EndDate, ThemeName = b.ThemeName, Position = b.Position
                    }).ToList();
            }
            catch { sliders = new List<Banner>(); }
            // Variant 5 (grid mosaic) için kategoriler — büyük merkez + yan kartlar
            var categories = db.Categories
                .Where(c => c.Pr_parent == 0 || c.Pr_parent == null)
                .OrderBy(c => c.Sira)
                .Take(6)
                .ToList();
            // Her kategorinin "kapak görseli" — BannerPath > ilk ürün resmi (Products.resim veya ProductImages) > ilk ürünün stokKodu ile galeri
            var coverByCatId = new Dictionary<int, string>();
            foreach (var c in categories)
            {
                // ImagePath: BannerPath > GioWeb'in ImageUrl'i (paylaşılan tablo)
                string cover = c.ImagePath;
                // AnaID, categories.ID ile eşleşiyor; Pr_id kolonu tüm kayıtlarda NULL olduğu
                // için buradaki koşul hiç sağlanmıyordu ve kapak görseli aranmıyordu bile.
                if (string.IsNullOrWhiteSpace(cover))
                {
                    var catId = c.ID;
                    var firstProduct = db.Products
                        .BrandActive(db).Where(p => (p.AnaID == catId || p.AnaID2 == catId || p.AnaID3 == catId) && p.B2C == true)
                        .OrderByDescending(p => p.ID)
                        .FirstOrDefault();
                    if (firstProduct != null)
                    {
                        firstProduct.ProductImages = db.ProductImages
                            .Where(i => i.StockCode == firstProduct.stokKodu && i.IsActive)
                            .ToList();
                        cover = GioNextB2C.Web.Helpers.ProductMedia.Find(firstProduct);
                    }
                }
                if (!string.IsNullOrWhiteSpace(cover)) coverByCatId[c.ID] = cover;
            }
            // Frues mosaic için "vurgu kartlar" — admin'den HeroBlock (IsActive=true) ile yönetilir.
            // Kategoriler + HeroBlock'lar birleşip mosaic'i doldurur. Boş yer kalırsa hücre gizlenir.
            var heroBlocks = db.HeroBlock
                .Where(h => h.IsActive)
                .OrderBy(h => h.SortOrder)
                .Take(6)
                .ToList();

            var settings = db.Settings.FirstOrDefault();
            var heroAlign = string.IsNullOrWhiteSpace(settings?.HeroAlign) ? "left" : settings.HeroAlign.ToLowerInvariant();

            var model = new FruesHeroModel
            {
                Variant = variant,
                Sliders = sliders,
                Categories = categories,
                CategoryCovers = coverByCatId,
                Highlights = heroBlocks,
                HeroAlign = heroAlign
            };
            return View(model);
        }
    }

    public class FruesHeroModel
    {
        public int Variant { get; set; }
        public List<Banner> Sliders { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public Dictionary<int, string> CategoryCovers { get; set; } = new();
        public List<HeroBlock> Highlights { get; set; } = new();
        public string HeroAlign { get; set; } = "left";
    }
}
