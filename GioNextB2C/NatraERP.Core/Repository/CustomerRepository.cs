using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using NatraERP.Db.Entities.Concrete;

namespace NatraERP.Core.Repository
{
    public class CustomerRepository : IRepository
    {
        private readonly MySqlConnection _connection;

        public CustomerRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        /// <summary>
        /// Müşteri var mı kontrolü yapar
        /// </summary>
        /// <param name="customerCode"></param>
        /// <returns></returns>
        public bool CheckByCode(string customerCode)
        {
            var sqlText =
                "select " +
                "hesapKodu " +
                "FROM cari " +
                "where hesapKodu='{0}' " +
                "limit 1";

            sqlText = string.Format(sqlText, customerCode);

            using (MySqlCommand cmd = new MySqlCommand(sqlText, _connection))
            {
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public int CreateCustomerAccount(CustomerEntity customer)
        {
            string query = "INSERT INTO cari " +
                           "(HesapKodu, HesapAciklamasi, EPosta, Telefon1, AcilisTarihi, EFaturaPostaAdresi, Ad, Soyad, Tipi, Durumu, Il, Ilce, Adres, RecDate, VergiNo) " +
                           "VALUES('{0}', '{1}', '{2}', '{3}', '{4}', '{5}', '{6}', '{7}', '{8}', '{9}', '{10}', '{11}', '{12}', '{13}', '{14}')";

            query = string.Format(query,
                customer.AccountCode,
                customer.AccountDescription,
                customer.Email,
                customer.PhoneNumber,
                customer.CreateDate.ToString("yyyy-MM-dd HH:mm:ss").Substring(0, 10),
                customer.EInvoiceMailingAddress,
                customer.Name, customer.Surname,
                customer.Type,
                customer.Status,
                customer.City,
                customer.District,
                customer.Address,
                customer.RecDate.ToString("yyyy-MM-dd HH:mm:ss"),
                customer.IdentificationNumber);

            using (MySqlCommand cmd = new MySqlCommand(query, _connection))
            {
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
