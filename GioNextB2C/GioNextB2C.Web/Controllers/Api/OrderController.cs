using Microsoft.AspNetCore.Mvc;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Models.Api.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Controllers.Api
{
    [Route("api/orders")]
    public class OrderController : Controller
    {
        private IProductService _productService;
        private IUserService _userService;
        private IOrderService _orderService;
        private IOrdersHService _ordersHService;
        private ICityService _cityService;
        private IDistrictService _districtService;

        public OrderController(IProductService productService,
                               IUserService userService,
                               IOrderService orderService,
                               IOrdersHService ordersHService,
                               ICityService cityService,
                               IDistrictService districtService)
        {
            _productService = productService;
            _userService = userService;
            _orderService = orderService;
            _ordersHService = ordersHService;
            _cityService = cityService;
            _districtService = districtService;
        }

        [HttpGet]
        [Route("getOrders")]
        public List<OrderResponseModel> GetOrders()
        {
            List<OrderResponseModel> response = new List<OrderResponseModel>();

            var orderHList = _ordersHService.GetAll(x => x.Status == 1);
            foreach (var orderH in orderHList)
            {
                OrderResponseModel orderResponseModel = new OrderResponseModel();

                var orderDList = _orderService.GetAll(x => x.OrderHId == orderH.Id);
                User user = null;
                if (orderDList.Count() > 0)
                {
                    user = _userService.GetAll(x => x.ID == orderDList.FirstOrDefault().UserID).FirstOrDefault();
                }
                else
                {
                    //olmaması lazım ama
                    continue;
                }

                orderResponseModel.OrderNo = orderH.OrderNumber;
                orderResponseModel.OrderDate = orderH.RecDate;
                orderResponseModel.CustomerId = user.ID;
                orderResponseModel.EMail = user.UserEmail;
                orderResponseModel.TcIdentityNumber = user.TC;
                orderResponseModel.City = _cityService.GetById(user.UserILId ?? 0)?.CityName;
                orderResponseModel.District = _districtService.GetById(user.UserIlceId ?? 0)?.DistrictName;
                orderResponseModel.Address = user.UserAddress;
                orderResponseModel.CustomerNameSurname = user.UserName;

                foreach (var orderD in orderDList)
                {
                    orderResponseModel.PaymentType = orderD.PaymentType;
                    Products product = _productService.GetByID(orderD.ProductID);

                    if (product == null)
                    {
                        product = new Products();
                    }

                    orderResponseModel.OrderLines.Add(new OrderLine
                    {
                        Barcode = product.barkod1,
                        StockCode = product.stokKodu,
                        Quantity = orderD.Quantiy,
                        Price = orderD.Price
                    });
                }

                response.Add(orderResponseModel);
            }

            return response;
        }
    }
}
