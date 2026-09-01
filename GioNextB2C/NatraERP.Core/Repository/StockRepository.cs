using MySql.Data.MySqlClient;
using NatraERP.Core.Models.DTO;
using NatraERP.Core.Models.Response;
using NatraERP.Db.Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NatraERP.Core.Repository
{
    public class StockRepository : IRepository
    {
        private readonly MySqlConnection _connection;

        public StockRepository(MySqlConnection connection)
        {
            _connection = connection;
        }

        public List<StockDTO> GetStockEntities()
        {
            List<StockDTO> response = new List<StockDTO>();
            var sqlText = string.Empty;
            string codes = string.Empty;

            sqlText = "select " +
                          "stok_h.StokKodu, coalesce(stok_h.StokUUID,'') as StokUUID, coalesce(stok_h.SatisKDV,0.00) as SatisKDV, coalesce(stok_h.b2c, 0) as B2C, " +
                          "coalesce(stok_h.B2CMaxMiktar,0) as B2CMaxMiktar, coalesce(stok_h.n11, 0) as N11, coalesce(stok_h.HepsiBurada, 0) as HepsiBurada, " +
                          "coalesce(stok_h.GittiGidiyor, 0) as GittiGidiyor, coalesce(stok_h.Trendyol, 0) as Trendyol, coalesce(stok_h.VitrinUrun, 0) as VitrinUrun, " +
                          "coalesce(stok_h.SatisYap, 0) as SatisYap, coalesce(stok_h.satisFiyati1,0) as satisFiyati1, coalesce(stok_h.n11SatisFiyati,0) as n11SatisFiyati, " +
                          "coalesce(stok_h.HepsiBuradaSatisFiyati,0) as HepsiBuradaSatisFiyati, coalesce(stok_h.GittiGidiyorSatisFiyati,0) as GittiGidiyorSatisFiyati, " +
                          "coalesce(stok_h.TrendyolSatisFiyati,0) as TrendyolSatisFiyati, if(coalesce(stok_h.Resim,'')='',0,1) as ResimVar,coalesce(stok_h.Marka,'') as Marka, " +
                          "coalesce(stok_h.Barkod1,'') as Barkod1, REPLACE(stok_h.StokAciklamasi,':','') as StokAciklamasi," +
                          "if(coalesce(StokAciklamasiB2C,'')='', stok_h.stokaciklamasi,StokAciklamasiB2C) as stokaciklamasib2c,coalesce(stok_kategorib2c.AnaID,'') as AnaID, " +
                          "coalesce(stok_kategorib2c.AnaID2,'') as AnaID2, coalesce(stok_kategorib2c.AnaID3,'') as AnaID3, coalesce(stok_kategorib2c.AnaID4,'') as AnaID4, " +
                          "coalesce(stok_kategorib2c.KategoriID,'') as KategoriID, coalesce(stok_kategorib2c.KategoriID2,'') as KategoriID2, coalesce(stok_kategorib2c.KategoriID3,'') as kategoriID3, " +
                          "coalesce(stok_kategorib2c.KategoriID4,'') as KategoriID4, coalesce(stok_kategorib2c.KategoriAdi,'') as KategoriAdi, coalesce(stok_kategorib2c.KategoriAdi2,'') as kategoriAdi2, " +
                          "coalesce(stok_kategorib2c.KategoriAdi3,'') as KategoriAdi3, coalesce(stok_kategorib2c.KategoriAdi4,'') as KategoriAdi4, " +
                          "sum(if(depo.turu='Genel',if(coalesce(stok_d.seri,'A')<>'F',COALESCE(stok_d.girenmiktar,0)-COALESCE(stok_d.cikanmiktar,0),0),0)) as bakiye," +
                          "coalesce(stok_h.pazaryeritransfermiktar,0) as pazaryeritransfermiktar, " +
                          "coalesce(stok_aciklama.Aciklama,'') as Aciklama,coalesce(stok_h.OlcuBirimi1,'') as OlcuBirimi1,coalesce(stok_h.OlcuBirimi2,'') as OlcuBirimi2 " +
                          "FROM stok_h " +
                          "left join stok_kategorib2c on stok_kategorib2c.stokkodu=stok_h.stokkodu " +
                          "left join stok_d on stok_d.stokkodu=stok_h.stokkodu " +
                          "left join stok_aciklama on stok_aciklama.stokkodu=stok_h.stokkodu " +
                          "left join depo on depo.depokodu=stok_d.depokodu " +
                          "where coalesce(stok_h.b2c, 0) = 1 and (coalesce(stok_h.b2ceklendi, 0) = 0 or coalesce(stok_h.b2cguncellenecek, 0) = 1) and stok_h.durumu='Kullanımda' " +
                          "group by stok_h.stokkodu " +
                          "limit 100";

            using (MySqlCommand cmd = new MySqlCommand(sqlText, _connection))
            {
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            var item = new StockDTO
                            {
                                StockCode = reader.IsDBNull(reader.GetOrdinal("StokKodu")) ? string.Empty : reader.GetString("StokKodu").Replace("<", "").Replace(">", "").Replace("&", "").Replace("'", ""),
                                UUID = reader.IsDBNull(reader.GetOrdinal("StokUUID")) ? string.Empty : reader.GetString("StokUUID"),
                                SalesVATRate = reader.IsDBNull(reader.GetOrdinal("SatisKDV")) ? 0 : reader.GetDecimal("SatisKDV"),
                                Balance = reader.IsDBNull(reader.GetOrdinal("bakiye")) ? 0 : reader.GetInt32("bakiye"),
                                SalesPrice = reader.IsDBNull(reader.GetOrdinal("satisFiyati1")) ? 0 : Convert.ToDecimal(String.Format("{0:0.00}", reader.GetDecimal("satisFiyati1"))),
                                Barcode = reader.IsDBNull(reader.GetOrdinal("Barkod1")) ? string.Empty : reader.GetString("Barkod1").Replace("<", "").Replace(">", "").Replace("&", "").Replace("'", ""),
                                MeasurementUnit = reader.IsDBNull(reader.GetOrdinal("OlcuBirimi1")) ? string.Empty : reader.GetString("OlcuBirimi1"),
                            };

                            string description = reader.IsDBNull(reader.GetOrdinal("stokaciklamasib2c")) ? string.Empty :
                                reader.GetString("stokaciklamasib2c").Replace("<", "").Replace(">", "").Replace("&", "").Replace("'", "");

                            if (string.IsNullOrEmpty(description) == true)
                            {
                                description = reader.IsDBNull(reader.GetOrdinal("StokAciklamasi")) ? string.Empty :
                                reader.GetString("StokAciklamasi").Replace("<", "").Replace(">", "").Replace("&", "").Replace("'", "");
                            }

                            item.Description = description;
                            //item.ImageUrl = "http://http://185.210.95.212/xxx/" + item.StockCode + ".jpg";

                            //eğer satıs yap 1 seçili ise Pazaryeritransfermiktar değeri bakiye olarak yollanacak
                            int satisYap = reader.IsDBNull(reader.GetOrdinal("SatisYap")) ? 0 : reader.GetInt32("SatisYap");
                            if (satisYap == 1)
                            {
                                item.Balance = reader.IsDBNull(reader.GetOrdinal("pazaryeritransfermiktar")) ? 0 : reader.GetInt32("pazaryeritransfermiktar");
                            }

                            response.Add(item);

                            if (string.IsNullOrEmpty(codes))
                            {
                                codes = "'" + reader.GetString("StokKodu").Replace("'", string.Empty) + "'";
                            }
                            else
                            {
                                codes += ",'" + reader.GetString("StokKodu").Replace("'", string.Empty) + "'";
                            }
                        }
                    }
                }
            }

            if (response.Count > 0)
            {
                string updateSql = "update stok_h set B2CEklendi = 1, B2CGuncellenecek = 0 where stokkodu in (" + codes + ")";
                using (MySqlCommand cmd = new MySqlCommand(updateSql, _connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }

            return response;
        }

        public bool HasNextPage()
        {
            string sqlText = "select " +
                            "stok_h.StokKodu, coalesce(stok_h.StokUUID,'') as StokUUID, coalesce(stok_h.SatisKDV,0.00) as SatisKDV, coalesce(stok_h.b2c, 0) as B2C, " +
                            "coalesce(stok_h.B2CMaxMiktar,0) as B2CMaxMiktar, coalesce(stok_h.n11, 0) as N11, coalesce(stok_h.HepsiBurada, 0) as HepsiBurada, " +
                            "coalesce(stok_h.GittiGidiyor, 0) as GittiGidiyor, coalesce(stok_h.Trendyol, 0) as Trendyol, coalesce(stok_h.VitrinUrun, 0) as VitrinUrun, " +
                            "coalesce(stok_h.SatisYap, 0) as SatisYap, coalesce(B2CSatisFiyati,0) as B2CSatisFiyati, coalesce(stok_h.n11SatisFiyati,0) as n11SatisFiyati, " +
                            "coalesce(stok_h.HepsiBuradaSatisFiyati,0) as HepsiBuradaSatisFiyati, coalesce(stok_h.GittiGidiyorSatisFiyati,0) as GittiGidiyorSatisFiyati, " +
                            "coalesce(stok_h.TrendyolSatisFiyati,0) as TrendyolSatisFiyati, if(coalesce(stok_h.Resim,'')='',0,1) as ResimVar,coalesce(stok_h.Marka,'') as Marka, " +
                            "coalesce(stok_h.Barkod1,'') as Barkod1, REPLACE(stok_h.StokAciklamasi,':','') as StokAciklamasi," +
                            "if(coalesce(StokAciklamasiB2C,'')='', stok_h.stokaciklamasi,StokAciklamasiB2C) as stokaciklamasib2c,coalesce(stok_kategorib2c.AnaID,'') as AnaID, " +
                            "coalesce(stok_kategorib2c.AnaID2,'') as AnaID2, coalesce(stok_kategorib2c.AnaID3,'') as AnaID3, coalesce(stok_kategorib2c.AnaID4,'') as AnaID4, " +
                            "coalesce(stok_kategorib2c.KategoriID,'') as KategoriID, coalesce(stok_kategorib2c.KategoriID2,'') as KategoriID2, coalesce(stok_kategorib2c.KategoriID3,'') as kategoriID3, " +
                            "coalesce(stok_kategorib2c.KategoriID4,'') as KategoriID4, coalesce(stok_kategorib2c.KategoriAdi,'') as KategoriAdi, coalesce(stok_kategorib2c.KategoriAdi2,'') as kategoriAdi2, " +
                            "coalesce(stok_kategorib2c.KategoriAdi3,'') as KategoriAdi3, coalesce(stok_kategorib2c.KategoriAdi4,'') as KategoriAdi4, " +
                            "sum(if(depo.turu='Genel',if(coalesce(stok_d.seri,'A')<>'F',COALESCE(stok_d.girenmiktar,0)-COALESCE(stok_d.cikanmiktar,0),0),0)) as bakiye, " +
                            "coalesce(stok_aciklama.Aciklama,'') as Aciklama,coalesce(stok_h.OlcuBirimi1,'') as OlcuBirimi1,coalesce(stok_h.OlcuBirimi2,'') as OlcuBirimi2 " +
                            "FROM stok_h " +
                            "left join stok_kategorib2c on stok_kategorib2c.stokkodu=stok_h.stokkodu " +
                            "left join stok_d on stok_d.stokkodu=stok_h.stokkodu " +
                            "left join stok_aciklama on stok_aciklama.stokkodu=stok_h.stokkodu " +
                            "left join depo on depo.depokodu=stok_d.depokodu " +
                            "where coalesce(stok_h.b2c, 0) = 1 and (coalesce(stok_h.b2ceklendi, 0) = 0 or coalesce(stok_h.b2cguncellenecek, 0) = 1) and stok_h.durumu='Kullanımda' " +
                            "group by stok_h.stokkodu " +
                            "limit 100";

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

        public StockDTO GetStockByStockCode(string stockCode)
        {
            StockDTO response = null;
            var sqlText = string.Empty;

            sqlText = "select " +
                          "* " +
                          "FROM stok_h " +
                          "where stokKodu='" + stockCode + "'";

            using (MySqlCommand cmd = new MySqlCommand(sqlText, _connection))
            {
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            response = new StockDTO
                            {
                                StockCode = reader.IsDBNull(reader.GetOrdinal("StokKodu")) ? string.Empty : reader.GetString("StokKodu").Replace("<", "").Replace(">", "").Replace("&", "").Replace("'", ""),
                                UUID = reader.IsDBNull(reader.GetOrdinal("StokUUID")) ? string.Empty : reader.GetString("StokUUID"),
                                SalesVATRate = reader.IsDBNull(reader.GetOrdinal("SatisKDV")) ? 0 : reader.GetDecimal("SatisKDV"),
                                //Balance = reader.IsDBNull(reader.GetOrdinal("bakiye")) ? 0 : reader.GetInt32("bakiye"),
                                SalesPrice = reader.IsDBNull(reader.GetOrdinal("satisFiyati1")) ? 0 : Convert.ToDecimal(String.Format("{0:0.00}", reader.GetDecimal("satisFiyati1"))),
                                Barcode = reader.IsDBNull(reader.GetOrdinal("Barkod1")) ? string.Empty : reader.GetString("Barkod1").Replace("<", "").Replace(">", "").Replace("&", "").Replace("'", ""),
                                MeasurementUnit = reader.IsDBNull(reader.GetOrdinal("OlcuBirimi1")) ? string.Empty : reader.GetString("OlcuBirimi1"),
                            };

                            //string description = reader.IsDBNull(reader.GetOrdinal("stokaciklamasib2c")) ? string.Empty :
                            //    reader.GetString("stokaciklamasib2c").Replace("<", "").Replace(">", "").Replace("&", "").Replace("'", "");

                            //if (string.IsNullOrEmpty(description) == true)
                            //{
                            //    description = reader.IsDBNull(reader.GetOrdinal("StokAciklamasi")) ? string.Empty :
                            //    reader.GetString("StokAciklamasi").Replace("<", "").Replace(">", "").Replace("&", "").Replace("'", "");
                            //}

                            //response.Description = description;
                        }
                    }
                }
            }

            return response;
        }
    }
}
