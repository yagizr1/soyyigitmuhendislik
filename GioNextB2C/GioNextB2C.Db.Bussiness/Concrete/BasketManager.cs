using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Abstract;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Concrete
{
    public class BasketManager : IBasketService
    {
        /// <summary>
        /// For session
        /// </summary>
        public BasketManager()
        {

        }

        #region session islemleri

        void IBasketService.AzaltToBasket(Basket basket, Products products, decimal quantity)
        {
            BasketLine basketline = basket.Basketlines.FirstOrDefault(c => c.ProductsBasket.ID == products.ID);
            var ekle = quantity;
            if (basketline != null)
            {
                decimal yeni = basketline.Quantity - ekle;
                basketline.Quantity = yeni;
                return;
            }

            basket.Basketlines.Add(new BasketLine { ProductsBasket = products, Quantity = quantity });
        }

        void IBasketService.AddToBasket(Basket basket, Products products, decimal quantity)
        {
            // Variant'sız satırlar (ProductVariantId == null) tek satırda birikir
            BasketLine basketline = basket.Basketlines.FirstOrDefault(c => c.ProductsBasket.ID == products.ID && c.ProductVariantId == null);
            if (basketline != null)
            {
                basketline.Quantity += quantity;
                return;
            }
            basket.Basketlines.Add(new BasketLine { ProductsBasket = products, Quantity = quantity });
        }

        void IBasketService.AddToBasketWithVariant(Basket basket, Products products, decimal quantity, int? variantId, string variantSummary, decimal? variantUnitPrice)
        {
            // Aynı ürün + aynı varyant kombinasyonu varsa miktarı artır
            BasketLine basketline = basket.Basketlines.FirstOrDefault(c => c.ProductsBasket.ID == products.ID && c.ProductVariantId == variantId);
            if (basketline != null)
            {
                basketline.Quantity += quantity;
                return;
            }
            // Varyantın özel fiyatı varsa Products kopyasına yansıt (session-only override)
            if (variantId.HasValue && variantUnitPrice.HasValue && variantUnitPrice.Value > 0 && variantUnitPrice.Value != products.B2Csatisfiyati)
            {
                products.B2Csatisfiyati = variantUnitPrice.Value;
            }
            basket.Basketlines.Add(new BasketLine
            {
                ProductsBasket = products,
                Quantity = quantity,
                ProductVariantId = variantId,
                VariantSummary = variantSummary
            });
        }

        List<BasketLine> IBasketService.BasketList(Basket basket)
        {
            return basket.Basketlines;
        }

        void IBasketService.DeleteToBasket(Basket basket, int productId)
        {
            basket.Basketlines.Remove(basket.Basketlines.FirstOrDefault(c => c.ProductsBasket.ID == productId));
        }

        void IBasketService.DeleteVariantLine(Basket basket, int productId, int? variantId)
        {
            var line = basket.Basketlines.FirstOrDefault(c => c.ProductsBasket.ID == productId && c.ProductVariantId == variantId);
            if (line != null) basket.Basketlines.Remove(line);
        }

        void IBasketService.BosaltToBasket(Basket basket)
        {
            var mv = basket.Basketlines.ToList();
            foreach (var sil in mv)
            {
                basket.Basketlines.Remove(basket.Basketlines.FirstOrDefault(x => x.ProductsBasket.ID == sil.ProductsBasket.ID));
            }
        }

        #endregion session islemleri
    }
}
