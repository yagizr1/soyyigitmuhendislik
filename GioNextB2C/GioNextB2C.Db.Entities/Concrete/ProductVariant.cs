using Microsoft.AspNetCore.Http;
using GioNextB2C.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    /// <summary>
    /// Faz 9 — Ürün varyantı (beden/derinlik/yükseklik/renk/fiyat farklılığı).
    /// Bir Products.ID birden fazla ProductVariant'a sahip olabilir.
    /// </summary>
    public class ProductVariant : IEntity
    {
        public int ProductVariantId { get; set; }
        public int ProductId { get; set; }

        /// <summary>Furniture | Apparel | Footwear | Other — sektöre göre form alanları değişir.</summary>
        public string VariantKind { get; set; } = "Furniture";

        // Boyutlar (mobilya/inşaat ürünleri için)
        public string SizeLabel { get; set; }       // "Tek Kişilik", "200x100" vs.
        public decimal? Width { get; set; }
        public decimal? Height { get; set; }
        public decimal? Depth { get; set; }
        public string DimensionUnit { get; set; }   // "cm", "mm", "in"

        /// <summary>Giysi bedeni: XS, S, M, L, XL, XXL, XXXL, 4XL, 5XL</summary>
        public string ApparelSize { get; set; }

        /// <summary>Ayakkabı numarası: 35, 36, 37 ... 50 (decimal — 36.5 gibi yarım numaralar için)</summary>
        public decimal? ShoeSize { get; set; }

        /// <summary>Ayakkabı genişliği: Narrow, Regular, Wide</summary>
        public string ShoeWidth { get; set; }

        /// <summary>Cinsiyet/yaş: Erkek, Kadın, Çocuk, Bebek, Unisex</summary>
        public string Gender { get; set; }

        // Renk
        public int? ColorSwatchId { get; set; }     // FK ColorSwatch (opsiyonel)
        public string ColorLabel { get; set; }      // "Mavi", "Antrasit Gri"

        // Materyal/Doku
        public string Material { get; set; }
        public string Pattern { get; set; }

        // Fiyat farkı (mutlak değil, base ürünün üstüne ek)
        public decimal? PriceDelta { get; set; }
        public decimal? AbsolutePrice { get; set; } // Ana fiyatı override eder

        // Stok
        public decimal StockQuantity { get; set; }
        public string Sku { get; set; }
        public string Barcode { get; set; }

        // Görsel
        public string ImagePath { get; set; }       // Bu varyantın özel resmi
        public string VectorImagePath { get; set; } // SVG/teknik çizim

        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }
        public DateTime CreatedAt { get; set; }

        [NotMapped]
        public IFormFile ImageFile { get; set; }
        [NotMapped]
        public IFormFile VectorImageFile { get; set; }
    }
}
