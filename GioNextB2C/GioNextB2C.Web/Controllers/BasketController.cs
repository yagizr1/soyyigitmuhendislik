using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Helpers;
using GioNextB2C.Web.Models;
using GioNextB2C.Web.Sevices;
using GioNextB2C.Web.Validator;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Management;
using System.Threading.Tasks;

namespace GioNextB2C.Web.Controllers
{
    public class BasketController : Controller
    {
        private IBasketSessionService _basketSessionService;
        private IBasketService _basketService;
        private IProductService _productService;
        private IBasketLineService _basketLineService;
        private IOrderMailAddressService _orderMailAddressService;
        private IMailLogService _mailLogService;
        private IHttpContextAccessor _httpContextAccessor;
        private IPuanService _puanService;
        private IOrderNotificationService _orderNotify;

        NatraDbContext db = new NatraDbContext();

        public BasketController(IBasketSessionService basketSessionService,
                                IBasketService basketService,
                                IProductService productService,
                                IBasketLineService basketLineService,
                                IOrderMailAddressService orderMailAddressService,
                                IMailLogService mailLogService,
                                IHttpContextAccessor httpContextAccessor,
                                IPuanService puanService,
                                IOrderNotificationService orderNotify)
        {
            _productService = productService;
            _basketService = basketService;
            _basketLineService = basketLineService;
            _orderMailAddressService = orderMailAddressService;
            _basketSessionService = basketSessionService;
            _mailLogService = mailLogService;
            _httpContextAccessor = httpContextAccessor;
            _puanService = puanService;
            _orderNotify = orderNotify;
        }

        static string Mac()
        {
            ManagementClass manager = new ManagementClass("Win32_NetworkAdapterConfiguration");
            foreach (ManagementObject obj in manager.GetInstances())
            {
                if ((bool)obj["IPEnabled"])
                {
                    return obj["MacAddress"].ToString();
                }
            }

            return String.Empty;
        }


        [HttpPost]
        [Route("basketadd/{url=/}")]
        [Route("basketadd")]
        [Route("Basket/basketadd")]
        public JsonResult BasketAdd(int productId, string quantity, string url, string arama, int? variantId = null)
        {
            decimal q2 = Convert.ToDecimal(quantity.Replace(@".", ","));
            var products = _productService.GetByID(productId);

            // Ürün yoksa aşağıdaki B2CMaxMiktar okuması NullReferenceException veriyordu.
            if (products == null)
            {
                return Json(new { isSuccess = false, message = "Ürün bulunamadı." });
            }

            // Ürün vitrinde görünmüyorsa (kanal bayrağı kapalı ya da markası pasif)
            // sepete de girmemeli. Bu uçta bugüne kadar HİÇBİR kanal kontrolü yoktu:
            // pasif bir ürünün kimliği bilinerek doğrudan çağrılabiliyordu.
            if (!ProductVisibility.IsVisible(products, db))
            {
                return Json(new { isSuccess = false, message = "Bu ürün şu anda satışta değil." });
            }

            // Fiyatı girilmemiş ürün vitrinde "Fiyat Alınız" olarak görünür; 0 TL'ye sepete
            // girmemeli. Kontrol yalnızca görünümde kalsaydı bu uç doğrudan çağrılarak atlanırdı.
            if (BasketValidator.ValidateSellablePrice(products.B2Csatisfiyati) == false)
            {
                return Json(new { isSuccess = false, message = "Bu ürün için fiyat alınız — sepete eklenemez." });
            }

            var basket = _basketSessionService.GetBasket();
            var currentItem = basket.Basketlines.FirstOrDefault(x => x.ProductsBasket.ID == productId && x.ProductVariantId == variantId);

            if (BasketValidator.ValidateMaxProductCount(currentItem != null ? currentItem.Quantity : 0, q2, products.B2CMaxMiktar ?? 0) == false)
            {
                return Json(new { isSuccess = false, message = string.Format("Bu üründen sepete tek seferde {0} adet ekleyebilirsiniz.", products.B2CMaxMiktar) });
            }

            // Faz C — Variant seçili ise özet metnini ve özel fiyatı yükle
            if (variantId.HasValue && variantId.Value > 0)
            {
                var variant = db.ProductVariant.FirstOrDefault(v => v.ProductVariantId == variantId.Value);
                if (variant != null && variant.IsActive)
                {
                    // Variant stok kontrolü
                    var existingQty = basket.Basketlines
                        .Where(x => x.ProductsBasket.ID == productId && x.ProductVariantId == variantId)
                        .Sum(x => x.Quantity);
                    if (existingQty + q2 > variant.StockQuantity)
                    {
                        var stokInt = (int)variant.StockQuantity;
                        return Json(new { isSuccess = false, message = $"Bu varyantta sadece {stokInt} adet stok var." });
                    }
                    var summary = BuildVariantSummary(variant);
                    decimal? variantPrice = variant.AbsolutePrice;
                    if (!variantPrice.HasValue && variant.PriceDelta.HasValue)
                        variantPrice = products.B2Csatisfiyati + variant.PriceDelta.Value;

                    // Varyant kendi fiyatını dayatabiliyor (AbsolutePrice) ya da eksi PriceDelta
                    // ile sıfıra indirebiliyor — üstteki genel kontrol bunu görmez.
                    if (BasketValidator.ValidateSellablePrice(variantPrice ?? products.B2Csatisfiyati) == false)
                    {
                        return Json(new { isSuccess = false, message = "Bu seçenek için fiyat alınız — sepete eklenemez." });
                    }

                    var productsCopy = new GioNextB2C.Db.Entities.Concrete.Products
                    {
                        ID = products.ID,
                        stokKodu = products.stokKodu,
                        stokAciklamasi = products.stokAciklamasi,
                        StokAciklamaB2C = products.StokAciklamaB2C,
                        B2Csatisfiyati = variantPrice ?? products.B2Csatisfiyati,
                        B2CMaxMiktar = products.B2CMaxMiktar,
                        StokBakiye = products.StokBakiye,
                        olcuBirimi1 = products.olcuBirimi1,
                        KategoriID = products.KategoriID,
                        KategoriAdi = products.KategoriAdi,
                        marka = products.marka,
                        barkod1 = products.barkod1,
                        Aciklama = products.Aciklama
                    };
                    _basketService.AddToBasketWithVariant(basket, productsCopy, q2, variantId, summary, variantPrice);
                    _basketSessionService.SetBasket(basket);
                    return Json(new { isSuccess = true });
                }
            }

            _basketService.AddToBasket(basket, products, q2);
            _basketSessionService.SetBasket(basket);

            return Json(new { isSuccess = true });
        }

