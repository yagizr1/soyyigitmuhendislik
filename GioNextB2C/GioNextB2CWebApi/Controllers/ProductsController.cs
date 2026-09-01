using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Web.Models;
using GioNextB2CWebApi.Models;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using MySql.Data.MySqlClient;
using GioNextB2C.Db.Entities.Concrete;
using Newtonsoft.Json;


namespace GioNextB2CWebApi.Controllers
{
   
    [ApiController]



    public class ProductsController:Controller
    {
        NatraDbContext db = new NatraDbContext();
        private IProductService _productService;
       

        public ProductsController(IProductService productService)
        {
           _productService=productService;
          
        }
        string ReplaceName(string name) { return name.Replace(" - ", "-").Replace(" ? ", "-").Replace(" ? -", "-").Replace(" ?", "").Replace(" ", "-").Replace("?", "").Replace(":", "-").ToLower().Replace("ç", "c").Replace("ı", "i").Replace("ş", "s").Replace("ö", "o").Replace("ü", "u").Replace("ğ", "g").Replace(",", "-").Replace("'", "-").Replace(".", "-").Replace("#", "sharp"); }
        public String ConvertImageURLToBase64(String url)
        {
            StringBuilder _sb = new StringBuilder();

            Byte[] _byte = this.GetImage(url);

            _sb.Append(Convert.ToBase64String(_byte));

            return _sb.ToString();
        }


        private byte[] GetImage(string url)
        {
            Stream stream = null;
            byte[] buf;

            try
            {
                WebProxy myProxy = new WebProxy();
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);

                HttpWebResponse response = (HttpWebResponse)req.GetResponse();
                stream = response.GetResponseStream();

                using (BinaryReader br = new BinaryReader(stream))
                {
                    int len = (int)(response.ContentLength);
                    buf = br.ReadBytes(len);
                    br.Close();
                }

                stream.Close();
                response.Close();
            }
            catch (Exception exp)
            {
                buf = null;
            }

            return (buf);
        }

        [HttpGet("")]

