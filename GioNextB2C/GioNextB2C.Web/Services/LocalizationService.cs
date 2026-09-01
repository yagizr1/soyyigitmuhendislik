using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace GioNextB2C.Web.Services
{
    /// <summary>
    /// Faz 6 — Sözlük tabanlı UI çeviri servisi. 8 dil destekli.
    /// GioWeb LocalizationService pattern'inden ESINLENILMIŞTIR; veriler buradan
    /// kopyalanmamıştır, sıfırdan yazılmıştır (GioWeb'e dokunulmadı).
    /// İlk sürümde TR + EN dolu; AR/DE/FR/RU/ES/IT zamanla doldurulacak.
    /// </summary>
    public interface ILocalizationService
    {
        string T(string key, string culture = null);
        string CurrentCulture();
        IReadOnlyList<string> SupportedCultures { get; }
    }

    public class LocalizationService : ILocalizationService
    {
        public IReadOnlyList<string> SupportedCultures { get; } = new[] { "tr", "en", "ar", "de", "fr", "ru", "es", "it" };

        private static readonly Dictionary<string, Dictionary<string, string>> _dict = BuildDictionary();

        public string CurrentCulture() => Thread.CurrentThread.CurrentUICulture?.TwoLetterISOLanguageName ?? "tr";

        public string T(string key, string culture = null)
        {
            culture = (culture ?? CurrentCulture()).ToLowerInvariant();
            if (!_dict.ContainsKey(culture)) culture = "tr";
            if (_dict[culture].TryGetValue(key, out var v)) return v;
            // tr fallback
            if (_dict["tr"].TryGetValue(key, out var fb)) return fb;
            return key;
        }

        private static Dictionary<string, Dictionary<string, string>> BuildDictionary()
        {
            // Anahtar: kategori.sub
            var tr = new Dictionary<string, string>
            {
                ["nav.home"] = "Anasayfa",
                ["nav.products"] = "Ürünler",
                ["nav.categories"] = "Kategoriler",
                ["nav.brands"] = "Markalar",
                ["nav.blog"] = "Blog",
                ["nav.contact"] = "İletişim",
                ["nav.cart"] = "Sepet",
                ["nav.wishlist"] = "Favoriler",
                ["nav.login"] = "Giriş Yap",
                ["nav.logout"] = "Çıkış",
                ["nav.account"] = "Hesabım",
                ["nav.search"] = "Ara",
                ["btn.add_to_cart"] = "Sepete Ekle",
                ["btn.buy_now"] = "Hemen Al",
                ["btn.read_more"] = "Devamını Oku",
                ["btn.subscribe"] = "Abone Ol",
                ["btn.apply"] = "Uygula",
                ["btn.remove"] = "Kaldır",
                ["btn.save"] = "Kaydet",
                ["btn.cancel"] = "İptal",
                ["product.in_stock"] = "Stokta",
                ["product.out_of_stock"] = "Stokta Yok",
                ["product.price"] = "Fiyat",
                ["product.featured"] = "Öne Çıkan",
                ["product.related"] = "İlgili Ürünler",
                ["product.reviews"] = "Yorumlar",
                ["product.write_review"] = "Yorum Yaz",
                ["product.rating"] = "Puan",
                ["basket.empty"] = "Sepetiniz boş",
                ["basket.coupon_code"] = "Kupon kodu",
                ["basket.coupon_apply"] = "Kuponu Uygula",
                ["basket.subtotal"] = "Ara Toplam",
                ["basket.discount"] = "İndirim",
                ["basket.total"] = "Toplam",
                ["basket.checkout"] = "Ödemeye Geç",
                ["wishlist.empty"] = "Favori ürününüz yok",
                ["wishlist.added"] = "Favorilere eklendi",
                ["wishlist.removed"] = "Favorilerden çıkarıldı",
                ["blog.latest"] = "Son Yazılar",
                ["blog.read_time"] = "okuma süresi",
                ["blog.views"] = "görüntüleme",
                ["common.welcome"] = "Hoş geldiniz",
                ["common.loading"] = "Yükleniyor...",
                ["common.no_results"] = "Sonuç bulunamadı",
                ["common.required_login"] = "Bu işlem için giriş yapmalısınız",
            };

            var en = new Dictionary<string, string>
            {
                ["nav.home"] = "Home",
                ["nav.products"] = "Products",
                ["nav.categories"] = "Categories",
                ["nav.brands"] = "Brands",
                ["nav.blog"] = "Blog",
                ["nav.contact"] = "Contact",
                ["nav.cart"] = "Cart",
                ["nav.wishlist"] = "Wishlist",
                ["nav.login"] = "Login",
                ["nav.logout"] = "Logout",
                ["nav.account"] = "My Account",
                ["nav.search"] = "Search",
                ["btn.add_to_cart"] = "Add to Cart",
                ["btn.buy_now"] = "Buy Now",
                ["btn.read_more"] = "Read More",
                ["btn.subscribe"] = "Subscribe",
                ["btn.apply"] = "Apply",
                ["btn.remove"] = "Remove",
                ["btn.save"] = "Save",
                ["btn.cancel"] = "Cancel",
                ["product.in_stock"] = "In Stock",
                ["product.out_of_stock"] = "Out of Stock",
                ["product.price"] = "Price",
                ["product.featured"] = "Featured",
                ["product.related"] = "Related Products",
                ["product.reviews"] = "Reviews",
                ["product.write_review"] = "Write a Review",
                ["product.rating"] = "Rating",
                ["basket.empty"] = "Your cart is empty",
                ["basket.coupon_code"] = "Coupon code",
                ["basket.coupon_apply"] = "Apply Coupon",
                ["basket.subtotal"] = "Subtotal",
                ["basket.discount"] = "Discount",
                ["basket.total"] = "Total",
                ["basket.checkout"] = "Checkout",
                ["wishlist.empty"] = "No favorites yet",
                ["wishlist.added"] = "Added to wishlist",
                ["wishlist.removed"] = "Removed from wishlist",
                ["blog.latest"] = "Latest Posts",
                ["blog.read_time"] = "read time",
                ["blog.views"] = "views",
                ["common.welcome"] = "Welcome",
                ["common.loading"] = "Loading...",
                ["common.no_results"] = "No results found",
                ["common.required_login"] = "Please login to continue",
            };

            // AR/DE/FR/RU/ES/IT minimal başlangıç (yalnız nav + butonlar) — admin sonradan AI çeviri ile doldurabilir (Faz 7)
            var ar = new Dictionary<string, string>
            {
                ["nav.home"] = "الرئيسية", ["nav.products"] = "المنتجات", ["nav.cart"] = "العربة",
                ["nav.wishlist"] = "المفضلة", ["nav.login"] = "تسجيل الدخول", ["nav.search"] = "بحث",
                ["btn.add_to_cart"] = "أضف إلى العربة", ["btn.buy_now"] = "اشتر الآن",
                ["common.welcome"] = "مرحبا", ["common.loading"] = "جار التحميل..."
            };
            var de = new Dictionary<string, string>
            {
                ["nav.home"] = "Startseite", ["nav.products"] = "Produkte", ["nav.cart"] = "Warenkorb",
                ["nav.wishlist"] = "Wunschliste", ["nav.login"] = "Anmelden", ["nav.search"] = "Suchen",
                ["btn.add_to_cart"] = "In den Warenkorb", ["btn.buy_now"] = "Jetzt kaufen",
                ["common.welcome"] = "Willkommen"
            };
            var fr = new Dictionary<string, string>
            {
                ["nav.home"] = "Accueil", ["nav.products"] = "Produits", ["nav.cart"] = "Panier",
                ["nav.wishlist"] = "Favoris", ["nav.login"] = "Se connecter", ["nav.search"] = "Rechercher",
                ["btn.add_to_cart"] = "Ajouter au panier", ["btn.buy_now"] = "Acheter maintenant",
                ["common.welcome"] = "Bienvenue"
            };
            var ru = new Dictionary<string, string>
            {
                ["nav.home"] = "Главная", ["nav.products"] = "Товары", ["nav.cart"] = "Корзина",
                ["nav.wishlist"] = "Избранное", ["nav.login"] = "Вход", ["nav.search"] = "Поиск",
                ["btn.add_to_cart"] = "В корзину", ["btn.buy_now"] = "Купить сейчас",
                ["common.welcome"] = "Добро пожаловать"
            };
            var es = new Dictionary<string, string>
            {
                ["nav.home"] = "Inicio", ["nav.products"] = "Productos", ["nav.cart"] = "Carrito",
                ["nav.wishlist"] = "Favoritos", ["nav.login"] = "Iniciar sesión", ["nav.search"] = "Buscar",
                ["btn.add_to_cart"] = "Añadir al carrito", ["btn.buy_now"] = "Comprar ahora",
                ["common.welcome"] = "Bienvenido"
            };
            var it = new Dictionary<string, string>
            {
                ["nav.home"] = "Home", ["nav.products"] = "Prodotti", ["nav.cart"] = "Carrello",
                ["nav.wishlist"] = "Preferiti", ["nav.login"] = "Accedi", ["nav.search"] = "Cerca",
                ["btn.add_to_cart"] = "Aggiungi al carrello", ["btn.buy_now"] = "Compra ora",
                ["common.welcome"] = "Benvenuto"
            };

            return new Dictionary<string, Dictionary<string, string>>
            {
                ["tr"] = tr, ["en"] = en, ["ar"] = ar, ["de"] = de,
                ["fr"] = fr, ["ru"] = ru, ["es"] = es, ["it"] = it
            };
        }
    }
}