        /// <summary>Variant'tan kullanıcı dostu özet üretir: "Beden: M · Renk: Mavi · 38".</summary>
        private static string BuildVariantSummary(GioNextB2C.Db.Entities.Concrete.ProductVariant v)
        {
            var parts = new System.Collections.Generic.List<string>();
            if (!string.IsNullOrEmpty(v.ApparelSize)) parts.Add("Beden: " + v.ApparelSize);
            if (v.ShoeSize.HasValue) parts.Add("Numara: " + (v.ShoeSize.Value % 1 == 0 ? ((int)v.ShoeSize.Value).ToString() : v.ShoeSize.Value.ToString("0.0")));
            if (!string.IsNullOrEmpty(v.SizeLabel)) parts.Add(v.SizeLabel);
            if (!string.IsNullOrEmpty(v.ColorLabel)) parts.Add("Renk: " + v.ColorLabel);
            if (!string.IsNullOrEmpty(v.Material)) parts.Add(v.Material);
            return string.Join(" · ", parts);
        }

        [HttpPost]
        [Route("basketazalt/{url=/}")]
        public JsonResult BasketAzalt(int productId, decimal quantity, string url, string arama)
        {
            var products = _productService.GetByID(productId);
            var basket = _basketSessionService.GetBasket();
            _basketService.AzaltToBasket(basket, products, quantity);
            _basketSessionService.SetBasket(basket);

            basket = _basketSessionService.GetBasket();
            if (basket.Basketlines.FirstOrDefault(x => x.ProductsBasket.ID == productId).Quantity <= 0)
            {
                _basketService.DeleteToBasket(basket, productId);
                _basketSessionService.SetBasket(basket);
            }

            return Json(new { isSuccess = true });
        }

        [Route("home/sepetget")]
        public ActionResult SepetGet()
        {
            var model = new CartSummaryViewModel();
            model.Basket = _basketSessionService.GetBasket();

            return View(model: model);
        }

        [Route("home/sepetgetmobile")]
        public ActionResult SepetGetMobile()
        {
            var model = new CartSummaryViewModel();
            model.Basket = _basketSessionService.GetBasket();

            return View(model: model);
        }

        [Route("basketdelete")]
        public ActionResult BasketDelete(int productId)
        {
            var basket2 = _basketSessionService.GetBasket();
            _basketService.DeleteToBasket(basket2, productId);
            _basketSessionService.SetBasket(basket2);

            return RedirectToAction("cart", "basket");
        }

        [Route("sepetbosalt")]
        public ActionResult BasketBosalt()
        {
            var basket2 = _basketSessionService.GetBasket();

            _basketService.BosaltToBasket(basket2);
            _basketSessionService.SetBasket(basket2);

            return RedirectToAction("cart", "basket");
        }

        [Route("basketdeleteajax")]
        public JsonResult BasketDeleteAjax(int productId)
        {
            var products = _productService.GetByID(productId);
            var basket2 = _basketSessionService.GetBasket();
            _basketService.DeleteToBasket(basket2, productId);
            _basketSessionService.SetBasket(basket2);

            return Json("Ürün Silindi");
        }

        public IActionResult CartViewComponent()
        {
            return ViewComponent("Cart");
        }

        [HttpGet]
        [Route("home/cart")]
        [Route("basket/cart")]
        [Route("cart")]
        public ActionResult CartList()
        {
            var basket = _basketSessionService.GetBasket();
            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            {
                Basket = basket
            };
            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                ViewBag.seotitle = "Sepetiniz -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.Teslimat = seo.TeslimatSaat;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
                ViewBag.AltLimit = seo.AALimit;
            }

            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            foreach (var kargo in cartSummary.KargoLsit)
            {
                ViewBag.KargoFiyat = Convert.ToDecimal(kargo.KargoFiyat);
            }

            //adres actionundaki validasyon sonrasında buraya gelmiş olabilir
            if (TempData["InfoMessage"] != null)
            {
                ViewBag.InfoMessage = TempData["InfoMessage"].ToString();
                TempData.Remove("InfoMessage");
            }

            return View(cartSummary);
        }

        [Route("adress")]
        public ActionResult Address()
        {
            if (HttpContext.Session.GetString("userid") == null)
            {
                return RedirectToAction("uyeol", "Account");
            }

            return RedirectToAction("UserAdd", "Account");
        }

        /// <summary>
        /// Sepette "Fiyat Alınız" durumunda bir satır var mı.
        ///
        /// BasketAdd artık bunları reddediyor ama session sepeti kalıcı: kural devreye
        /// girmeden önce eklenmiş satırlar hâlâ duruyor olabilir. 0 TL'lik bir satırla
        /// sipariş oluşmasın diye ödeme adımlarının girişinde de kontrol ediyoruz.
        /// </summary>
        private bool SepetteFiyatsizSatirVar(GioNextB2C.Db.Entities.Concrete.Basket basket)
        {
            return basket?.Basketlines != null
                && basket.Basketlines.Any(l => l.ProductsBasket != null
                                            && BasketValidator.ValidateSellablePrice(l.ProductsBasket.B2Csatisfiyati) == false);
        }

