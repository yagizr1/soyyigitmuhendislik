using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Category : IEntity, GioAnaWeb.Core.Catalog.IChannelVisible
    {
        public int ID { get; set; }
        public string Pr_name { get; set; }
        // Çoklu dil — DB'ye Startup EnsureColumn ile eklenir
        public string Pr_nameEn { get; set; }
        public string Pr_nameAr { get; set; }
        public string Pr_nameDe { get; set; }
        public string Pr_nameFr { get; set; }
        public string Pr_nameRu { get; set; }
        public string Pr_nameEs { get; set; }
        public string Pr_nameIt { get; set; }
        public int? Pr_parent { get; set; }
        public int? Pr_id { get; set; }
        public int? Pr_view { get; set; }
        public int? Tipi { get; set; }
        public int? Seviye { get; set; }
        public int? n11ID { get; set; }
        public string n11CatTree { get; set; }
        public int? Sira { get; set; }
        public string BannerPath { get; set; }
        [NotMapped]
        public IFormFile BannerPathFile { get; set; }

        /// <summary>GioWeb (kurumsal site) kategori görselini bu kolona yazar.</summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// Görüntülemede kullanılacak kategori görseli. Veritabanı GioWeb ile
        /// paylaşıldığında resim iki kolondan birinde olabilir: B2C panelinden
        /// yüklenen BannerPath'e, GioWeb panelinden yüklenen ImageUrl'e gider.
        /// B2C'nin kendi yüklemesi önceliklidir; yoksa GioWeb'inkine düşer.
        /// Böylece kopyalama/senkron gerekmez, tek kaynak korunur.
        /// </summary>
        [NotMapped]
        public string ImagePath =>
            !string.IsNullOrWhiteSpace(BannerPath) ? BannerPath : ImageUrl;

        // Puan kazanım oranı (%). NULL ise üst hiyerarşi devreye girer (Ürün > Kategori > Global)
        public decimal? PuanOrani { get; set; }

        /// <summary>
        /// Kanal bayrakları — veritabanı GioWeb (kurumsal site) ile paylaşıldığında
        /// hangi kategorinin nerede görüneceğini belirler. B2C'den açılan kategoriler
        /// varsayılan olarak mağazada görünür, kurumsal sitede görünmez.
        /// </summary>
        public bool ShowOnB2C { get; set; } = true;
        public bool ShowOnWeb { get; set; }
    }
}
