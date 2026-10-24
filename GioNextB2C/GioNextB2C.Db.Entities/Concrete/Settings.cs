using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Settings : IEntity
    {
        public int id { get; set; }
        public int SettingID { get; set; }
        public string CompanyName { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Keyword { get; set; }
        public string GgUID { get; set; }
        public string Map { get; set; }
        public string Logo { get; set; }
        // Kısa Logo (BrandMark) — sidebar daraltılınca / favicon yedeği. NotMapped: DB'ye yansımıyor (migration sorunu).
        public string LogoSmall { get; set; }
        // Hakkımızda Açıklaması (footer / /hakkimizda) — NotMapped: yine DB'ye yansımıyor.
        public string AboutText { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
        public string Facebook { get; set; }
        public string Twitter { get; set; }
        public string Instagram { get; set; }
        public string WorkTime { get; set; }
        public string ApiKey { get; set; }
        public string SecretKey { get; set; }
        public int? Reservation { get; set; }
        public string SiteAddress { get; set; }
        public string AALimit { get; set; }
        public decimal UcretsizKargo { get; set; }
        public int SayfadaGoster { get; set; }
        public int AnsayfaKatLimit { get; set; }
        public int MenuLimit { get; set; }
        [NotMapped]
        public IFormFile LogoPathFile { get; set; }
        public int TeslimatSaat { get; set; }
        public string Theme { get; set; }
        public string MenuDesign { get; set; }
        public string FacebookDomainVerification { get; set; }
        public string FacebooxPixelScript { get; set; }
        public string FacebooxPixelNonScript { get; set; }
        public bool KartIleOdeme { get; set; }
        public bool HavaleIleOdeme { get; set; }
        public bool KapidaOdeme { get; set; }

        public int? ActiveThemeProfileId { get; set; }
        public int? MobileThemeProfileId { get; set; }
        // Sepet davranışı: "Drawer" (sağdan slide-in) veya "Redirect" (eski - /cart sayfasına git)
        public string CartBehavior { get; set; }
        // Öne Çıkan Ürünler bölümü ayarları (Shopify Frues paritesi)
        public string FeaturedLayout { get; set; }     // "Grid" (4-col) | "Carousel" (owl)
        public bool? ShowFeaturedHeader { get; set; }
        public string FeaturedTitle { get; set; }
        public string FeaturedSubtitle { get; set; }
        public string HeaderLogo2 { get; set; }
        public string FaviconPath { get; set; }
        public string HeroVideoUrl { get; set; }

        // Frues filter sidebar (toggle inline) - Shopify Frues paritesi
        // FilterMode: "Toggle" (inline a/k) | "Always" (sürekli açık) | "Drawer" (overlay)
        public string FilterMode { get; set; }
        public bool? FilterShowCategories { get; set; }
        public bool? FilterShowPrice { get; set; }
        public bool? FilterShowColor { get; set; }
        // Renk filtresi yalnız bu kategori ID'lerinin (CSV) altındaki ürünlerde görünür
        public string FilterColorCategoryIds { get; set; }
        public bool? FilterShowTag { get; set; }
        public bool? FilterShowBrand { get; set; }
        // CSV: "featured,price_asc,price_desc,newest"
        public string FilterSortOptions { get; set; }

        // Frues canlı arama önerisi (search bar input event → JSON fetch → kart dropdown)
        public bool? SearchLiveSuggest { get; set; }
        public int? SearchSuggestLimit { get; set; }

        // Puan (sadakat) sistemi — kazanım Ürün > Kategori > Global hiyerarşili,
        // harcama hem sepette indirim hem gift catalog
        public byte PuanAktif { get; set; }
        public decimal PuanTlDegeri { get; set; } = 1m;
        public decimal PuanGlobalOrani { get; set; }
        public decimal PuanOdemeBonusOrani { get; set; }
        public int PuanMinKullanim { get; set; }
        public int PuanMaxKullanimYuzde { get; set; } = 100;

        // Telegram Bot bildirim sistemi — admin'e operasyon bildirimleri
        public string TelegramBotToken { get; set; }
        public string TelegramChatId { get; set; }
        public bool TelegramNotifyNewOrder { get; set; }
        public bool TelegramNotifyNewCustomer { get; set; }
        public bool TelegramNotifyPayment { get; set; }
        public bool TelegramNotifyOrderShipped { get; set; }
        public bool TelegramNotifyOrderDelivered { get; set; }

        // Firma Bilgileri — GioWeb tarzı 8 dilli multi-lang alanlar.
        // NOT: Bu alanlar şu an [NotMapped] — DB'ye yansıtılmıyor (migration sorunu).
        // Manuel olarak DB'ye eklendikten sonra [NotMapped] kaldırılabilir.
        [NotMapped] public string CompanyShortNameTr { get; set; } [NotMapped] public string CompanyShortNameEn { get; set; }
        [NotMapped] public string CompanyShortNameAr { get; set; } [NotMapped] public string CompanyShortNameDe { get; set; }
        [NotMapped] public string CompanyShortNameFr { get; set; } [NotMapped] public string CompanyShortNameRu { get; set; }
        [NotMapped] public string CompanyShortNameEs { get; set; } [NotMapped] public string CompanyShortNameIt { get; set; }

        [NotMapped] public string CompanyFullNameTr { get; set; } [NotMapped] public string CompanyFullNameEn { get; set; }
        [NotMapped] public string CompanyFullNameAr { get; set; } [NotMapped] public string CompanyFullNameDe { get; set; }
        [NotMapped] public string CompanyFullNameFr { get; set; } [NotMapped] public string CompanyFullNameRu { get; set; }
        [NotMapped] public string CompanyFullNameEs { get; set; } [NotMapped] public string CompanyFullNameIt { get; set; }

        [NotMapped] public string SiteTitleTr { get; set; } [NotMapped] public string SiteTitleEn { get; set; }
        [NotMapped] public string SiteTitleAr { get; set; } [NotMapped] public string SiteTitleDe { get; set; }
        [NotMapped] public string SiteTitleFr { get; set; } [NotMapped] public string SiteTitleRu { get; set; }
        [NotMapped] public string SiteTitleEs { get; set; } [NotMapped] public string SiteTitleIt { get; set; }

        [NotMapped] public string AddressTr { get; set; } [NotMapped] public string AddressEn { get; set; }
        [NotMapped] public string AddressAr { get; set; } [NotMapped] public string AddressDe { get; set; }
        [NotMapped] public string AddressFr { get; set; } [NotMapped] public string AddressRu { get; set; }
        [NotMapped] public string AddressEs { get; set; } [NotMapped] public string AddressIt { get; set; }

        [NotMapped] public string CityTr { get; set; } [NotMapped] public string CityEn { get; set; }
        [NotMapped] public string CityAr { get; set; } [NotMapped] public string CityDe { get; set; }
        [NotMapped] public string CityFr { get; set; } [NotMapped] public string CityRu { get; set; }
        [NotMapped] public string CityEs { get; set; } [NotMapped] public string CityIt { get; set; }

        [NotMapped] public string DistrictTr { get; set; } [NotMapped] public string DistrictEn { get; set; }
        [NotMapped] public string DistrictAr { get; set; } [NotMapped] public string DistrictDe { get; set; }
        [NotMapped] public string DistrictFr { get; set; } [NotMapped] public string DistrictRu { get; set; }
        [NotMapped] public string DistrictEs { get; set; } [NotMapped] public string DistrictIt { get; set; }

        [NotMapped] public string CompanyShortDescriptionTr { get; set; } [NotMapped] public string CompanyShortDescriptionEn { get; set; }
        [NotMapped] public string CompanyShortDescriptionAr { get; set; } [NotMapped] public string CompanyShortDescriptionDe { get; set; }
        [NotMapped] public string CompanyShortDescriptionFr { get; set; } [NotMapped] public string CompanyShortDescriptionRu { get; set; }
        [NotMapped] public string CompanyShortDescriptionEs { get; set; } [NotMapped] public string CompanyShortDescriptionIt { get; set; }

        // Müşteri sipariş durumu e-postaları — otomatik akış
        public bool EmailNotifyOrderReceived { get; set; } = true;
        public bool EmailNotifyOrderPrepared { get; set; } = true;
        public bool EmailNotifyOrderShipped { get; set; } = true;
        public bool EmailNotifyOrderDelivered { get; set; } = true;
        public string EmailTemplateOrderReceived { get; set; }
        public string EmailTemplateOrderPrepared { get; set; }
        public string EmailTemplateOrderShipped { get; set; }
        public string EmailTemplateOrderDelivered { get; set; }

        // Frontend tooltip şablonu: classic | shopify | glass | gradient | outline
        public string TooltipStyle { get; set; }

        /// <summary>
        /// Ürün kartında fareyle üzerine gelince ne olacağı:
        /// zoom (görsel yakınlaşır) | swap (ikinci görsele geçer) | both | none.
        /// Boşsa "both" kabul edilir — mevcut davranış.
        /// </summary>
        public string CardHoverEffect { get; set; }

        // Frues3 Hero hizalama: left | right (varsayılan: left)
        public string HeroAlign { get; set; }

        // Anasayfa "Ücretsiz Kargo / 14 Gün İade / 7/24 Destek / Güvenli Ödeme" özellik bandı
        public bool? FeaturesVisible { get; set; }

        // Frues3 Kategori Showcase — anasayfada gösterilecek kategori sayısı (varsayılan 5)
        public int? CategoryShowcaseCount { get; set; }

        // ---- Ürün kartı köşe rozetleri ----------------------------------------
        // Üç durum, her kartta en fazla biri: indirim varsa İNDİRİM, yoksa fiyatı varsa
        // SATIŞ, o da yoksa "fiyat alınız" rozeti. Renkler boşsa tema token'ına düşer.

        /// <summary>İndirim rozeti görünsün mü. Boş = görünsün.</summary>
        public bool? RibbonDiscountOn { get; set; }
        /// <summary>İndirim rozetinin rengi (#rrggbb). Boş = tema kırmızısı.</summary>
        public string RibbonDiscountColor { get; set; }

        /// <summary>Satış rozeti (fiyatı olan, indirimsiz ürün) görünsün mü. Boş = görünsün.</summary>
        public bool? RibbonSaleOn { get; set; }
        /// <summary>Satış rozetinin rengi (#rrggbb). Boş = tema yeşili.</summary>
        public string RibbonSaleColor { get; set; }

        /// <summary>
        /// Fiyatı olmayan üründe rozet görünsün mü. Boş = GÖRÜNMESİN — bu durum ürünlerin
        /// çoğunu kapsayabildiği için varsayılan kapalı; açmak yöneticinin kararı.
        /// </summary>
        public bool? RibbonRequestOn { get; set; }
        /// <summary>Rozette yazacak metin. Boş = "Fiyat Alınız". Yalnız rozeti etkiler.</summary>
        public string RibbonRequestText { get; set; }
        /// <summary>Fiyat alınız rozetinin rengi (#rrggbb). Boş = koyu gri.</summary>
        public string RibbonRequestColor { get; set; }

        /// <summary>
        /// Üst menüdeki "Ürünler" öğesinin üzerine gelince kategori paneli açılsın mı:
        /// on | off. Boşsa "on" kabul edilir — eski temalarda menü bugüne dek hep açıktı,
        /// ayar girilmemiş kurulumlarda davranış değişmesin.
        /// </summary>
        public string CategoryMegaMenu { get; set; }

        /// <summary>
        /// Ürün detayında "Opsiyonlar ve Modeller" bölümü görünsün mü. Boş = görünsün.
        /// Bölüm zaten yalnız ailesi olan üründe çıkıyor; anahtar tümünü birden kapatmak için.
        /// </summary>
        public bool? ProductOptionsSection { get; set; }

        /// <summary>
        /// Ürün sayfasındaki küçük galeri görsellerinin yeri: bottom | left | right.
        /// Boşsa "bottom" kabul edilir — mevcut davranış.
        /// Dar ekranda (991px altı) seçim ne olursa olsun alta düşer.
        /// Kolon TEXT: Settings satırı 65535 baytlık sınıra dayandığı için VARCHAR eklenemiyor.
        /// </summary>
        public string ProductThumbsPosition { get; set; }

        // ---- Ürün kartı bilgi katmanı ----------------------------------------
        // Kartta ad dışında hiçbir şey görünmüyordu: canlıda listelenen 16 üründen
        // hiçbirinin fiyatı yok ve fiyat satırı 0px yükseklikte boş kalıyordu.
        // Üç anahtar bunun üç parçasını yönetiyor. Hepsi TINYINT(1) — Settings satırı
        // 65535 baytlık sınıra dayandığı için yeni METİN kolonu eklenemiyor.

        /// <summary>
        /// Fiyatı olmayan üründe kartta "Fiyat Alınız" yazsın mı. Boş = YAZSIN.
        /// Bu, "varsayılan bugünkü davranışı korur" kuralının bilinçli istisnası:
        /// eskiden yazı gizliydi (hover ipucunda duruyordu) ama dokunmatik cihazda
        /// hover yok, dolayısıyla müşteri hiçbir sonraki adım görmüyordu. Kullanıcı
        /// yazının görünmesini açıkça istedi.
        /// </summary>
        public bool? CardPriceRequestLabel { get; set; }

        /// <summary>
        /// Kartta indirim yüzdesi (%40 gibi) görünsün mü. Boş = GÖRÜNSÜN.
        /// Hızlı bakış penceresi yüzdeyi zaten gösteriyordu; ızgara göstermediği için
        /// aynı ürün iki yerde farklı okunuyordu — bu bir tutarsızlık düzeltmesi.
        /// </summary>
        public bool? CardDiscountPercent { get; set; }

        /// <summary>
        /// Stoğu tükenmiş üründe kartta "Tükendi" rozeti çıkıp sepete ekleme kapansın mı.
        /// Boş = ÇIKSIN. Ürün detayı bu kuralı zaten uyguluyor; kart uygulamıyordu ve
        /// tükenmiş ürün de sepete eklenebilir görünüyordu.
        /// </summary>
        public bool? CardStockBadge { get; set; }

    }
}