        /// <summary>
        /// Sepette artık vitrinde OLMAYAN bir satır var mı (kanal bayrağı kapatılmış ya da
        /// markası pasife alınmış).
        ///
        /// Sepet oturumda serileşmiş bir ürün kopyası tutuyor ve satır bir daha
        /// veritabanından okunmuyor; yani müşteri sepete koyduktan sonra marka pasife
        /// alınırsa satır yerinde kalır. Satırı sessizce silmek de sessizce sipariş almak
        /// da yanlış — ödeme adımında açık bir uyarıyla durduruluyor.
        /// </summary>
        private bool SepetteGorunmeyenSatirVar(GioNextB2C.Db.Entities.Concrete.Basket basket)
        {
            if (basket?.Basketlines == null || basket.Basketlines.Count == 0) return false;

            var ids = basket.Basketlines
                .Where(l => l.ProductsBasket != null)
                .Select(l => l.ProductsBasket.ID)
                .Distinct()
                .ToList();
            if (ids.Count == 0) return false;

            // Tek sorguda: görünür olanların kimlikleri
            var gorunur = db.Products.Visible(db)
                .Where(p => ids.Contains(p.ID))
                .Select(p => p.ID)
                .ToList();

            return ids.Any(id => !gorunur.Contains(id));
        }

        [HttpGet]
        [Route("adres/{id?}")]
        public ActionResult Address(int id)
        {
            if (HttpContext.Session.GetString("userid") == null)
            {
                return RedirectToAction("uyeol", "Account");
            }

            if (SepetteFiyatsizSatirVar(_basketSessionService.GetBasket()))
            {
                TempData["mesaj"] = "Sepetinizde fiyatı belirlenmemiş bir ürün var. Sipariş verebilmek için lütfen o ürünü sepetten çıkarın ya da fiyat için bizimle iletişime geçin.";
                return RedirectToAction("CartList", "Basket");
            }

            // Sepete girdikten sonra satıştan çekilmiş (ya da markası pasife alınmış) satır
            if (SepetteGorunmeyenSatirVar(_basketSessionService.GetBasket()))
            {
                TempData["mesaj"] = "Sepetinizdeki bir ürün şu anda satışta değil. Sipariş verebilmek için lütfen o ürünü sepetten çıkarın.";
                return RedirectToAction("CartList", "Basket");
            }

            var uye = id;
            var basket = _basketSessionService.GetBasket();
            var savedUser = (from up in db.User where up.ID == uye select up).FirstOrDefault();
            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            {
                Basket = basket,
                User = savedUser
            };

            var setting = (from i in db.Settings select i).FirstOrDefault();

            if (setting != null && setting.TeslimatSaat == 1)
            {
                if (BasketValidator.ValidateDeliveryTime(cartSummary.User.TeslimatTarihi, cartSummary.User.TeslimatSaati) == false)
                {
                    TempData["InfoMessage"] = "Geçmiş tarihe ait sipariş veremezsiniz";
                    return RedirectToAction("CartList");
                }
            }


            cartSummary.UserList = (from u in db.User where u.ID == uye select u).ToList();
            cartSummary.DistrictList = (from d in db.District select d).ToList();
            cartSummary.CityList = (from c in db.City select c).ToList();
            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                ViewBag.seotitle = "Adres -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;

                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.AltLimit = seo.AALimit;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
                ViewBag.AltLimit = seo.AALimit;
            }

            ViewBag.KargoFiyat = decimal.Zero;
            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            foreach (var kargo in cartSummary.KargoLsit)
            {
                ViewBag.KargoFiyat = Convert.ToDecimal(kargo.KargoFiyat);
            }

            // Faz D — Kullanıcının kayıtlı il/ilçesi varsa ShippingCalculator ile dinamik fiyatı set et
            if (savedUser != null && savedUser.UserILId.HasValue && basket?.Basketlines?.Any() == true)
            {
                try
                {
                    var calc = new Services.ShippingCalculator();
                    var productIds = basket.Basketlines.Select(b => b.ProductsBasket.ID).Distinct();
                    var quote = calc.CalculateForBasketAsync(productIds, savedUser.UserILId, savedUser.UserIlceId, basket.Total).GetAwaiter().GetResult();
                    if (quote != null && quote.CanShip && quote.Price.HasValue)
                    {
                        ViewBag.KargoFiyat = quote.Price.Value;
                    }
                    else if (quote != null && !quote.CanShip)
                    {
                        ViewBag.ShipBlocked = true;
                        ViewBag.ShipBlockReason = quote.Reason;
                    }
                }
                catch { /* sessizce eski statik fiyatı kullan */ }
            }

