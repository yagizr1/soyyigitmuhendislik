using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.ExtensionsMethod;

namespace GioNextB2C.Web.Sevices
{
    public class BasketSessionService : IBasketSessionService
    {
        private IHttpContextAccessor _httpContextAccessor;
        private IProductService _productService;
        private IProductImagesService _productImagesService;

        public BasketSessionService(IHttpContextAccessor httpContextAccessor, IProductService productService, IProductImagesService productImagesService)
        {
            _httpContextAccessor = httpContextAccessor;
            _productService = productService;
            _productImagesService = productImagesService;
        }

        public Basket GetBasket()
        {
            Basket basketToCheck = _httpContextAccessor.HttpContext.Session.GetObject<Basket>(key: "basket");

            if (basketToCheck == null)
            {
                _httpContextAccessor.HttpContext.Session.SetObject("basket", new Basket());
                basketToCheck = _httpContextAccessor.HttpContext.Session.GetObject<Basket>("basket");
            }
            if (basketToCheck != null)
            {
                if (basketToCheck.Basketlines.Any())
                {
                    foreach (var item in basketToCheck.Basketlines)
                    {
                        item.ProductsBasket.ProductImages = _productImagesService.GetByStockCode(item.ProductsBasket.stokKodu);
                    }
                }
            }

            return basketToCheck;
        }

        public void SetBasket(Basket basket)
        {
            _httpContextAccessor.HttpContext.Session.SetObject("basket", basket);
        }
    }
}
