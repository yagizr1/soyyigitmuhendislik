using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using NatraERP.Core.Helper;
using NatraERP.Core.Models.DTO;
using NatraERP.Core.Models.Request;
using NatraERP.Core.Models.Response;
using NatraERP.Core.Repository;
using NatraERP.Db.Entities.Concrete;

namespace NatraERP.Service.Controllers
{
    /// <summary>
    /// Sipariş işlemleri servisi
    /// </summary>
    [Route("api/order")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IConfiguration _configuration = null;
        private readonly Logger _logger = null;
        private readonly MySqlConnection _mySqlConnection = null;

        /// <summary>
        /// cntor
        /// </summary>
        /// <param name="configuration"></param>
        public OrderController(IConfiguration configuration)
        {
            _configuration = configuration;
            _mySqlConnection = ConnectionHelper.GetMySqlConnectionInstance(_configuration, "defaultDatabase");
            _logger = new Logger(_mySqlConnection);
        }

        /// <summary>
        /// Yeni sipariş ekler
        /// </summary>
        /// <param name="orders"></param>
        /// <returns></returns>
        [HttpPost("add")]
        public ResponseBase Add(List<OrderRequest> orders)
        {
            string guid = Guid.NewGuid().ToString();
            _logger.Log("OrderController.Add metoduna istek geldi,Tarih=" + DateTime.Now.ToString(), guid);

            ResponseBase response = new ResponseBase();
            try
            {
                MySqlConnection connection = ConnectionHelper.GetMySqlConnectionInstance(_configuration, "defaultDatabase");
                OrderRepository orderRepository = new OrderRepository(connection);
                CustomerRepository customerRepository = new CustomerRepository(connection);
                StockRepository stockRepository = new StockRepository(connection);

                foreach (var order in orders)
                {
                    if (customerRepository.CheckByCode(order.CustomerCode) == false)
                    {
                        CustomerEntity customerEntity = new CustomerEntity();
                        customerEntity.AccountCode = order.CustomerCode;
                        customerEntity.AccountDescription = order.CustomerDescription;
                        customerEntity.Email = order.CustomerEmail;
                        customerEntity.PhoneNumber = order.CustomerPhoneNumber;
                        customerEntity.CreateDate = DateTime.Now;
                        customerEntity.EInvoiceMailingAddress = order.CustomerEmail;
                        customerEntity.Name = order.CustomerName;
                        customerEntity.Surname = order.CustomerSurname;
                        customerEntity.Type = "M";
                        customerEntity.Status = "Kullanımda";
                        customerEntity.IdentificationNumber = "11111111111";
                        customerEntity.City = order.City;
                        customerEntity.District = order.District;
                        customerEntity.Address = order.Address;
                        customerEntity.CreateDate = DateTime.Now;

                        customerRepository.CreateCustomerAccount(customerEntity);
                    }

                    foreach (var orderDetail in order.OrderDetailList)
                    {
                        StockDTO stock = stockRepository.GetStockByStockCode(orderDetail.StockCode);
                        if (stock != null)
                        {
                            orderDetail.MeasurementUnit = stock.MeasurementUnit;
                            orderDetail.MeasurementUnit1 = stock.MeasurementUnit;
                            orderDetail.RemainingQuantity = orderDetail.Quantity;
                        }
                        else
                        {
                            orderDetail.MeasurementUnit = "ADET";
                            orderDetail.MeasurementUnit1 = "ADET";
                            orderDetail.RemainingQuantity = orderDetail.Quantity;
                        }
                    }
                    orderRepository.Add(order);
                }
            }
            catch (Exception exception)
            {
                response.HasError = true;
                response.ErrorMessage = exception.Message.ToString();
                _logger.LogException("OrderController.Add hata aldı. Tarih=" + DateTime.Now.ToString(), exception, guid);
            }

            _logger.Log("OrderController.Add metoduna istek bitti,Tarih=" + DateTime.Now.ToString(), guid);

            return response;
        }
    }
}
