using MySql.Data.MySqlClient;
using NatraERP.Core.Models.Request;
using NatraERP.Core.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NatraERP.Core.Repository
{
    public class OrderRepository : IRepository
    {
        private readonly MySqlConnection _connection;

        public OrderRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        public void Add(OrderRequest order)
        {
            string orderHQuery = "INSERT INTO siparis_h(EvrakNo,Tipi,Seri,HesapKodu,HesapAciklamasi,Durumu,Aciklama,BelgeTuru,BelgeNo," +
                                 "Adres,Il,Ilce,DovizKuru,GenelToplam,AraToplam,BrutTutar,KDVToplam,KDV,BelgeTarihi,VadeTarihi,BelgeSaati,YedekParcaToplam," +
                                 "KDVToplamDvz,GenelToplamDvz,AraToplamDvz,BrutTutarDvz,SiparisHUUID,PazarYeriSiparisNo,InternetSatis,TeslimatTarihi,DepoKodu,user,RecDate,VergiNo,PazarYeriTuru) " +
                                 "VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}'," +
                                 "'{19}','{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}','{29}','{30}','{31}','{32}','{33}','{34}')";

            string orderDQuery = "INSERT INTO siparis_d(EvrakNo, KalemTipi, HesapKodu, StokKodu, StokAciklamasi, Miktar, Kalan, BirimFiyat, NetBirimFiyat, DvzBirimFiyat," +
                                 "SiparisDurumu, Carpan, DovizKuru, SiraNo, KDV, NetTutar, BrutTutar, DvzBrutFiyat, OlcuBirimi,OlcuBirimi1, SiparisTipi, recDate, user) " +
                                 "VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}')";


            order.DocumentNumber = GetDocumentNumber(6, "SSP");
            order.CertificateNo = GetCertificateNumber("A");
            order.Type = "S";
            order.SerialNumber = "A";
            order.DocumentType = "Açık";
            order.Status = "0";
            order.FromOnline = "1";
            order.StoreCode = "00";
            order.UserCode = "Api";
            order.VATStatus = "Dahil";
            order.CurrencyRate = 1;
            order.CurrencyVATTotal = order.VATTotal;
            order.CurrencyGrandTotal = order.GrandTotal;
            order.CurrencySubTotal = order.SubTotal;
            order.CurrencyGrossAmount = order.GrossAmount;
            order.IdentificationNumber = "11111111111";
            order.RecDate = DateTime.Now;
            order.DeliveryDate = DateTime.Now;
            order.ExpriyDate = DateTime.Now;

            string orderHQuery2 = string.Format(orderHQuery,
                order.DocumentNumber,
                order.Type,
                order.SerialNumber,
                order.CustomerCode,
                order.CustomerDescription,
                order.Status,
                order.Description,
                order.DocumentType,
                order.CertificateNo,
                order.Address,
                order.City,
                order.District,
                order.CurrencyRate.ToString(),
                order.GrandTotal.ToString().Replace(",", @"."),
                order.SubTotal.ToString().Replace(",", @"."),
                order.GrossAmount.ToString().Replace(",", @"."),
                order.VATTotal.ToString().Replace(",", @"."),
                order.VATStatus,
                order.DocumentDate.ToString("yyyy-MM-dd HH:mm:ss"),
                order.ExpriyDate.ToString("yyyy-MM-dd HH:mm:ss"),
                order.DocumentTime.Replace("-", @"."),
                order.SparePartsTotal.ToString().Replace(",", @"."),
                order.CurrencyVATTotal.ToString().Replace(",", @"."),
                order.CurrencyGrandTotal.ToString().Replace(",", @"."),
                order.CurrencySubTotal.ToString().Replace(",", @"."),
                order.CurrencyGrossAmount.ToString().Replace(",", @"."),
                order.OrderUUID,
                order.MarketPlaceOrderNo,
                order.FromOnline,
                order.DeliveryDate.ToString("yyyy-MM-dd HH:mm:ss"),
                order.StoreCode,
                order.UserCode,
                order.RecDate.ToString("yyyy-MM-dd HH:mm:ss"),
                order.IdentificationNumber,
                order.MarketPlaceType);

            using (MySqlCommand cmd = new MySqlCommand(orderHQuery2, _connection))
            {
                cmd.ExecuteNonQuery();
            }

            foreach (var orderD in order.OrderDetailList)
            {
                orderD.DocumentNumber = order.DocumentNumber;
                orderD.CustomerCode = order.CustomerCode;
                orderD.StockType = "Stok";
                orderD.OrderStatus = "1";
                orderD.Multiplier = 1;
                orderD.CurrencyRate = 1;
                orderD.QueueNo = order.OrderDetailList.IndexOf(orderD) + 1;
                orderD.OrderType = string.Empty;
                orderD.RecDate = DateTime.Now;
                orderD.UserCode = "Api";
                orderD.CurrencyGrossAmount = orderD.GrossAmount;
                orderD.CurrencyUnitPrice = orderD.UnitPrice;
                orderD.RemainingQuantity = orderD.RemainingQuantity;

                string orderDQuery2 = string.Format(orderDQuery,
                orderD.DocumentNumber,
                orderD.StockType,
                orderD.CustomerCode,
                orderD.StockCode,
                orderD.StockDescription,
                orderD.Quantity.ToString().Replace(",", @"."),
                orderD.RemainingQuantity.ToString().Replace(",", @"."),
                orderD.UnitPrice.ToString().Replace(",", @"."),
                orderD.NetUnitPrice.ToString().Replace(",", @"."),
                orderD.CurrencyUnitPrice.ToString().Replace(",", @"."),
                orderD.OrderStatus,
                orderD.Multiplier.ToString().Replace(",", @"."),
                orderD.CurrencyRate.ToString().Replace(",", @"."),
                orderD.QueueNo,
                orderD.VATRate.ToString().Replace(",", @"."),
                orderD.NetAmount.ToString().Replace(",", @"."),
                orderD.GrossAmount.ToString().Replace(",", @"."),
                orderD.CurrencyGrossAmount.ToString().Replace(",", @"."),
                orderD.MeasurementUnit,
                orderD.MeasurementUnit1,
                orderD.OrderType,
                orderD.RecDate.ToString("yyyy-MM-dd HH:mm:ss"),
                orderD.UserCode);

                using (MySqlCommand cmd = new MySqlCommand(orderDQuery2, _connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public string GetDocumentNumber(int modul, string documentType)
        {
            string documentNumber = string.Empty;
            var sqlText = string.Format("select concat('" + documentType + "',LPAD(cast(right(evrakno,7) as unsigned)+1,7,'0')) as no from evrakno where Modul_ID={0}", modul);

            MySqlDataAdapter adaptor = new MySqlDataAdapter(sqlText, _connection);
            DataTable tablo = new DataTable();
            adaptor.Fill(tablo);
            if (tablo.Rows.Count == 0)
            {
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    documentNumber = documentType + "0000001";
                    cmd.Connection = _connection;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO EvrakNo(EvrakNo,Modul_ID) Values (@evrakno,@modul)";
                    cmd.Parameters.AddWithValue("@evrakno", documentNumber);
                    cmd.Parameters.AddWithValue("@modul", modul);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return documentNumber;
                }
            }
            else
            {
                using (MySqlCommand cmd = new MySqlCommand())
                {
                    documentNumber = tablo.Rows[0][0].ToString();
                    cmd.Connection = _connection;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "update EvrakNo set EvrakNo=@EvrakNo where Modul_ID=" + modul;
                    cmd.Parameters.AddWithValue("@evrakno", documentNumber);
                    cmd.Parameters.AddWithValue("@modul", modul);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return documentNumber;
                }
            }
        }

        public string GetCertificateNumber(string serialNumber)
        {
            string response = string.Empty;

            var sqlText = "select coalesce(max(belgeNo), 0) as belgeNo from siparis_h where seri = '{0}'";
            sqlText = string.Format(sqlText, serialNumber);

            using (MySqlCommand cmd = new MySqlCommand(sqlText, _connection))
            {
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            response = (int.Parse(reader["belgeNo"].ToString()) + 1).ToString();
                        }
                    }
                }
            }

            return response;
        }
    }
}
