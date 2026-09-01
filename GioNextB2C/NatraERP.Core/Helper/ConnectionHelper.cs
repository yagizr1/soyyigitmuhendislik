using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace NatraERP.Core.Helper
{
    /// <summary>
    /// Mysql connection helper class
    /// </summary>
    public static class ConnectionHelper
    {
        /// <summary>
        /// Get new connection instance, the connection status will be open
        /// </summary>
        /// <returns></returns>
        public static MySqlConnection GetMySqlConnectionInstance(IConfiguration configuration, string databaseType = "defaultDatabase")
        {
            string connStr = configuration.GetConnectionString(databaseType);

            MySqlConnection connection = new MySqlConnection(connStr);
            try
            {
                connection.Open();
            }
            catch (MySqlException)
            {
                throw new Exception("Mysql bağlantısı sağlanamadı!");
            }
            return connection;
        }
    }
}
