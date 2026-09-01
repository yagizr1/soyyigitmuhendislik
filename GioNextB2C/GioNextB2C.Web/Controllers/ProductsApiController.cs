using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using Microsoft.EntityFrameworkCore;
using GioNextB2C.Web.Models;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using MySql.Data.MySqlClient;
using GioNextB2C.Db.Entities.Concrete;
using Newtonsoft.Json;
using GioNextB2C.Web.Helpers;
using System.Net.Http;
using System.Drawing;
using Microsoft.SqlServer.Server;
using System.Drawing.Imaging;
using System.Net.Mime;
using GioNextB2C.Web.Helper;
using System.Threading.Tasks;
using GioNextB2C.Web.Models.Api.Response;

namespace GioNextB2CWebApi.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsApiController : Controller
    {
        private IProductImagesService _productImagesService;

        public ProductsApiController(IProductImagesService productImagesService)
        {
            _productImagesService = productImagesService;
        }

        [HttpGet("")]
        [Route("urungetir")]
        public ActionResult Get(string stokkodu)
        {
            ProductAddViewsModel model = new ProductAddViewsModel();
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                model.ProductsList = dbContext.Products.Where(x => x.stokKodu == stokkodu).ToList();
            }
            return Ok(model.ProductsList);
        }

        [HttpPost]
        [Route("product")]
        public IActionResult Post([FromBody] List<Products> products)
        {
            //TODO bu metodu mesaj dönecek şekilde revize edeyim. Burda hata alsa bile gönderildi olarak bildiriyoruz syncye
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                foreach (var product in products)
                {
                    try
                    {
                        string imageUrl = string.Empty;
                        List<ProductImages> productImages = new List<ProductImages>();
                        if (product.ResimVar >= 1)
                        {
                            if (string.IsNullOrEmpty(product.resimBase64) == false)
                            {
                                string resimad = product.stokKodu + ".jpg";
                                imageUrl = "/Content/images/product/" + resimad;
                                ImageHelper.AddImageFromBase64String(product.resimBase64, "wwwroot/Content/images/product/" + resimad);
                                //Task.Run(() => ImageHelper.AddImageFromBase64String(product.resimBase64, "wwwroot/Content/images/product/" + resimad));
                            }
                            else
                            {
                                imageUrl = "/Content/assets-frontend/images/image-not-available.png";
                            }

                            if (string.IsNullOrEmpty(product.resimBase64Trendyol) == false)
                            {
                                string resimad = product.stokKodu + "_trendyol.jpg";
                                ImageHelper.AddImageFromBase64String(product.resimBase64Trendyol, "wwwroot/Content/images/product/trendyol/" + resimad);
                                //Task.Run(() => ImageHelper.AddImageFromBase64String(product.resimBase64Trendyol, "wwwroot/Content/images/product/trendyol/" + resimad));
                            }
                        }

                        Products productItem = dbContext.Products.FirstOrDefault(x => x.stokKodu == product.stokKodu);
                        if (productItem != null)
                        {
                            productItem.stokKoduEn = StringHelper.ReplaceTrToEn(product.stokKodu);
                            productItem.satisFiyati1 = product.satisFiyati1;
                            productItem.stokAciklamasi = product.stokAciklamasi;
                            productItem.stokAciklamasiEn = StringHelper.ReplaceTrToEn(product.stokAciklamasi);
                            productItem.marka = product.marka;
                            productItem.markaEn = StringHelper.ReplaceTrToEn(product.marka);
                            productItem.grup = product.grup;
                            productItem.grup2 = product.grup2;
                            productItem.grup3 = product.grup3;
                            productItem.grup4 = product.grup4;
                            productItem.StokBakiye = product.StokBakiye;
                            productItem.B2C = product.B2C;
                            productItem.B2Ceklendi = product.B2Ceklendi;
                            productItem.B2Cguncellenecek = product.B2Cguncellenecek;
                            productItem.B2Csatisfiyati = product.B2Csatisfiyati;
                            productItem.Vitrinurun = product.Vitrinurun;
                            productItem.AnaID = product.AnaID;
                            productItem.olcuBirimi1 = product.olcuBirimi1;
                            productItem.olcuBirimi2 = product.olcuBirimi2;
                            productItem.AnaID2 = product.AnaID2;
                            productItem.AnaID3 = product.AnaID3;
                            productItem.AnaID4 = product.AnaID4;
                            productItem.KategoriAdi = product.KategoriAdi;
                            productItem.KategoriAdiEn = StringHelper.ReplaceTrToEn(product.KategoriAdi);
                            productItem.KategoriAdi2 = product.KategoriAdi2;
                            productItem.KategoriAdi2En = StringHelper.ReplaceTrToEn(product.KategoriAdi2);
                            productItem.KategoriAdi3 = product.KategoriAdi3;
                            productItem.KategoriAdi3En = StringHelper.ReplaceTrToEn(product.KategoriAdi3);
                            productItem.KategoriAdi4 = product.KategoriAdi4;
                            productItem.KategoriID = product.KategoriID;
                            productItem.KategoriID2 = product.KategoriID2;
                            productItem.KategoriID3 = product.KategoriID3;
                            productItem.KategoriID4 = product.KategoriID4;
                            productItem.StokAciklamaB2C = product.StokAciklamaB2C;
                            productItem.StokAciklamaB2CEn = StringHelper.ReplaceTrToEn(product.StokAciklamaB2C);
                            productItem.Aciklama = product.Aciklama;
                            productItem.satisYap = product.satisYap;
                            productItem.SatisKDV = product.SatisKDV;
                            productItem.B2CMaxMiktar = product.B2CMaxMiktar;
                            productItem.mrecdate = DateTime.Now;

                            var images = _productImagesService.GetAll(x => x.StockCode == productItem.stokKodu).ToList();
                            foreach(var productImage in images)
                            {
                                _productImagesService.Delete(productImage);
                            }
                            productImages.Add(new ProductImages { ImageUrl = imageUrl, IsActive = true, SeqNumber = 1, StockCode = productItem.stokKodu }); //TODO n kez gelebilir
                            _productImagesService.Add(productImages);
                        }
                        else
                        {
                            product.stokKoduEn = StringHelper.ReplaceTrToEn(product.stokKodu);
                            product.stokAciklamasiEn = StringHelper.ReplaceTrToEn(product.stokAciklamasi);
                            product.markaEn = StringHelper.ReplaceTrToEn(product.marka);
                            product.KategoriAdiEn = StringHelper.ReplaceTrToEn(product.KategoriAdi);
                            product.KategoriAdi2En = StringHelper.ReplaceTrToEn(product.KategoriAdi2);
                            product.KategoriAdi3En = StringHelper.ReplaceTrToEn(product.KategoriAdi3);
                            product.recdate = DateTime.Now;

                            dbContext.Products.Add(product);

                            var images = _productImagesService.GetAll(x => x.StockCode == productItem.stokKodu).ToList();
                            foreach (var productImage in images)
                            {
                                _productImagesService.Delete(productImage);
                            }
                            productImages.Add(new ProductImages { ImageUrl = imageUrl, IsActive = true, SeqNumber = 1, StockCode = product.stokKodu }); //TODO n kez gelebilir
                            _productImagesService.Add(productImages);
                        }
                    }
                    catch (Exception ex)
                    {
                        //TODO log tablosu yapılacak dosya okuma yazma işlemleri yavas calısıyor olabilir
                        Task.Run(() =>
                        {
                            var errorPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "product_error.txt");
                            using (System.IO.StreamWriter file = new System.IO.StreamWriter(System.IO.File.Create(errorPath)))
                            {
                                file.WriteLine("b2c ürün ekleme hatası=" + ex.Message.ToString() + ex.InnerException?.Message.ToString());
                            }
                        });
                    }
                }

                dbContext.SaveChanges();
            }

            return Ok("ok");
        }

        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        [HttpGet]
        [Route("urunkaldir")]
        public IActionResult Delete(string stokkodu)
        {
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                ProductAddViewsModel mv2 = new ProductAddViewsModel();
                var say = mv2.ProductsList = dbContext.Products.Where(x => x.stokKodu == stokkodu).ToList();
                foreach (var xx in say)
                {
                    dbContext.Products.Remove(xx);
                }

                dbContext.SaveChanges();
            }

            return Ok("ok");
        }

        [HttpPost]
        [Route("categoryadd")]
        public ResponseBaseModel CategoryAdd([FromBody] List<Category> categories)
        {
            ResponseBaseModel responseBaseModel = new ResponseBaseModel();

            CategoryViewsModel categoryViewsModel = new CategoryViewsModel();
            try
            {
                using (NatraDbContext dbContext = new NatraDbContext())
                {
                    foreach (var category in categories)
                    {
                        var name = category.Pr_name;
                        var top = category.Pr_parent;

                        var item = categoryViewsModel.Categories = dbContext.Categories.IgnoreQueryFilters().Where(x => x.Pr_id == category.Pr_id).ToList();
                        if (item.Count == 0)
                        {
                            if (category.Sira == null || category.Sira <= 0)
                            {
                                category.Sira = 99;
                            }
                            dbContext.Categories.Add(category);
                            AddResponseMessage(category.Pr_id.ToString(), true, null, null, ref responseBaseModel);
                        }
                        else
                        {
                            if (dbContext.Categories.Any(x => x.Pr_name == category.Pr_name && x.Pr_parent == category.Pr_parent))
                            {
                                string errorMessage = category.Pr_name + " isimli kategori zaten mevcut. Aynı isimde farklı bir ID ile kategori eklenemez.";
                                AddResponseMessage(category.Pr_id.ToString(), false, errorMessage, null, ref responseBaseModel);
                            }
                            else
                            {
                                categoryViewsModel.Category = item.FirstOrDefault();
                                categoryViewsModel.Category.Pr_id = category.Pr_id;
                                categoryViewsModel.Category.Pr_name = category.Pr_name;
                                categoryViewsModel.Category.Pr_parent = category.Pr_parent;
                                categoryViewsModel.Category.Sira = !(category.Sira == null || category.Sira <= 0) ? category.Sira : 99;
                                categoryViewsModel.Category.Pr_view = 0;
                                categoryViewsModel.Category.Seviye = category.Seviye;

                                AddResponseMessage(category.Pr_id.ToString(), true, null, null, ref responseBaseModel);
                            }
                        }
                    }

                    dbContext.SaveChanges();
                }
                responseBaseModel.IsSuccess = true;
            }
            catch (Exception ex)
            {
                responseBaseModel.IsSuccess = false;
                responseBaseModel.ErrorMessage = ex.Message.ToString();
            }

            return responseBaseModel;
        }

        [HttpGet]
        [Route("categorydelete")]
        public IActionResult CategoryDelete(int pr_id)
        {
            CategoryViewsModel mv2 = new CategoryViewsModel();
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                var say = mv2.CategoryList = dbContext.Categories.IgnoreQueryFilters().Where(x => x.Pr_id == pr_id).ToList();
                foreach (var xx in say)
                {
                    dbContext.Categories.Remove(xx);
                }
                dbContext.SaveChanges();
            }

            return Ok("201");
        }

        [HttpPost]
        [Route("alternatif")]
        public IActionResult AlternatifAdd([FromBody] List<Alternatif> alternatif)
        {
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                foreach (var item in alternatif)
                {
                    string uuid = item.UUID;
                    Alternatif alternatifItem = dbContext.Alternatif.FirstOrDefault(x => x.UUID == uuid);
                    if (alternatifItem != null)
                    {
                        alternatifItem.BeygirGucu = item.BeygirGucu;
                        alternatifItem.IlkYil = item.IlkYil;
                        alternatifItem.Kasa = item.Kasa;
                        alternatifItem.KasaTipi = item.KasaTipi;
                        alternatifItem.Marka = item.Marka;
                        alternatifItem.Model = item.Model;
                        alternatifItem.MotorHacmi = item.MotorHacmi;
                        alternatifItem.OEMNo = item.OEMNo;
                        alternatifItem.SonYil = item.StokKodu;
                        alternatifItem.SonYil = item.SonYil;
                        alternatifItem.OzelKod1 = item.OzelKod1;
                        alternatifItem.OzelKod2 = item.OzelKod2;
                        alternatifItem.TeknikTip = item.TeknikTip;
                        alternatifItem.Tipi = item.Tipi;
                        alternatifItem.UUID = item.UUID;
                        alternatifItem.Vites = item.Vites;
                        alternatifItem.Yakit = item.Yakit;
                        alternatifItem.AlternatifStokKodu = item.AlternatifStokKodu;
                    }
                    else
                    {
                        dbContext.Alternatif.Add(item);
                    }
                }

                dbContext.SaveChanges();
            }

            return Ok("201");
        }

        [HttpGet]
        [Route("Alternatifdelete")]
        public IActionResult AlternatifDelete(string uuid)
        {
            AlternatifViewModel alternatifViewModel = new AlternatifViewModel();
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                string bas2 = uuid;
                var say = alternatifViewModel.AlternatifList = dbContext.Alternatif.Where(x => x.UUID == uuid).ToList();
                foreach (var xx in say)
                {
                    dbContext.Alternatif.Remove(xx);
                }
                dbContext.SaveChanges();
            }

            return Ok("ok");
        }

        [HttpPost]
        [Route("tekniktip")]
        public IActionResult TeknikTip([FromBody] List<TeknikTip> teknikTip)
        {
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                foreach (var item in teknikTip)
                {
                    TeknikTip teknikTipItem = dbContext.TeknikTip.FirstOrDefault(x => x.ID == item.ID);
                    if (teknikTipItem != null)
                    {
                        teknikTipItem.Aciklama = item.Aciklama;
                        teknikTipItem.BeygirGucu = item.BeygirGucu;
                        teknikTipItem.IlkYil = item.IlkYil;
                        teknikTipItem.SonYil = item.SonYil;
                        teknikTipItem.TeknikTipKodu = item.TeknikTipKodu;
                        teknikTipItem.Vites = item.Vites;
                        teknikTipItem.Yakit = item.Yakit;
                        teknikTipItem.ModelKodu = item.ModelKodu;
                        teknikTipItem.MotorHacmi = item.MotorHacmi;
                        teknikTipItem.MarkaKodu = item.MarkaKodu;
                        teknikTipItem.KasaTipi = item.KasaTipi;
                        teknikTipItem.Kapi = item.Kapi;
                    }

                    else
                    {
                        dbContext.TeknikTip.Add(item);
                    }
                }

                dbContext.SaveChanges();
            }

            return Ok("ok");
        }

        [HttpPost]
        [Route("model")]
        public IActionResult Model([FromBody] List<Model> model)
        {
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                foreach (var item in model)
                {
                    Model modelItem = dbContext.Modeller.FirstOrDefault(x => x.ID == item.ID);
                    if (modelItem != null)
                    {
                        modelItem.MarkaKodu = item.MarkaKodu;
                        modelItem.ModelKodu = item.ModelKodu;
                        modelItem.ID = item.ID;
                        modelItem.ModelTipi = item.ModelTipi;
                    }
                    else
                    {
                        dbContext.Modeller.Add(item);
                    }
                }

                dbContext.SaveChanges();
            }

            return Ok("ok");
        }

        [HttpGet]
        [Route("modeldelete")]
        public IActionResult ModelDelete(int id)
        {
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                ModelViewModel mv2 = new ModelViewModel();
                var say = mv2.ModelList = dbContext.Modeller.Where(x => x.ID == id).ToList();
                foreach (var xx in say)
                {
                    dbContext.Modeller.Remove(xx);
                }

                dbContext.SaveChanges();
            }

            return Ok("ok");
        }

        [HttpGet]
        [Route("tekniktipdelete")]
        public IActionResult TeknikTipDelete(int id)
        {
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                TeknikTipViewModel mv2 = new TeknikTipViewModel();
                var say = mv2.TeknikTipList = dbContext.TeknikTip.Where(x => x.ID == id).ToList();
                foreach (var xx in say)
                {
                    dbContext.TeknikTip.Remove(xx);
                }

                dbContext.SaveChanges();
            }

            return Ok("ok");
        }

        [HttpPost]
        [Route("markalar")]
        public IActionResult Marka([FromBody] List<Branding> marka)
        {
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                foreach (var item in marka)
                {
                    Branding brandingItem = dbContext.Branding.FirstOrDefault(x => x.ID == item.ID);
                    if (brandingItem != null)
                    {
                        brandingItem.MarkaKodu = item.MarkaKodu;
                        brandingItem.Aktif = item.Aktif;
                        brandingItem.MarkaTipi = item.MarkaTipi;
                        brandingItem.ID = item.ID;
                    }
                    else
                    {
                        dbContext.Branding.Add(item);
                    }
                }

                dbContext.SaveChanges();
            }

            return Ok("ok");
        }

        [HttpGet]
        [Route("markadelete")]
        public IActionResult MarkaDelete(string id)
        {
            using (NatraDbContext dbContext = new NatraDbContext())
            {
                BrandingViewModel mv2 = new BrandingViewModel();
                var bas2 = id;
                var say = mv2.BrandingList = dbContext.Branding.Where(x => x.MarkaID == id).ToList();

                foreach (var xx in say)
                {
                    dbContext.Branding.Remove(xx);
                }

                dbContext.SaveChanges();
            }

            return Ok("ok");
        }

        private void AddResponseMessage(string key, bool isSuccess, string errorMessage, string infoMessage, ref ResponseBaseModel responseBaseModel)
        {
            responseBaseModel.ResponseMessages.Add(new ResponseMessage
            {
                Key = key,
                IsSuccess = isSuccess,
                ErrorMessage = errorMessage,
                InfoMessage = infoMessage
            });
        }
    }
}
