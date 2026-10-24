using GioNextB2C.Core.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Products : IEntity, GioAnaWeb.Core.Catalog.IChannelVisible
    {
        [NotMapped]
        public List<ProductImages> ProductImages { get; set; }

        /// <summary>Faz C — Bu ürünün varsayılan varyant tipi: Furniture | Apparel | Footwear | Other</summary>
        public string DefaultVariantKind { get; set; } = "Furniture";

        public int ID { get; set; }
        public string stokKodu { get; set; }
        public string stokKoduEn { get; set; }
        public string stokAciklamasi { get; set; }
        public string stokAciklamasiEn { get; set; }
        public string stokAciklamasiAr { get; set; }
        public string stokAciklamasiDe { get; set; }
        public string stokAciklamasiFr { get; set; }
        public string stokAciklamasiRu { get; set; }
        public string stokAciklamasiEs { get; set; }
        public string stokAciklamasiIt { get; set; }
        public string olcuBirimi1 { get; set; }
        public string olcuBirimi2 { get; set; }
        public string carpan { get; set; }
        public decimal satisFiyati1 { get; set; }
        public decimal satisFiyati2 { get; set; }
        public decimal satisIskonto { get; set; }
        public string dovizKodu { get; set; }
        public decimal dovizSatisFiyati1 { get; set; }
        public decimal dovizSatisFiyati2 { get; set; }
        public string barkod1 { get; set; }
        public string gmno { get; set; }
        public string marka { get; set; }
        public string markaEn { get; set; }
        public string grup { get; set; }
        public string urunCinsi { get; set; }
        public string grup2 { get; set; }
        public string grup3 { get; set; }
        public string grup4 { get; set; }
        [NotMapped]
        public int ResimVar { get; set; }
        [JsonIgnore]
        public string resim { get; set; }

        /// <summary>GioWeb (kurumsal site) ürün görselini bu kolona yazar. Paylaşılan
        /// <c>products</c> tablosunun parçası; kategorideki ImageUrl ile aynı rol.</summary>
        [JsonIgnore]
        public string ImageUrl { get; set; }

        /// <summary>
        /// Görüntülemede kullanılacak ürün görseli. Veritabanı GioWeb ile paylaşıldığında
        /// görsel iki kolondan birinde olabilir: B2C panelinden yüklenen <c>resim</c>'e,
        /// GioWeb panelinden yüklenen <c>ImageUrl</c>'e gider. B2C'nin kendi yüklemesi
        /// önceliklidir; yoksa GioWeb'inkine düşer. Category.ImagePath ile aynı desen.
        /// </summary>
        [NotMapped]
        public string ImagePath => GioAnaWeb.Core.Media.MediaPath.FirstUsable(resim, ImageUrl);

        [NotMapped]
        public string resimBase64 { get; set; }
        [NotMapped]
        public string resimBase64Trendyol { get; set; }
        public DateTime recdate { get; set; }
        public DateTime? mrecdate { get; set; }
        public int? satisYap { get; set; }
        /// <summary>Mağazada (B2C vitrini) görünsün mü. Kanal bayrağı — 32 sorguda filtre.</summary>
        public bool B2C { get; set; }

        /// <summary>
        /// Kurumsal sitede (GioWeb) görünsün mü. Veritabanı paylaşıldığında devreye girer;
        /// B2C'den eklenen ürünler varsayılan olarak kurumsal siteye çıkmaz.
        /// </summary>
        public bool ShowOnWeb { get; set; }

        /// <summary>
        /// Kurumsal sitenin (GioWeb) marka bağı — paylaşılan <c>brands</c> tablosuna
        /// işaret eder. Yazan taraf GioWeb paneli; mağaza yalnız OKUR: markası pasife
        /// alınmış ürün mağazada da görünmesin diye
        /// (bkz. <c>Helpers/ProductVisibility.cs</c>).
        ///
        /// Mağazanın kendi <see cref="marka"/> alanıyla karıştırılmamalı — o, ERP'den
        /// gelen serbest metin ve bu kolonla hiçbir bağı yok.
        /// Nullable: markası olmayan ürün kuraldan etkilenmez.
        /// </summary>
        public int? BrandId { get; set; }

        public int? Vitrinurun { get; set; }
        public decimal B2Csatisfiyati { get; set; }
        public decimal StokBakiye { get; set; }
        public int? B2Ceklendi { get; set; }
        public int? B2Cguncellenecek { get; set; }
        public int? AnaID { get; set; }
        public int? KategoriID { get; set; }
        public string KategoriAdi { get; set; }
        public string KategoriAdiEn { get; set; }
        public int? AnaID2 { get; set; }
        public int? KategoriID2 { get; set; }
        public string KategoriAdi2 { get; set; }
        public string KategoriAdi2En { get; set; }
        public int? AnaID3 { get; set; }
        public int? KategoriID3 { get; set; }
        public string KategoriAdi3 { get; set; }
        public string KategoriAdi3En { get; set; }
        public int? AnaID4 { get; set; }
        public int? KategoriID4 { get; set; }
        public string KategoriAdi4 { get; set; }
        public string StokAciklamaB2C { get; set; }
        public string StokAciklamaB2CEn { get; set; }
        public string StokAciklamaB2CAr { get; set; }
        public string StokAciklamaB2CDe { get; set; }
        public string StokAciklamaB2CFr { get; set; }
        public string StokAciklamaB2CRu { get; set; }
        public string StokAciklamaB2CEs { get; set; }
        public string StokAciklamaB2CIt { get; set; }
        public string Aciklama { get; set; }
        public string uuid { get; set; }
        public decimal? SatisKDV { get; set; }
        public int? B2CMaxMiktar { get; set; }

        public string Slug { get; set; }
        public string MetaTitle { get; set; }
        public string MetaDescription { get; set; }
        public bool IsFeatured { get; set; }
        public string GalleryThumbnailPath { get; set; }

        // Puan kazanım oranı (%). NULL ise Kategori > Global hiyerarşisinden çekilir
        public decimal? PuanOrani { get; set; }
    }
}
