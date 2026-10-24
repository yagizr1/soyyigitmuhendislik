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
using NatraERP.Core.Models.Response;
using NatraERP.Core.Repository;
using NatraERP.Db.Entities.Concrete;

namespace NatraERP.Service.Controllers
{
    /// <summary>
    /// Stok işlemleri servisi
    /// </summary>
    [Route("api/stock")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IConfiguration _configuration = null;
        private readonly Logger _logger = null;
        private readonly MySqlConnection _mySqlConnection = null;
        private readonly MySqlConnection _mySqlConnection2 = null;

        /// <summary>
        /// cntor
        /// </summary>
        /// <param name="configuration"></param>
        public StockController(IConfiguration configuration)
        {
            _configuration = configuration;
            _mySqlConnection = ConnectionHelper.GetMySqlConnectionInstance(_configuration, "defaultDatabase");
            _mySqlConnection2 = ConnectionHelper.GetMySqlConnectionInstance(_configuration, "otherStockDatabase");
            _logger = new Logger(_mySqlConnection);
        }

        /// <summary>
        /// Stok listesini getirir
        /// </summary>
        /// <returns></returns>
        [HttpGet("get")]
        public StockResponse Get()
        {
            string guid = Guid.NewGuid().ToString();
            _logger.Log("StockController metoduna istek geldi,Tarih=" + DateTime.Now.ToString(), guid);

            StockResponse response = new StockResponse();
            try
            {
                StockRepository stockRepository = new StockRepository(_mySqlConnection);
                response.Stock = stockRepository.GetStockEntities();
                response.HasNextPage = stockRepository.HasNextPage();
                response.ItemCount = response.Stock.Count;

                if (response.HasNextPage == false)
                {
                    stockRepository = new StockRepository(_mySqlConnection2);
                    response.Stock = stockRepository.GetStockEntities();
                    response.HasNextPage = stockRepository.HasNextPage();
                    response.ItemCount = response.Stock.Count;
                }
            }
            catch (Exception exception)
            {
                response.Stock = new List<StockDTO>();
                response.ItemCount = 0;
                response.HasError = true;
                response.HasNextPage = false;
                response.ErrorMessage = exception.Message.ToString();
            }

            _logger.Log("StockController metoduna istek bitti,Tarih=" + DateTime.Now.ToString(), guid);
            return response;
        }
    }
}
