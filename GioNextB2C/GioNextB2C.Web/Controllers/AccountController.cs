using Microsoft.AspNetCore.Mvc;
using GioNextB2C.Db.Bussiness.Abstract;
using GioNextB2C.Db.DataAccess.Concrete.EntityFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using GioNextB2C.Db.Entities.Concrete;
using GioNextB2C.Web.Models;
using GioNextB2C.Web.Sevices;
using MySql.Data.MySqlClient;
using System.Data;
using System.Management;

namespace GioNextB2C.Web.Controllers
{
    public class AccountController : Controller
    {
        private IBasketSessionService _basketSessionService;
        private IBasketService _basketService;
        private IHttpContextAccessor _httpContextAccessor;
        NatraDbContext db = new NatraDbContext();
        private IUserService _userService;

        public AccountController(IUserService userService, IHttpContextAccessor httpContextAccessor, IBasketSessionService basketSessionService, IBasketService basketService)
        {
            _userService = userService;
            _httpContextAccessor = httpContextAccessor;
            _basketService = basketService;
            _basketSessionService = basketSessionService;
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

        [Route("account/login")]
        [Route("login")]
        public ActionResult Login(string UserEmail, string UserPassword)
        {
            UserViewModel vm = new UserViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Giriş -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.Theme = seo.Theme;
                ViewBag.MenuLimit = seo.MenuLimit;
            }

            // Dual-hash login: önce V2 (SHA256+salt), sonra V1 (SHA1) fallback
            var userByEmail = (from i in db.User where i.UserEmail == UserEmail select i).FirstOrDefault();
            if (userByEmail != null && Helper.HashHelper.VerifyPasswordDualHash(
                    UserPassword, userByEmail.UserPassword, userByEmail.UserPasswordV2, userByEmail.PasswordSalt))
            {
                if (string.IsNullOrEmpty(userByEmail.UserPasswordV2) || string.IsNullOrEmpty(userByEmail.PasswordSalt))
                {
                    var (hash2, salt2) = Helper.HashHelper.NewPasswordV2(UserPassword);
                    userByEmail.UserPasswordV2 = hash2;
                    userByEmail.PasswordSalt = salt2;
                    userByEmail.LastLoginAt = DateTime.Now;
                    try { db.SaveChanges(); } catch { }
                }
                else
                {
                    userByEmail.LastLoginAt = DateTime.Now;
                    try { db.SaveChanges(); } catch { }
                }
                vm.UserList = new List<User> { userByEmail };
            }
            if (vm.UserList != null && vm.UserList.Count >= 1)
            {
                foreach (var item in vm.UserList)
                {
                    var id = item.ID;
                    string idbas = Convert.ToString(id);
                    HttpContext.Session.SetString("userid", idbas);
                    HttpContext.Session.SetString("username", item.UserName);
                    if (item.UserRole.HasValue)
                        HttpContext.Session.SetString("role", item.UserRole.Value.ToString());
                    return RedirectToAction(ViewBag.Theme, "Home");
                }
            }

            TempData["mesaj2"] = "Lütfen Bilgilerinizi Kontrol Edin";
            return RedirectToAction("Uyeol", "Account");
        }

        [HttpPost]
        [Route("account/passwordchange")]
        [Route("passwordchange")]
        public ActionResult PaswordChange(string UserEmail, string UserPhone, string UserPassword)
        {
            UserViewModel vm = new UserViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Giriş -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;

            }
            vm.UserList = (from i in db.User where i.UserEmail == UserEmail && i.UserPhone == UserPhone select i).ToList();
            if (vm.UserList.Count >= 1)
            {
                foreach (var item in vm.UserList)
                {
                    vm.User = (from u in db.User where u.UserEmail == UserEmail && u.UserPhone == UserPhone select u).FirstOrDefault();
                    var (hash2v, salt2v) = Helper.HashHelper.NewPasswordV2(UserPassword);
                    vm.User.UserPasswordV2 = hash2v;
                    vm.User.PasswordSalt = salt2v;
                    vm.User.UserPassword = null;
                    db.SaveChanges();

                    TempData["mesaj1"] = "Şifre Değiştirme Başarılı";
                    return RedirectToAction("sifremiunuttum", "Account");
                }

            }
            if (vm.UserList.Count <= 0) { TempData["mesaj2"] = "Lütfen Bilgilerinizi Kontrol Edin"; }
            return RedirectToAction("sifremiunuttum", "Account");
        }

        [Route("account/sifremiunuttum")]
        [Route("sifremiunuttum")]
        public ActionResult SifremiUnuttum()
        {
            CartSummaryViewModel vm = new CartSummaryViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Üye Ol - Giriş Yap -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
            }