        [Route("urungetir")]
        public IActionResult Get()
        {
          
            ProductsViewModel model = new ProductsViewModel();
            model.ProductsList = (from x in db.Products select x).Take(1).ToList();
            return Ok(model);
        }
        [HttpPost]
        [Route("product")]
        public IActionResult Post([FromBody] Products products)
        {
            ProductAddViewsModel mv3 = new ProductAddViewsModel();
            string erpid = "";
            string erpprot = "";
            string erpdatabase = "";
            string erppassword = "";
            mv3.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv3.SettingsList)
            {
                ViewBag.SiteURL = seo.ApiUrl;
                ViewBag.ResimURL = seo.ResimURL;
                erpid = seo.ErpIp;
                erpprot = seo.ErpPort;
                erpdatabase = seo.ErpDatabase;
                erppassword = seo.ErpPassword;
            }
            var sonuc2 = products.ToString();
            var model2 = JsonConvert.DeserializeObject<List<Products>>(sonuc2);
            //  dynamic array = model;
            string connStr = "server = " + erpid + "; port = " + erpprot + "; userid = root; password = " + erppassword + "; database = " + erpdatabase + "; ";
            MySqlConnection conn = new MySqlConnection(connStr);
            foreach (var item22 in model2)
            {
                string bas22 = item22.stokKodu;
                var say2 = mv3.ProductsList = (from i in db.Products where i.stokKodu == bas22 select i).ToList();
                var saydi2 = say2.Count;
                if (saydi2 >= 1)
                {
                    foreach (var xx in say2)
                    {
                        mv3.Products = (from i in db.Products where i.stokKodu == bas22 select i).FirstOrDefault();
                        mv3.Products.satisFiyati1 = item22.satisFiyati1;
                        mv3.Products.stokAciklamasi = item22.stokAciklamasi;
                        mv3.Products.marka = item22.marka;
                        mv3.Products.grup = item22.grup;
                        mv3.Products.grup2 = item22.grup2;
                        mv3.Products.grup3 = item22.grup3;
                        mv3.Products.grup4 = item22.grup4;
                        mv3.Products.resim = item22.resim;
                        mv3.Products.StokBakiye = item22.StokBakiye;
                        mv3.Products.B2C = item22.B2C;
                        mv3.Products.B2C = item22.B2C;
                        mv3.Products.B2Ceklendi = item22.B2Ceklendi;
                        mv3.Products.B2Cguncellenecek = item22.B2Cguncellenecek;
                        mv3.Products.B2Csatisfiyati = item22.B2Csatisfiyati;
                        mv3.Products.Vitrinurun = item22.Vitrinurun;
                        mv3.Products.AnaID = item22.AnaID;
                        mv3.Products.AnaID2 = item22.AnaID2;
                        mv3.Products.AnaID3 = item22.AnaID3;
                        mv3.Products.AnaID4 = item22.AnaID4;
                        mv3.Products.KategoriAdi = item22.KategoriAdi;
                        mv3.Products.KategoriAdi2 = item22.KategoriAdi2;
                        mv3.Products.KategoriAdi3 = item22.KategoriAdi3;
                        mv3.Products.KategoriAdi4 = item22.KategoriAdi4;
                        mv3.Products.KategoriID = item22.KategoriID;
                        mv3.Products.KategoriID2 = item22.KategoriID2;
                        mv3.Products.KategoriID3 = item22.KategoriID3;
                        mv3.Products.KategoriID4 = item22.KategoriID4;
                        mv3.Products.StokAciklamaB2C = item22.StokAciklamaB2C;
                        mv3.Products.Aciklama = item22.Aciklama;
                        if (item22.resim != null & item22.resim.Length >= 1)
                        {
                            try
                            {
                                var resimad = item22.stokKodu.Replace(";", "").Replace(":", "").Replace(",", "").Replace("?", "").Replace("<", "").Replace(">", "").Replace("*", "").Replace("/", "") + ".jpg";
                                var yol = ViewBag.ResimURL + "/stok/" + resimad;
                                string filepath = "wwwroot/Content/images/";

                                var savedFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Path.Combine(filepath, resimad));
                                var resim = ConvertImageURLToBase64(yol);

                                string filepath3 = "wwwroot/Content/images/product/" + resimad;
                                string base643 = resim.Substring(resim.IndexOf(',') + 1);
                                base643 = base643.Trim('\0');

                                var bytess3 = Convert.FromBase64String(base643);
                                using (var imageFile = new FileStream(filepath3, FileMode.Create))
                                {
                                    imageFile.Write(bytess3, 0, bytess3.Length);
                                    imageFile.Flush();
                                }
                                mv3.Products.resim = "/Content/images/product/" + resimad;
                            }

                            catch (Exception ex)
                            {
                                mv3.Products.resim = "null";
                                Console.WriteLine(ex.ToString());
                            }


                        }

                        else
                        {
                            mv3.Products.resim = "null";
                        }
                        db.SaveChanges();


                        try
                        {
                            Console.WriteLine("Connecting to MySQL...");
                            conn = new MySqlConnection(connStr);
                            conn.Open();

                            string sql = "update stok_h set b2cguncellenecek='0' where stokKodu=" + "'" + item22.stokKodu + "'" + "";
                            MySqlCommand cmd = new MySqlCommand(sql, conn);
                            cmd.ExecuteNonQuery();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }

                        conn.Close();
                        Console.WriteLine(item22.stokKodu);

                    }
                }

                if (saydi2 == 0)
                {
                    if (item22.resim != null & item22.resim.Length >= 1)
                    {
                        try
                        {
                            var resimad = item22.stokKodu.Replace(";", "").Replace(":", "").Replace(",", "").Replace("?", "").Replace("<", "").Replace(">", "").Replace("*", "").Replace("/", "") + ".jpg";
                            var yol = ViewBag.ResimURL + "/stok/" + resimad;
                            string filepath = "wwwroot/Content/images/";

                            var savedFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Path.Combine(filepath, resimad));
                            var resim = ConvertImageURLToBase64(yol);

                            string filepath3 = "wwwroot/Content/images/product/" + resimad;
                            string base643 = resim.Substring(resim.IndexOf(',') + 1);
                            base643 = base643.Trim('\0');

                            var bytess3 = Convert.FromBase64String(base643);
                            using (var imageFile = new FileStream(filepath3, FileMode.Create))
                            {
                                imageFile.Write(bytess3, 0, bytess3.Length);
                                imageFile.Flush();
                            }
                            item22.resim = "/Content/images/product/" + resimad;
                        }

                        catch (Exception ex)
                        {
                            item22.resim = "null";
                            Console.WriteLine(ex.ToString());
                        }


                    }

                    else
                    {
                        item22.resim = "null";
                    }
                    db.Products.Add(item22);
                    db.SaveChanges();
                }
            }


            return Ok("ok");
        }

        // PUT api/values/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/values/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {

        }




    }
}
