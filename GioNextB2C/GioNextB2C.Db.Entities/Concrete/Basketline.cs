using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class BasketLine : IEntity
    {
        [NotMapped]
        public Products ProductsBasket { get; set; }

        /// <summary>PK</summary>
        public int Id { get; set; }

        /// <summary>ProductId — GioNextB2C.Db.Entities.Concrete.Product.Id</summary>
        public int ProductId { get; set; }

        /// <summary>UserId — GioNextB2C.Db.Entities.Concrete.User.Id</summary>
        public int UserId { get; set; }

        /// <summary>Unique order number</summary>
        public string OrderNumber { get; set; }

        /// <summary>Miktar bilgisi</summary>
        public decimal Quantity { get; set; }

        /// <summary>Ödeme başlatma işleminden dönen iyzico token'ı</summary>
        public string IyzicoToken { get; set; }

        /// <summary>Ödeme yapıldı mı bilgisi</summary>
        public bool IsPayed { get; set; }

        /// <summary>Sanal postan dönen ödeme bilgisi</summary>
        public string PaymentStatus { get; set; }

        /// <summary>Ürün fiyat bilgisi</summary>
        public decimal Price { get; set; }

        /// <summary>Faz C — Seçili ürün varyantı (beden/numara/renk).</summary>
        public int? ProductVariantId { get; set; }

        /// <summary>Faz C — Sepette gösterilecek varyant özeti (örn. "Beden: M · Renk: Mavi").</summary>
        public string VariantSummary { get; set; }

        /// <summary>
        /// CreateDate
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// LastModifyDate
        /// </summary>
        public DateTime? LastModifyDate { get; set; }

        public int? CouponId { get; set; }
        public decimal DiscountAmount { get; set; }
    }
}