            return View(vm);
        }

        [Route("logout")]
        public ActionResult Logout()
        {
            HttpContext.Session.Remove("userid");            // Oluşturulan session ismi ile o Session silinir.
            HttpContext.Session.Clear();                     // Session Clear ile de tüm oluşturulanlar silinir.

            return RedirectToAction("uyeol", "Account");
        }
        [Route("adminlogout")]
        public ActionResult AdminLogout()
        {
            HttpContext.Session.Remove("userid");
            HttpContext.Session.Clear();
            Response.Cookies.Delete("nb2c_remember");
            return Redirect("/manager/login");
        }

        [Route("account/uyeol")]
        [Route("uyeol")]
        public ActionResult UserAdd()
        {
            CartSummaryViewModel vm = new CartSummaryViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Üye Ol - Giriş Yap -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
            }

            return View(vm);
        }

        [HttpPost]
        [Route("uyeol")]
        public ActionResult UserAdd(User user)
        {
            UserViewModel vm = new UserViewModel();
            var say = vm.UserList = (from k in db.User where k.UserEmail == user.UserEmail select k).ToList();
            int saydi = Convert.ToInt32(say.Count());
            if (saydi >= 1)
            {
                TempData.Add("mesaj", "Email Adresi İle Daha Önce Kayıt Oluşturulmuş.");
                return RedirectToAction("uyeol");
            }

            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Giriş -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
            }

            var ay = DateTime.Now.Month;
            string ay2 = "0" + ay;
            var tarih = DateTime.Now.Day + "-" + ay2 + "-" + DateTime.Now.Year;
            var ay3 = DateTime.Now.Month;

            var tarih2 = DateTime.Now.Day + "." + ay3 + "." + DateTime.Now.Year;
            user.UserPhone.Replace(" ", "");
            user.UserRole = 0;
            user.UserPassword = Helper.HashHelper.GetSHA1Hash(user.UserPassword);
            db.User.Add(user);
            db.SaveChanges();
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

            ViewBag.mesaj = "Üye Oldunuz. Bilgilerinizle Giriş Yapabilirsiniz";
            return View();
        }

        [Route("dasboard/{id?}")]
        public ActionResult Dashboard(int id)
        {
            if (HttpContext.Session.GetString("userid") == null)
            {
                return RedirectToAction("uyeol", "Account");
            }

            UserViewModel vm = new UserViewModel();
            vm.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in vm.SettingsList)
            {
                ViewBag.seotitle = "Dashboard -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
            }
            vm.UserList = (from u in db.User where u.ID == id select u).ToList();
            vm.OrderList = (from o in db.Order where o.UserID == id select o).ToList();
            return View(vm);
        }

        [Route("profil/{id?}")]
        public ActionResult Profile(int id)
        {
            if (HttpContext.Session.GetString("userid") == null)
            {
                return RedirectToAction("uyeol", "Account");
            }
            var uye = id;
            var basket = _basketSessionService.GetBasket();
            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            { Basket = basket };
            cartSummary.UserList = (from u in db.User where u.ID == uye select u).ToList();
            cartSummary.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in cartSummary.SettingsList)
            {
                ViewBag.seotitle = "Profil -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
            }
            return View(cartSummary);
        }

        [HttpPost]
        [Route("profil/{id?}")]
        public ActionResult Profile(User user, int id)
        {
            if (HttpContext.Session.GetString("userid") == null)
            {
                return RedirectToAction("uyeol", "Account");
            }
            string erpid = "";
            string erpprot = "";
            string erpdatabase = "";
            string erppassword = "";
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

            string connStr = "server = " + erpid + "; port = " + erpprot + "; userid = root; password = " + erppassword + "; database = " + erpdatabase + "; ";
            MySqlConnection conn = new MySqlConnection(connStr);
            try
            {
                conn = new MySqlConnection(connStr);
                conn.Open();
                string sql = "Update cari SET HesapKodu='" + HesapKodu + "',HesapAciklamasi='" + user.UserName + "',EPosta='" + user.UserEmail + "',Telefon1='" + TelKod1 + "',AcilisTarihi='" + AcilisTarihi + "',EFaturaPostaAdresi='" + Posta + "',Ad='" + Ad + "',Soyad='" + Soyad + "',Adres='" + user.UserAddress + "',Il='" + Il + "',Ilce='" + Ilce + "' WHERE HesapKodu='" + id + "'";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception)
            {
                // ignored
            }
            finally
            {
                conn.Close();
            }

            cartSummary.KargoLsit = (from i in db.Kargo where i.Aktif == 1 select i).ToList();
            foreach (var kargo in cartSummary.KargoLsit)
            {
                ViewBag.KargoFiyat = kargo.KargoFiyat;
            }
            return View(cartSummary);
        }

        [HttpPost]
        [Route("Account/teslimat/{id?}")]
        [Route("teslimat/{id?}")]
        public ActionResult TeslimatSaati(int id, string saat, string tarih)
        {
            var uye = id;
            var basket = _basketSessionService.GetBasket();
            CartSummaryViewModel cartSummary = new CartSummaryViewModel
            { Basket = basket };

            cartSummary.User = (from up in db.User where up.ID == uye select up).FirstOrDefault();
            if (saat != null)
            {
                cartSummary.User.TeslimatSaati = saat;
            }

            if (tarih != null)
            {
                cartSummary.User.TeslimatTarihi = tarih;
            }

            db.SaveChanges();
            return Ok("200");
        }

        [Route("manager/login")]
        public ActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        [Route("manager/login")]
        public ActionResult AdminLogin(string UserEmail, string UserPassword, string RememberMe = null)
        {
            UserViewModel vm = new UserViewModel();
            // Dual-hash + admin role kontrolü
            var adminUser = (from i in db.User where i.UserEmail == UserEmail && i.UserRole == 1 select i).FirstOrDefault();
            if (adminUser != null && Helper.HashHelper.VerifyPasswordDualHash(
                    UserPassword, adminUser.UserPassword, adminUser.UserPasswordV2, adminUser.PasswordSalt))
            {
                // V1 → V2 migrate
                if (string.IsNullOrEmpty(adminUser.UserPasswordV2) || string.IsNullOrEmpty(adminUser.PasswordSalt))
                {
                    var (hash2, salt2) = Helper.HashHelper.NewPasswordV2(UserPassword);
                    adminUser.UserPasswordV2 = hash2;
                    adminUser.PasswordSalt = salt2;
                    adminUser.LastLoginAt = DateTime.Now;
                    try { db.SaveChanges(); } catch { }
                }
                else
                {
                    adminUser.LastLoginAt = DateTime.Now;
                    try { db.SaveChanges(); } catch { }
                }
                vm.UserList = new List<User> { adminUser };
            }

            if (vm.UserList != null && vm.UserList.Count >= 1)
            {
                foreach (var item in vm.UserList)
                {
                    var id = item.ID;
                    var name = item.UserName;
                    string idbas = Convert.ToString(id);
                    string role = item.UserRole.ToString();
                    HttpContext.Session.SetString("userid", idbas);
                    HttpContext.Session.SetString("username", name);
                    HttpContext.Session.SetString("role", role);

                    // Beni Hatırla — 30 günlük HMAC-SHA1 imzalı cookie
                    if (!string.IsNullOrEmpty(RememberMe))
                    {
                        var token = $"{idbas}|{name}|{role}|{Helper.HashHelper.GetSHA1Hash(idbas + name + role + "nb2c-secret-2026")}";
                        Response.Cookies.Append("nb2c_remember", token, new Microsoft.AspNetCore.Http.CookieOptions
                        {
                            Expires = DateTimeOffset.UtcNow.AddDays(30),
                            HttpOnly = true,
                            IsEssential = true,
                            SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Lax
                        });
                    }
                    return Redirect("/admin");
                }
            }

            TempData.Remove("mesaj");
            TempData.Add("mesaj", "Lütfen bilgilerinizi kontrol edin");
            return Redirect("/manager/login");
        }

        [Route("siparisdetay")]
        public ActionResult OrderDetail(string ordernumber)
        {
            if (HttpContext.Session.GetString("userid") == null)
            {
                return RedirectToAction("login", "Account");
            }

            OrderViewModel mv = new OrderViewModel();
            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = "Profil -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
            }

            mv.OrderList = (from order in db.Order where order.OrderNumber == ordernumber select order).ToList();
            mv.BankList = (from i in db.Bank select i).ToList();
            mv.KargoLsit = (from k in db.Kargo where k.Aktif == 1 select k).ToList();
            mv.CityList = (from c in db.City select c).ToList();
            mv.DistrictList = (from d in db.District select d).ToList();
            var ciro = db.Order.Where(x => x.OrderNumber == ordernumber).Sum(c => c.Price * Convert.ToDecimal(c.Quantiy));
            ViewBag.sepettoplam = ciro;
            return View(mv);
        }


        [HttpPost]
        [Route("siparisdetay")]
        public ActionResult OrderDetail(Order orders, string ordernumber)
        {
            if (HttpContext.Session.GetString("userid") == null)
            {
                return RedirectToAction("login", "Account");
            }
            OrderViewModel mv = new OrderViewModel();

            mv.SettingsList = (from i in db.Settings select i).ToList();
            foreach (var seo in mv.SettingsList)
            {
                ViewBag.seotitle = "Profil -" + seo.Title;
                ViewBag.seoDescription = seo.Description;
                ViewBag.seoKeyword = seo.Keyword;
                ViewBag.MenuLimit = seo.MenuLimit;
            }

            if (orders.Status >= 0)
            {
                mv.OrderList = (from x in db.Order where x.OrderNumber == ordernumber select x).ToList();
                mv.BankList = (from i in db.Bank select i).ToList();
                mv.KargoLsit = (from k in db.Kargo where k.Aktif == 1 select k).ToList();
                mv.CityList = (from c in db.City select c).ToList();
                mv.DistrictList = (from d in db.District select d).ToList();
                foreach (var x in mv.OrderList)
                {
                    mv.OrderList.FirstOrDefault();
                    x.Status = orders.Status;
                    db.SaveChanges();
                }
            }

            var ciro = db.Order.Where(x => x.OrderNumber == ordernumber).Sum(c => c.Price * Convert.ToDecimal(c.Quantiy));
            ViewBag.sepettoplam = ciro;
            mv.OrderList = (from order in db.Order where order.OrderNumber == ordernumber select order).ToList();

            return View(mv);
        }
    }
}