            return View(cartSummary);
        }

        [HttpPost]
        [Route("adres/{id?}")]
        public ActionResult Address(User user, int id)
        {
            if (HttpContext.Session.GetString("userid") == null)
            {
                return RedirectToAction("uyeol", "Account");
            }

            var ay3 = DateTime.Now.Month;
            var tarih2 = DateTime.Now.Day + "." + ay3 + "." + DateTime.Now.Year;
            var uye = id;
            var basket = _basketSessionService.GetBasket();
            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            {
                Basket = basket
            };

            cartSummary.User = (from up in db.User where up.ID == uye select up).FirstOrDefault();
            cartSummary.User.TC = user.TC;
            cartSummary.User.UserName = user.UserName;
            cartSummary.User.UserAddressAciklama = user.UserAddressAciklama;
            cartSummary.User.UserEmail = user.UserEmail;
            cartSummary.User.UserPhone = user.UserPhone;
            cartSummary.User.UserAddress = user.UserAddress;
            cartSummary.User.UserPostCode = user.UserPostCode;
            cartSummary.User.UserIlceId = user.UserIlceId;
            cartSummary.User.UserILId = user.UserILId;
            cartSummary.User.TC2 = user.TC2;
            cartSummary.User.UserName2 = user.UserName2;
            cartSummary.User.UserAddressAciklama2 = user.UserAddressAciklama2;
            cartSummary.User.UserEmail2 = user.UserEmail2;
            cartSummary.User.UserPhone2 = user.UserPhone2;
            cartSummary.User.UserAddress2 = user.UserAddress2;
            cartSummary.User.UserPostCode2 = user.UserPostCode2;
            cartSummary.User.UserIlceId2 = user.UserIlceId2;
            cartSummary.User.UserILId2 = user.UserILId2;

            db.SaveChanges();

            cartSummary.UserList = (from u in db.User where u.ID == uye select u).ToList();
            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                ViewBag.seotitle = "Adres -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
                ViewBag.AltLimit = seo.AALimit;
            }
            string Il = "";
            string Ilce = "";
            cartSummary.DistrictList = (from d in db.District select d).ToList();
            var ilcebul = db.District.Where(x => x.DistrictID == user.UserIlceId).ToList();
            var ilbul = db.City.Where(x => x.CityID == user.UserILId).ToList();
            cartSummary.CityList = (from c in db.City select c).ToList();
            foreach (var ilbas in ilbul)
            {
                Il = ilbas.CityName;
            }
            foreach (var ilcebas in ilcebul)
            {
                Ilce = ilcebas.DistrictName;
            }

            string Ad = "";
            string Soyad = "";
            string[] parcala = user.UserName.Split(' ');
            if (parcala.Count() > 1)
            {
                string bas = parcala[0];
                string bas2 = parcala[1];
                Ad = bas.ToString();
                Soyad = bas2.ToString();
            }
            if (parcala.Count() <= 0)
            {
                Ad = user.UserName;
                Soyad = user.UserName;
            }
            string HesapKodu = user.ID.ToString();

            string Posta = user.UserEmail;
            string TelKod1 = user.UserPhone.Replace(" ", "");
            string AcilisTarihi = tarih2;

            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            foreach (var kargo in cartSummary.KargoLsit)
            {
                ViewBag.KargoFiyat = Convert.ToDecimal(kargo.KargoFiyat);
            }

            return View(cartSummary);
        }

        [Route("odeme/kart")]
        public ActionResult Payment(Order orders, int id)
        {
            try
            {
                if (SepetteFiyatsizSatirVar(_basketSessionService.GetBasket()))
                {
                    TempData["mesaj"] = "Sepetinizde fiyatı belirlenmemiş bir ürün var. Sipariş oluşturulamadı.";
                    return RedirectToAction("CartList", "Basket");
                }

                // ID kontrolü
                if (id <= 0)
                {
                    ViewBag.error = "Geçersiz kullanıcı ID. Lütfen adres sayfasından tekrar deneyiniz.";
                    var cartSummaryError = new CartSummaryViewModel { Basket = _basketSessionService.GetBasket() };
                    return View(cartSummaryError);
                }

                var basket = _basketSessionService.GetBasket();
                CartSummaryViewModel cartSummary = new CartSummaryViewModel
                {
                    Basket = basket
                };

                // Sepet boş kontrolü (erken kontrol)
                if (basket == null || basket.Basketlines == null || basket.Basketlines.Count == 0)
                {
                    ViewBag.error = "Sepetiniz boş. Lütfen önce ürün ekleyiniz.";
                    return View(cartSummary);
                }

            string apikey = "null";
            string secretkey = "null";
            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                ViewBag.seotitle = "Ödeme -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;

                apikey = seo.ApiKey;
                secretkey = seo.SecretKey;
                ViewBag.SiteAdi = seo.SiteAddress;
                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
                ViewBag.AltLimit = seo.AALimit;
            }

                // API Key kontrolü
                if (string.IsNullOrEmpty(apikey) || apikey == "null" || string.IsNullOrEmpty(secretkey) || secretkey == "null")
                {
                    ViewBag.error = "Ödeme sistemi yapılandırması eksik. Lütfen yönetici ile iletişime geçiniz.";
                    return View(cartSummary);
                }

            Options options = new Options();
            options.ApiKey = apikey;
            options.SecretKey = secretkey;
            options.BaseUrl = "https://api.iyzipay.com";

                Random rand4 = new Random();
                int number4 = rand4.Next(0, 1000);
                Random rand5 = new Random();
                int number5 = rand5.Next(1001, 50000);
                Random rand6 = new Random();
                int number6 = rand6.Next(500, 100000);
                var dnid = number4 + number5;
                var ay = DateTime.Now.Month;
                int ay2 = ay;
                int cikar = Convert.ToInt32(DateTime.Now.Day) - 1;
                var tarih2 = DateTime.Now.Day + "-" + ay2 + "-" + DateTime.Now.Year;
                var tarih = Convert.ToString(tarih2);
                var ip = HttpContext.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress?.ToString();

                cartSummary.UserList = (from users in db.User where users.ID == id select users).ToList();
                
                // Kullanıcı kontrolü
                if (cartSummary.UserList == null || cartSummary.UserList.Count == 0)
                {
                    ViewBag.error = "Kullanıcı bilgileri bulunamadı. Lütfen adres bilgilerinizi kontrol ediniz.";
                    return View(cartSummary);
                }
                string cityName = "";
                foreach (var user in cartSummary.UserList)
                {
                    ViewBag.name = user.UserName;
                    ViewBag.email = user.UserEmail;
                    ViewBag.phone = user.UserPhone;
                    ViewBag.ordernumber = user.ID + "NS" + number6;
                    ViewBag.il = user.UserILId;
                    ViewBag.postcode = user.UserPostCode;
                    ViewBag.tc = user.TC;
                    ViewBag.adress = user.UserAddress;
                    ViewBag.usid = user.ID;

                    // Şehir adını al (Iyzico API'si şehir adını Türkçe karakterlerle birlikte kabul eder)
                    if (user.UserILId.HasValue)
                    {
                        var city = db.City.FirstOrDefault(x => x.CityID == user.UserILId.Value);
                        if (city != null && !string.IsNullOrEmpty(city.CityName))
                        {
                            cityName = city.CityName.Trim();
                        }
                    }
                }
                // userId'yi güvenli şekilde al
                int userId = 0;
                foreach (var cek in cartSummary.UserList)
                {
                    ViewBag.ordernumber = cek.ID + "NS" + number6;
                    ViewBag.usid = cek.ID;
                    userId = cek.ID;
                    break; // İlk kullanıcıyı al
                }
                
                if (userId <= 0)
                {
                    ViewBag.error = "Geçersiz kullanıcı bilgisi. Lütfen adres sayfasından tekrar deneyiniz.";
                    return View(cartSummary);
                }
                cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
                foreach (var kargo in cartSummary.KargoLsit)
                {
                    ViewBag.KargoFiyat = Convert.ToDecimal(kargo.KargoFiyat);
                }

                // Eşik decimal; Convert.ToInt32 kuruşu kırpıyordu ve sepet sayfasının vaadiyle
                // ödeme adımının hesabı ondalıklı eşiklerde çelişebiliyordu.
                decimal ucretsizkargo = Convert.ToDecimal(ViewBag.UcretsizKargo);
                double kargogoster = 0.00;
                if (ucretsizkargo <= cartSummary.Basket.Total)
                {
                    kargogoster = 0.00;
                }
                if (Convert.ToDecimal(ucretsizkargo) > cartSummary.Basket.Total)
                {
                    string cevir = Convert.ToString(ViewBag.KargoFiyat);
                    kargogoster = Convert.ToDouble(cevir);
                }

                double kargofiyat = Convert.ToDouble(kargogoster);
                CreateCheckoutFormInitializeRequest request = new CreateCheckoutFormInitializeRequest();
                var fiyatc = Convert.ToDouble(cartSummary.Basket.Total);
                var fiyatc2 = Convert.ToDouble(cartSummary.Basket.Total) + kargofiyat;
                request.Locale = Locale.TR.ToString();
                request.ConversationId = dnid.ToString();
                request.Price = Convert.ToString(fiyatc.ToString().Replace(",", "."));
                request.PaidPrice = Convert.ToString(fiyatc2.ToString().Replace(",", "."));
                request.Currency = Currency.TRY.ToString();
                request.BasketId = userId.ToString();
                request.PaymentGroup = PaymentGroup.PRODUCT.ToString();
                
                // Callback URL'yi HTTPS'e çevir (Iyzico HTTPS gerektirir)
                string callbackUrl = ViewBag.SiteAdi != null ? ViewBag.SiteAdi.ToString() : "";
                if (!string.IsNullOrEmpty(callbackUrl))
                {
                    // HTTP ise HTTPS'e çevir
                    if (callbackUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                    {
                        callbackUrl = callbackUrl.Replace("http://", "https://", StringComparison.OrdinalIgnoreCase);
                    }
                    // Eğer protokol yoksa HTTPS ekle
                    else if (!callbackUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase) && !callbackUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
                    {
                        callbackUrl = "https://" + callbackUrl;
                    }
                }
                request.CallbackUrl = callbackUrl + "/onay" + "?userId=" + userId + "&orderNumber=" + ViewBag.ordernumber;

                List<int> enabledInstallments = new List<int>();
                enabledInstallments.Add(2);
                enabledInstallments.Add(3);
                enabledInstallments.Add(6);
                enabledInstallments.Add(9);
                request.EnabledInstallments = enabledInstallments;

                Buyer buyer = new Buyer();
                buyer.Id = Convert.ToString(userId);
                buyer.Name = ViewBag.name;
                buyer.Surname = ViewBag.name;
                buyer.GsmNumber = ViewBag.phone;
                buyer.Email = ViewBag.email;
                buyer.IdentityNumber = "11111111111";
                buyer.LastLoginDate = "2015-04-21 15:12:09";
                buyer.RegistrationDate = "2013-04-21 15:12:09";
                buyer.RegistrationAddress = ViewBag.adress;
                buyer.Ip = ip;
                buyer.City = !string.IsNullOrEmpty(cityName) ? cityName : "Istanbul";
                buyer.Country = "Turkey";
                buyer.ZipCode = Convert.ToString(ViewBag.postcode);
                request.Buyer = buyer;

                Address shippingAddress = new Address();
                shippingAddress.ContactName = ViewBag.name;
                shippingAddress.City = !string.IsNullOrEmpty(cityName) ? cityName : "Istanbul";
                shippingAddress.Country = "Turkey";
                shippingAddress.Description = ViewBag.adress;
                shippingAddress.ZipCode = Convert.ToString(ViewBag.postcode);
                request.ShippingAddress = shippingAddress;

                Address billingAddress = new Address();
                billingAddress.ContactName = ViewBag.name;
                billingAddress.City = !string.IsNullOrEmpty(cityName) ? cityName : "Istanbul";
                billingAddress.Country = "Turkey";
                billingAddress.Description = ViewBag.adress;
                billingAddress.ZipCode = Convert.ToString(ViewBag.postcode);
                request.BillingAddress = billingAddress;

                List<BasketItem> basketItems = new List<BasketItem>();
                foreach (var item in cartSummary.Basket.Basketlines)
                {
                    BasketItem firstBasketItem = new BasketItem();
                    var sonuc = item.ProductsBasket.B2Csatisfiyati * item.Quantity;
                    var sonuc2 = sonuc;
                    firstBasketItem.Id = item.ProductsBasket.stokKodu;
                    firstBasketItem.Name = item.ProductsBasket.stokAciklamasi;
                    firstBasketItem.Category1 = !string.IsNullOrEmpty(item.ProductsBasket.KategoriAdi) ? item.ProductsBasket.KategoriAdi : "kategori 1";
                    firstBasketItem.Category2 = !string.IsNullOrEmpty(item.ProductsBasket.KategoriAdi2) ? item.ProductsBasket.KategoriAdi2 : "kategori 2";
                    firstBasketItem.ItemType = BasketItemType.PHYSICAL.ToString();
                    firstBasketItem.Price = sonuc2.ToString().Replace(",", @".");

                    basketItems.Add(firstBasketItem);
                }
                request.BasketItems = basketItems;
                CheckoutFormInitialize checkoutFormInitialize = CheckoutFormInitialize.Create(request, options);
                
                // iyzico'dan hata döndüyse
                if (!string.IsNullOrEmpty(checkoutFormInitialize.ErrorMessage))
                {
                    ViewBag.error = "Ödeme sistemi hatası: " + checkoutFormInitialize.ErrorMessage;
                    return View(cartSummary);
                }

                // Token kontrolü
                if (string.IsNullOrEmpty(checkoutFormInitialize.Token))
                {
                    ViewBag.error = "Ödeme formu oluşturulamadı. Token alınamadı. Lütfen tekrar deneyiniz.";
                    return View(cartSummary);
                }

                // CheckoutFormContent kontrolü
                if (string.IsNullOrEmpty(checkoutFormInitialize.CheckoutFormContent))
                {
                    ViewBag.error = "Ödeme formu içeriği oluşturulamadı. Lütfen tekrar deneyiniz.";
                    return View(cartSummary);
                }
                
                // View'da küçük harf kullanıldığı için küçük harf ile set ediyoruz
                ViewBag.iyzico = checkoutFormInitialize.CheckoutFormContent; //View Dönüş yapılan yer, Burada farklı yöntemler ile View gönderim yapabilirsiniz.

                foreach (var item in cartSummary.Basket.Basketlines)
                {
                    BasketLine basketLine = new BasketLine();
                    basketLine.ProductId = item.ProductsBasket.ID;
                    basketLine.UserId = userId;
                    basketLine.OrderNumber = ViewBag.ordernumber;
                    basketLine.Quantity = item.Quantity;
                    basketLine.Price = item.ProductsBasket.B2Csatisfiyati;
                    basketLine.IsPayed = false;
                    basketLine.IyzicoToken = checkoutFormInitialize.Token;
                    basketLine.CreateDate = DateTime.Now;

                    _basketLineService.Add(basketLine);
                }

                return View(cartSummary);
            }
            catch (Exception ex)
            {
                // Hata durumunda loglama yapılabilir
                ViewBag.error = "Bir hata oluştu: " + ex.Message;
                var cartSummaryError = new CartSummaryViewModel { Basket = _basketSessionService.GetBasket() };
                return View(cartSummaryError);
            }
        }

        [Route("onay")]
        public ActionResult Result(int userId, string orderNumber)
        {
            List<BasketLine> basketLines = _basketLineService.GetAll(x => x.OrderNumber == orderNumber && x.UserId == userId && x.IsPayed == false);
            string iyzicoToken = null;
            if (basketLines.Any())
            {
                iyzicoToken = basketLines[0].IyzicoToken;
            }

            CartSummaryViewModel cartSummary = new CartSummaryViewModel();
            string apikey = null;
            string secretkey = null;

            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                apikey = seo.ApiKey;
                secretkey = seo.SecretKey;
            }

            Options options = new Options();
            options.ApiKey = apikey;
            options.SecretKey = secretkey;
            options.BaseUrl = "https://api.iyzipay.com";

            RetrieveCheckoutFormRequest request = new RetrieveCheckoutFormRequest();
            request.Token = iyzicoToken;
            CheckoutForm checkoutForm = CheckoutForm.Retrieve(request, options);
            if (checkoutForm.PaymentStatus == "SUCCESS")
            {
                foreach (var basketLine in basketLines)
                {
                    basketLine.IsPayed = true;
                    basketLine.PaymentStatus = checkoutForm.PaymentStatus;
                    basketLine.LastModifyDate = DateTime.Now;
                    _basketLineService.Update(basketLine);
                }

                Task.Run(() =>
                {
                    var addresses = _orderMailAddressService.GetAll(x => x.IsActive);
                    MailHelper.SendMail(_mailLogService, "Natra B2C Sipariş Bilgisi", StringHelper.GetOrderInfoSubject(orderNumber), addresses.Select(x => x.MailAddress).ToList());

                });

                return RedirectToAction("paymentsuccess", "Home", new { userId = userId, orderNumber = orderNumber });
            }
            if (checkoutForm.PaymentStatus != "SUCCESS")
            {
                foreach (var basketLine in basketLines)
                {
                    basketLine.IsPayed = false;
                    basketLine.PaymentStatus = checkoutForm.PaymentStatus;
                    basketLine.LastModifyDate = DateTime.Now;
                    _basketLineService.Update(basketLine);
                }
                TempData.Add("mesaj", "Ödeme Gerçekleştirilemedi Lütfen Bankanız İle İletişime Geçin.");
                return RedirectToAction("cart");
            }

            return View();
        }

        [Route("odeme/kapida")]
        public ActionResult Kapida(int id)
        {
            var basket = _basketSessionService.GetBasket();
            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            {
                Basket = basket
            };

            ViewBag.KargoFiyat = 0;
            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            foreach (var kargo in cartSummary.KargoLsit)
            {
                ViewBag.KargoFiyat = kargo.KargoFiyat;
                ViewBag.KapidaOdeme = kargo.KapidaOdeme;
            }

            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                ViewBag.seotitle = "Kapıda Ödeme-" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;

                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
                ViewBag.AltLimit = seo.AALimit;
            }

            Random rand4 = new Random();
            int number4 = rand4.Next(0, 1000);
            Random rand5 = new Random();
            int number5 = rand5.Next(1001, 50000);
            Random rand6 = new Random();
            int number6 = rand6.Next(500, 100000);
            var dnid = number4 + number5;
            var ay = DateTime.Now.Month;
            int ay2 = ay;
            int cikar = Convert.ToInt32(DateTime.Now.Day) - 1;
            var tarih2 = DateTime.Now.Year + "-" + ay2 + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + "-" + DateTime.Now.Minute + "-" + DateTime.Now.Second;
            var tarih = Convert.ToString(tarih2);
            var ip = HttpContext.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress?.ToString();

            cartSummary.UserList = (from users in db.User where users.ID == id select users).ToList();
            foreach (var cek in cartSummary.UserList)
            {
                ViewBag.name = cek.UserName;
                ViewBag.email = cek.UserEmail;
                ViewBag.phone = cek.UserPhone;
                ViewBag.ordernumber = cek.ID + "NS" + number6;
                ViewBag.il = cek.UserILId;
                ViewBag.postcode = cek.UserPostCode;
                ViewBag.tc = cek.TC;
                ViewBag.adres = cek.UserAddress;
                ViewBag.usid = cek.ID;
            }
            var sepeid = ViewBag.usid;

            return View(cartSummary);
        }

        [Route("Kapidaode")]
        public ActionResult KapidaOde(int id, decimal cargoAmount)
        {
            var basket = _basketSessionService.GetBasket();

            if (SepetteFiyatsizSatirVar(basket))
            {
                TempData["mesaj"] = "Sepetinizde fiyatı belirlenmemiş bir ürün var. Sipariş oluşturulamadı.";
                return RedirectToAction("CartList", "Basket");
            }

            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            {
                Basket = basket
            };

            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
            }
            var controlid = id;

            Random rand4 = new Random();
            int number4 = rand4.Next(0, 1000);
            Random rand5 = new Random();
            int number5 = rand5.Next(1001, 50000);
            Random rand6 = new Random();
            int number6 = rand6.Next(500, 100000);
            var dnid = number4 + number5;
            var ay = DateTime.Now.Month;
            DateTime dt = DateTime.Now;
            var tarih3 = dt.ToString("yyyy-MM-dd HH:mm:ss");
            var ip = HttpContext.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress?.ToString();

            cartSummary.UserList = (from users in db.User where users.ID == controlid select users).ToList();
            foreach (var cek in cartSummary.UserList)
            {
                ViewBag.ordernumber = cek.ID + "NS" + number6;
                ViewBag.usid = cek.ID;
            }
            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            foreach (var kargo in cartSummary.KargoLsit)
            {
                ViewBag.KargoFiyat = Convert.ToDecimal(kargo.KargoFiyat);
            }

            OrderViewModel firstBasketItem = new OrderViewModel();            
            foreach (var kdvbul in cartSummary.Basket.Basketlines)
            {
                decimal brutTutar = 0;
                decimal netTutar = 0;
                decimal kdvToplam = 0;
                brutTutar = kdvbul.Quantity * kdvbul.ProductsBasket.B2Csatisfiyati / (1 + Convert.ToDecimal(kdvbul.ProductsBasket.SatisKDV / 100));
                netTutar = kdvbul.Quantity * kdvbul.ProductsBasket.B2Csatisfiyati / (1 + Convert.ToDecimal(kdvbul.ProductsBasket.SatisKDV) / 100);
                kdvToplam = netTutar * Convert.ToDecimal(kdvbul.ProductsBasket.SatisKDV) / 100;
            }

            cartSummary.UserList = (from u in db.User where u.ID == controlid select u).ToList();
            var fiyatc2 = cartSummary.Basket.Total + cargoAmount;
            int artan = Convert.ToInt32(ViewBag.arttir2) + 1;

            OrderH orderH = new OrderH();
            orderH.BelgeNo = "0";
            orderH.RecDate = DateTime.Now;
            orderH.EvrakNo = "0";
            orderH.BelgeTuru = "0";
            orderH.Total = fiyatc2;
            orderH.KargoBedel = cargoAmount;
            orderH.KapidaOdemeBedel = cargoAmount;
            orderH.OrderNumber = ViewBag.ordernumber;
            orderH.Status = 1;
            orderH.NatraStatus = 0;
            db.OrderH.Add(orderH);
            db.SaveChanges();

            string controlnumber = Convert.ToString(ViewBag.ordernumber);
            int count = 0;
            foreach (var item in cartSummary.Basket.Basketlines)
            {
                count++;
                firstBasketItem.OrderList = (from i in db.Order.OrderByDescending(x => x.OrderHId) select i).Take(1).ToList();
                foreach (var c in firstBasketItem.OrderList)
                {
                    ViewBag.arttir = c.OrderHId;
                }
                var dfiyat = item.ProductsBasket.B2Csatisfiyati;
                int artan2 = Convert.ToInt32(ViewBag.arttir) + 1;

                Order order = new Order();
                order.ProductID = item.ProductsBasket.ID;
                order.Quantiy = item.Quantity;
                order.Price = dfiyat;
                order.UserID = controlid;
                order.AddedDate = DateTime.Now;
                order.OrderNumber = ViewBag.ordernumber;
                order.PaymentType = 1;
                order.Kargo = cargoAmount;
                order.Status = 1;
                order.OrderHId = orderH.Id;
                order.EkBedel = decimal.Zero;
                order.Ip = ip;
                order.ProductVariantId = item.ProductVariantId;
                order.VariantSummary = item.VariantSummary;

                db.Order.Add(order);
                db.SaveChanges();
            }

            try { Task.Run(() => _puanService.SiparistenPuanKazandir(orderH.Id)).Wait(); } catch { }
            try { Task.Run(() => _orderNotify.NotifyNewOrderAsync(orderH.Id)); } catch { }

            Task.Run(() =>
            {
                var addresses = _orderMailAddressService.GetAll(x => x.IsActive);
                MailHelper.SendMail(_mailLogService, "Natra B2C Sipariş Bilgisi", StringHelper.GetOrderInfoSubject(ViewBag.ordernumber), addresses.Select(x => x.MailAddress).ToList());
            });

            var basket2 = _basketSessionService.GetBasket();
            _basketService.BosaltToBasket(basket2);
            _basketSessionService.SetBasket(basket2);
            return RedirectToAction("Tesekkurler", "");
        }

        [Route("odeme/havale")]
        public ActionResult Havale(int id)
        {
            var basket = _basketSessionService.GetBasket();
            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            {
                Basket = basket
            };
            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                ViewBag.seotitle = "Havale/EFT İle Ödeme -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;

                ViewBag.MenuLimit = seo.MenuLimit;
                ViewBag.KatLimit = seo.AnsayfaKatLimit;
                ViewBag.UcretsizKargo = seo.UcretsizKargo;
                ViewBag.SayfadaGoster = seo.SayfadaGoster;
                ViewBag.AltLimit = seo.AALimit;
            }

            Random rand4 = new Random();
            int number4 = rand4.Next(0, 1000);
            Random rand5 = new Random();
            int number5 = rand5.Next(1001, 50000);
            Random rand6 = new Random();
            int number6 = rand6.Next(500, 100000);
            var dnid = number4 + number5;
            var ay = DateTime.Now.Month;
            int ay2 = ay;
            int cikar = Convert.ToInt32(DateTime.Now.Day) - 1;
            var tarih2 = DateTime.Now.Year + "-" + ay2 + "-" + DateTime.Now.Day + " " + DateTime.Now.Hour + "-" + DateTime.Now.Minute + "-" + DateTime.Now.Second;
            var tarih = Convert.ToString(tarih2);
            var ip = HttpContext.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress?.ToString();
            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            foreach (var kargo in cartSummary.KargoLsit)
            {
                ViewBag.KargoFiyat = Convert.ToDecimal(kargo.KargoFiyat);
                ViewBag.KapidaOdeme = Convert.ToDecimal(kargo.KapidaOdeme);
            }

            cartSummary.BankList = (from b in db.Bank select b).ToList();
            cartSummary.UserList = (from users in db.User where users.ID == id select users).ToList();
            foreach (var cek in cartSummary.UserList)
            {
                ViewBag.name = cek.UserName;
                ViewBag.email = cek.UserEmail;
                ViewBag.phone = cek.UserPhone;
                ViewBag.ordernumber = cek.ID + "NS" + number6;
                ViewBag.il = cek.UserILId;
                ViewBag.postcode = cek.UserPostCode;
                ViewBag.tc = cek.TC;
                ViewBag.adres = cek.UserAddress;
                ViewBag.usid = cek.ID;
            }
            var sepeid = ViewBag.usid;
            return View(cartSummary);
        }

        [Route("havaleodeme")]
        public ActionResult HavaleOdeme(int id, decimal cargoAmount)
        {
            var basket = _basketSessionService.GetBasket();

            if (SepetteFiyatsizSatirVar(basket))
            {
                TempData["mesaj"] = "Sepetinizde fiyatı belirlenmemiş bir ürün var. Sipariş oluşturulamadı.";
                return RedirectToAction("CartList", "Basket");
            }

            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            {
                Basket = basket
            };

            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            var controlid = id;

            Random rand4 = new Random();
            int number4 = rand4.Next(0, 1000);
            Random rand5 = new Random();
            int number5 = rand5.Next(1001, 50000);
            Random rand6 = new Random();
            int number6 = rand6.Next(500, 100000);
            var dnid = number4 + number5;
            var ay = DateTime.Now.Month;
            string ay2 = "0" + ay;
            var tarih2 = DateTime.Now.Day + "-" + ay2 + "-" + DateTime.Now.Year;
            var tarih = Convert.ToString(tarih2);
            DateTime dt = DateTime.Now;
            var tarih3 = dt.ToString("yyyy-MM-dd HH:mm:ss");
            var ip = HttpContext.Features.Get<IHttpConnectionFeature>()?.RemoteIpAddress?.ToString();

            cartSummary.UserList = (from users in db.User where users.ID == controlid select users).ToList();
            foreach (var cek in cartSummary.UserList)
            {
                ViewBag.ordernumber = cek.ID + "NS" + number6;
                ViewBag.usid = cek.ID;
            }
            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            foreach (var kargo in cartSummary.KargoLsit)
            {
                ViewBag.KargoFiyat = Convert.ToDecimal(kargo.KargoFiyat);
                ViewBag.KapidaOdeme = Convert.ToDecimal(kargo.KapidaOdeme);
            }

            OrderViewModel firstBasketItem = new OrderViewModel();
            foreach (var kdvbul in cartSummary.Basket.Basketlines)
            {
                decimal brutTutar = 0;
                decimal netTutar = 0;
                decimal kdvToplam = 0;
                brutTutar = kdvbul.Quantity * decimal.Parse(kdvbul.ProductsBasket.B2Csatisfiyati.ToString()) / (1 + Convert.ToDecimal(kdvbul.ProductsBasket.SatisKDV) / 100);
                netTutar = kdvbul.Quantity * decimal.Parse(kdvbul.ProductsBasket.B2Csatisfiyati.ToString()) / (1 + Convert.ToDecimal(kdvbul.ProductsBasket.SatisKDV) / 100);
                kdvToplam = netTutar * Convert.ToDecimal(kdvbul.ProductsBasket.SatisKDV) / 100;
            }

            cartSummary.UserList = (from u in db.User where u.ID == controlid select u).ToList();
            var fiyatc2 = cartSummary.Basket.Total + cargoAmount;
            int artan = Convert.ToInt32(ViewBag.arttir2) + 1;

            OrderH orderH = new OrderH();
            orderH.BelgeNo = "0";
            orderH.RecDate = DateTime.Now;
            orderH.EvrakNo = "0";
            orderH.BelgeTuru = "0";
            orderH.Total = fiyatc2;
            orderH.KargoBedel = cargoAmount;
            orderH.KapidaOdemeBedel = decimal.Zero;
            orderH.OrderNumber = ViewBag.ordernumber;
            orderH.Status = 1;
            orderH.NatraStatus = 0;
            db.OrderH.Add(orderH);
            db.SaveChanges();

            string controlnumber = Convert.ToString(ViewBag.ordernumber);
            int count = 0;
            foreach (var item in cartSummary.Basket.Basketlines)
            {
                count++;
                firstBasketItem.OrderList = (from i in db.Order.OrderByDescending(x => x.OrderHId) select i).Take(1).ToList();
                foreach (var c in firstBasketItem.OrderList)
                {
                    ViewBag.arttir = c.OrderHId;
                }

                var dfiyat = item.ProductsBasket.B2Csatisfiyati;
                int artan2 = Convert.ToInt32(ViewBag.arttir) + 1;

                Order order = new Order();
                order.ProductID = item.ProductsBasket.ID;
                order.Quantiy = item.Quantity;
                order.Price = dfiyat;
                order.UserID = controlid;
                order.AddedDate = DateTime.Now;
                order.OrderNumber = ViewBag.ordernumber;
                order.PaymentType = 1;
                order.Kargo = cargoAmount;
                order.Status = 1;
                order.OrderHId = orderH.Id;
                order.EkBedel = decimal.Zero;
                order.Ip = ip;
                order.ProductVariantId = item.ProductVariantId;
                order.VariantSummary = item.VariantSummary;

                db.Order.Add(order);
                db.SaveChanges();
            }

            try { Task.Run(() => _puanService.SiparistenPuanKazandir(orderH.Id)).Wait(); } catch { }
            try { Task.Run(() => _orderNotify.NotifyNewOrderAsync(orderH.Id)); } catch { }

            var basket2 = _basketSessionService.GetBasket();
            _basketService.BosaltToBasket(basket2);
            _basketSessionService.SetBasket(basket2);
            return RedirectToAction("Tesekkurler", "");
        }
    }
}
