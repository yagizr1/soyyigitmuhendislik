using System;
using System.Collections.Generic;
using System.Text;
using GioNextB2C.Db.Entities.Concrete;

namespace GioNextB2C.Db.Bussiness.Abstract
{
    public interface IBasketService
    {
        void DeleteToBasket(Basket basket, int productId);

        List<BasketLine> BasketList(Basket basket);

        void AddToBasket(Basket basket, Products products, decimal quantity);

        /// <summary>Faz C — Variant seçimiyle birlikte sepete ekler. Aynı ürün farklı varyantsa ayrı satır olur.</summary>
        void AddToBasketWithVariant(Basket basket, Products products, decimal quantity, int? variantId, string variantSummary, decimal? variantUnitPrice);

        void AzaltToBasket(Basket basket, Products products, decimal quantity);

        void BosaltToBasket(Basket basket);

        /// <summary>Faz C — Variant-aware silme (variantId belirtilirse sadece o satırı siler).</summary>
        void DeleteVariantLine(Basket basket, int productId, int? variantId);
    }
}
