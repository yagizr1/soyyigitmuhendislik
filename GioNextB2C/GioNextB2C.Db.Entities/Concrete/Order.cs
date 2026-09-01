using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Order : IEntity
    {
        [Key]
        public int OrderId { get; set; }
        public int OrderHId { get; set; }
        public string OrderNumber { get; set; }
        public int UserID { get; set; }
        public int ProductID { get; set; }
        public decimal Quantiy { get; set; }
        public int Status { get; set; }
        public int PaymentType { get; set; }
        public decimal Price { get; set; }
        public DateTime AddedDate { get; set; }
        public int? Bank { get; set; }
        public decimal Kargo { get; set; }
        public decimal EkBedel { get; set; }
        public string Ip { get; set; }

        /// <summary>Sipariş anında seçili olan ürün varyantı (beden/numara/renk).</summary>
        public int? ProductVariantId { get; set; }

        /// <summary>Sipariş anındaki varyant özeti (örn. "Beden: M · Renk: Mavi"). Varyant sonradan silinse de kalır.</summary>
        public string VariantSummary { get; set; }
    }
}
