using System.Collections.Generic;
using System.Globalization;

namespace GioNextB2C.Web.Sevices.Localization
{
    /// <summary>
    /// Basit in-memory localizer — 8 dilli (tr/en/ar/de/fr/ru/es/it) admin UI metinleri.
    /// Kullanım: @inject AppLocalizer L → L["NavCatalog"]
    /// </summary>
    public class AppLocalizer
    {
        public string this[string key]
        {
            get
            {
                var culture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName?.ToLowerInvariant() ?? "tr";
                if (!_dict.TryGetValue(key, out var langs)) return key;
                if (langs.TryGetValue(culture, out var v) && !string.IsNullOrEmpty(v)) return v;
                if (langs.TryGetValue("tr", out var tr)) return tr;
                return key;
            }
        }

        private static readonly Dictionary<string, Dictionary<string, string>> _dict = new()
        {
            // Üst başlık
            ["AdminPanelTitle"] = D("Yönetim Paneli", "Admin Panel", "لوحة الإدارة", "Verwaltung", "Administration", "Админ-панель", "Administración", "Amministrazione"),

            // Nav loose item
            ["NavDashboard"] = D("Panel", "Dashboard", "لوحة التحكم", "Dashboard", "Tableau de bord", "Панель", "Panel", "Pannello"),

            // Nav grupları
            ["NavCatalog"] = D("KATALOG", "CATALOG", "الكتالوج", "KATALOG", "CATALOGUE", "КАТАЛОГ", "CATÁLOGO", "CATALOGO"),
            ["NavEcommerce"] = D("E-TİCARET", "E-COMMERCE", "التجارة الإلكترونية", "E-COMMERCE", "E-COMMERCE", "ЭЛЕКТРОННАЯ КОММЕРЦИЯ", "COMERCIO ELECTRÓNICO", "E-COMMERCE"),
            ["NavContentMarketing"] = D("İÇERİK & PAZARLAMA", "CONTENT & MARKETING", "المحتوى والتسويق", "INHALT & MARKETING", "CONTENU & MARKETING", "КОНТЕНТ И МАРКЕТИНГ", "CONTENIDO Y MARKETING", "CONTENUTI E MARKETING"),
            ["NavThemeAi"] = D("TEMA & AI", "THEME & AI", "السمة والذكاء الاصطناعي", "DESIGN & KI", "THÈME & IA", "ТЕМА И ИИ", "TEMA Y IA", "TEMA E IA"),
            ["NavSystem"] = D("SİSTEM", "SYSTEM", "النظام", "SYSTEM", "SYSTÈME", "СИСТЕМА", "SISTEMA", "SISTEMA"),

            // Katalog
            ["NavProducts"] = D("Ürünler", "Products", "المنتجات", "Produkte", "Produits", "Товары", "Productos", "Prodotti"),
            ["NavVariants"] = D("Varyantlar", "Variants", "المتغيرات", "Varianten", "Variantes", "Варианты", "Variantes", "Varianti"),
            ["NavColorSwatch"] = D("Renk Kartelası", "Color Swatch", "بطاقة الألوان", "Farbpalette", "Palette de couleurs", "Цветовая палитра", "Paleta de colores", "Tavolozza colori"),
            ["NavCategories"] = D("Kategoriler", "Categories", "الفئات", "Kategorien", "Catégories", "Категории", "Categorías", "Categorie"),
            ["NavBrands"] = D("Markalar", "Brands", "العلامات التجارية", "Marken", "Marques", "Бренды", "Marcas", "Marchi"),
            ["NavModels"] = D("Modeller", "Models", "النماذج", "Modelle", "Modèles", "Модели", "Modelos", "Modelli"),
            ["NavCollections"] = D("Koleksiyonlar", "Collections", "المجموعات", "Sammlungen", "Collections", "Коллекции", "Colecciones", "Collezioni"),

            // E-Ticaret
            ["NavOrders"] = D("Siparişler", "Orders", "الطلبات", "Bestellungen", "Commandes", "Заказы", "Pedidos", "Ordini"),
            ["NavCoupons"] = D("Kuponlar", "Coupons", "كوبونات", "Gutscheine", "Coupons", "Купоны", "Cupones", "Coupon"),
            ["NavReviews"] = D("Yorumlar", "Reviews", "المراجعات", "Bewertungen", "Avis", "Отзывы", "Reseñas", "Recensioni"),
            ["NavWishlist"] = D("Favoriler", "Favorites", "المفضلة", "Favoriten", "Favoris", "Избранное", "Favoritos", "Preferiti"),
            ["NavStock"] = D("Stok Hareketleri", "Stock Movements", "حركات المخزون", "Lagerbewegungen", "Mouvements de stock", "Движения товара", "Movimientos de stock", "Movimenti scorte"),
            ["NavCustomers"] = D("Müşteriler", "Customers", "العملاء", "Kunden", "Clients", "Клиенты", "Clientes", "Clienti"),
            ["NavRewards"] = D("Puan Yönetimi", "Reward Management", "إدارة المكافآت", "Punkteverwaltung", "Gestion des points", "Управление баллами", "Gestión de puntos", "Gestione punti"),

            // Stat kartları
            ["StatTotalProduct"] = D("TOPLAM ÜRÜN", "TOTAL PRODUCT", "إجمالي المنتجات", "GESAMTPRODUKT", "PRODUITS TOTAL", "ВСЕГО ТОВАРОВ", "PRODUCTOS TOTAL", "PRODOTTI TOTALI"),
            ["StatOrders"] = D("SİPARİŞ", "ORDERS", "الطلبات", "BESTELLUNGEN", "COMMANDES", "ЗАКАЗЫ", "PEDIDOS", "ORDINI"),
            ["StatCategory"] = D("KATEGORİ", "CATEGORY", "الفئة", "KATEGORIE", "CATÉGORIE", "КАТЕГОРИЯ", "CATEGORÍA", "CATEGORIA"),
            ["StatCustomer"] = D("MÜŞTERİ", "CUSTOMER", "العميل", "KUNDE", "CLIENT", "КЛИЕНТ", "CLIENTE", "CLIENTE"),
            ["StatTodayRevenue"] = D("BUGÜNKÜ SATIŞ", "TODAY'S SALES", "مبيعات اليوم", "HEUTIGE VERKÄUFE", "VENTES DU JOUR", "СЕГОДНЯ ПРОДАЖИ", "VENTAS DE HOY", "VENDITE DI OGGI"),
            ["StatMonthlyRevenue"] = D("AYLIK GELİR", "MONTHLY REVENUE", "الإيرادات الشهرية", "MONATLICHE EINNAHMEN", "REVENUS MENSUELS", "МЕСЯЧНАЯ ВЫРУЧКА", "INGRESOS MENSUALES", "ENTRATE MENSILI"),
            ["Stat30DayRevenue"] = D("30 GÜN CİRO", "30-DAY REVENUE", "إيرادات 30 يومًا", "30-TAGE-UMSATZ", "REVENUS 30 JOURS", "ВЫРУЧКА 30 ДНЕЙ", "INGRESOS 30 DÍAS", "RICAVI 30 GIORNI"),
            ["StatLowStock"] = D("DÜŞÜK STOK", "LOW STOCK", "مخزون منخفض", "NIEDRIGER BESTAND", "STOCK FAIBLE", "НИЗКИЙ ЗАПАС", "STOCK BAJO", "SCORTA BASSA"),
            ["StatPendingReview"] = D("ONAY BEKLEYEN YORUM", "PENDING REVIEW", "مراجعة معلقة", "AUSSTEHENDE BEWERTUNG", "AVIS EN ATTENTE", "ОЖИДАЕТ ПРОВЕРКИ", "PENDIENTE DE REVISIÓN", "RECENSIONE IN ATTESA"),
            ["StatTodayOrders"] = D("BUGÜN SİPARİŞ", "TODAY'S ORDERS", "طلبات اليوم", "HEUTIGE BESTELLUNGEN", "COMMANDES DU JOUR", "СЕГОДНЯ ЗАКАЗОВ", "PEDIDOS DE HOY", "ORDINI DI OGGI"),

            // Common
            ["Save"] = D("Kaydet", "Save", "حفظ", "Speichern", "Enregistrer", "Сохранить", "Guardar", "Salva"),
            ["Cancel"] = D("İptal", "Cancel", "إلغاء", "Abbrechen", "Annuler", "Отмена", "Cancelar", "Annulla"),
            ["Delete"] = D("Sil", "Delete", "حذف", "Löschen", "Supprimer", "Удалить", "Eliminar", "Elimina"),
            ["Edit"] = D("Düzenle", "Edit", "تعديل", "Bearbeiten", "Modifier", "Изменить", "Editar", "Modifica"),
            ["Add"] = D("Ekle", "Add", "إضافة", "Hinzufügen", "Ajouter", "Добавить", "Añadir", "Aggiungi"),
            ["Search"] = D("Ara", "Search", "بحث", "Suchen", "Rechercher", "Поиск", "Buscar", "Cerca"),
            ["Logout"] = D("ÇIKIŞ", "LOGOUT", "تسجيل خروج", "ABMELDEN", "DÉCONNEXION", "ВЫХОД", "CERRAR SESIÓN", "ESCI"),
            ["SystemAdmin"] = D("Sistem Yöneticisi", "System Administrator", "مسؤول النظام", "Systemadministrator", "Administrateur système", "Системный администратор", "Administrador del sistema", "Amministratore di sistema"),
            ["AnalysisMode"] = D("Analiz Modu", "Analysis Mode", "وضع التحليل", "Analysemodus", "Mode d'analyse", "Режим анализа", "Modo análisis", "Modalità analisi"),
            ["MenuSearch"] = D("Menüde ara...", "Search menu...", "البحث في القائمة...", "Menü durchsuchen...", "Rechercher dans le menu...", "Поиск меню...", "Buscar menú...", "Cerca menu..."),
            ["QuickAccess"] = D("Hızlı Erişim", "Quick Access", "وصول سريع", "Schnellzugriff", "Accès rapide", "Быстрый доступ", "Acceso rápido", "Accesso rapido"),
            ["Alerts"] = D("Uyarılar", "Alerts", "التنبيهات", "Warnungen", "Alertes", "Уведомления", "Alertas", "Avvisi"),
            ["NoIssues"] = D("Bekleyen iş yok, her şey yolunda.", "No pending work, all is well.", "لا توجد مهام معلقة، كل شيء على ما يرام.", "Keine ausstehenden Aufgaben.", "Aucune tâche en attente.", "Нет ожидающих задач.", "Sin tareas pendientes.", "Nessuna attività in sospeso."),

            // Settings sayfası
            ["PageSettings"] = D("Ayarlar", "Settings", "الإعدادات", "Einstellungen", "Paramètres", "Настройки", "Configuración", "Impostazioni"),

            // Settings tabs
            ["TabGeneral"]  = D("Genel", "General", "عام", "Allgemein", "Général", "Общие", "General", "Generale"),
            ["TabCompany"]  = D("Firma Bilgileri", "Company Info", "معلومات الشركة", "Firmendaten", "Infos entreprise", "Информация о компании", "Datos de empresa", "Dati azienda"),
            ["TabSeo"]      = D("SEO", "SEO", "تحسين محركات البحث", "SEO", "SEO", "SEO", "SEO", "SEO"),
            ["TabPayment"]  = D("Ödeme", "Payment", "الدفع", "Zahlung", "Paiement", "Оплата", "Pago", "Pagamento"),
            ["TabSocial"]   = D("Sosyal Medya", "Social Media", "وسائل التواصل", "Social Media", "Réseaux sociaux", "Соцсети", "Redes sociales", "Social media"),
            ["TabTracking"] = D("Analitik", "Analytics", "التحليلات", "Analytik", "Analytique", "Аналитика", "Analítica", "Analitica"),
            ["TabFilter"]   = D("Ürün Listesi & Filtre", "Products & Filter", "المنتجات والتصفية", "Produkte & Filter", "Produits & Filtre", "Товары и фильтр", "Productos y filtro", "Prodotti e filtro"),
            ["TabRewards"]  = D("Puan Sistemi", "Reward System", "نظام النقاط", "Punktesystem", "Système de points", "Бонусы", "Sistema de puntos", "Punti fedeltà"),
            ["TabMenu"]     = D("Menü Yönetimi", "Menu Management", "إدارة القائمة", "Menüverwaltung", "Gestion du menu", "Управление меню", "Gestión de menú", "Gestione menu"),
            ["TabNotify"]   = D("Bildirimler", "Notifications", "الإشعارات", "Benachrichtigungen", "Notifications", "Уведомления", "Notificaciones", "Notifiche"),
            ["TabAi"]       = D("AI Ayarları", "AI Settings", "إعدادات الذكاء الاصطناعي", "KI-Einstellungen", "Paramètres IA", "Настройки ИИ", "Configuración IA", "Impostazioni IA"),
            ["TabBulkAi"]   = D("Toplu AI Araçları", "Bulk AI Tools", "أدوات الذكاء الاصطناعي المجمعة", "KI-Massentools", "Outils IA en masse", "Массовые ИИ-инструменты", "Herramientas IA masivas", "Strumenti IA in massa"),

            // Frues header navigation
            ["NavHome"]       = D("Anasayfa", "Home", "الرئيسية", "Startseite", "Accueil", "Главная", "Inicio", "Home"),
            ["NavBlog"]       = D("Blog", "Blog", "المدونة", "Blog", "Blog", "Блог", "Blog", "Blog"),
            ["NavContact"]    = D("İletişim", "Contact", "اتصل بنا", "Kontakt", "Contact", "Контакты", "Contacto", "Contatti"),
            ["NavAbout"]      = D("Hakkımızda", "About Us", "من نحن", "Über uns", "À propos", "О нас", "Sobre nosotros", "Chi siamo"),
            ["NavProductsFE"] = D("Ürünler", "Products", "المنتجات", "Produkte", "Produits", "Товары", "Productos", "Prodotti"),
            ["NavCategoriesFE"] = D("Kategoriler", "Categories", "الفئات", "Kategorien", "Catégories", "Категории", "Categorías", "Categorie"),
            ["AllProducts"]   = D("Tüm Ürünler", "All Products", "كل المنتجات", "Alle Produkte", "Tous les produits", "Все товары", "Todos los productos", "Tutti i prodotti"),
            ["IconCart"]      = D("Sepetim", "Cart", "السلة", "Warenkorb", "Panier", "Корзина", "Carrito", "Carrello"),
            ["IconWishlist"]  = D("Favorilerim", "Favorites", "المفضلة", "Favoriten", "Favoris", "Избранное", "Favoritos", "Preferiti"),
            ["IconAccount"]   = D("Hesabım", "Account", "حسابي", "Konto", "Compte", "Аккаунт", "Cuenta", "Account"),
            ["IconPoints"]    = D("Puanlarım", "My Points", "نقاطي", "Punkte", "Mes points", "Мои баллы", "Mis puntos", "Punti"),
            ["IconSearch"]    = D("Ara", "Search", "بحث", "Suchen", "Rechercher", "Поиск", "Buscar", "Cerca"),

            // Frues promo banner
            ["PromoCta"]      = D("ALIŞVERİŞ YAP", "SHOP NOW", "تسوق الآن", "JETZT KAUFEN", "ACHETER", "В МАГАЗИН", "COMPRAR AHORA", "ACQUISTA ORA"),

            // Frues hero mosaic
            ["DiscoverNow"]   = D("ŞİMDİ KEŞFET", "DISCOVER NOW", "اكتشف الآن", "JETZT ENTDECKEN", "DÉCOUVRIR", "ОТКРЫТЬ", "DESCUBRIR", "SCOPRI"),

            // Frues ürün kartı — indirim şeridi ve rozetler
            // Not: şerit 120px sabit genişlikte ve overflow:hidden bir çerçeve kırpıyor;
            // karşılıklar kısa tutuldu, uzun olanlar için CSS'te font-size clamp'lendi.
            ["CardSaleRibbon"] = D("İNDİRİM", "SALE", "تخفيض", "ANGEBOT", "SOLDES", "СКИДКА", "OFERTA", "SALDI"),
            // Fiyatı olan ama indirimi olmayan üründe çıkan rozet.
            ["CardOnSaleRibbon"] = D("SATIŞ", "ON SALE", "للبيع", "IM ANGEBOT", "EN VENTE", "В ПРОДАЖЕ", "EN VENTA", "IN VENDITA"),
            // Ürün detayı — aynı ailenin diğer gövdeleri. Karşılıklar GioWeb'in
            // LocalizationService'inden alındı ki iki sitede aynı başlık yazsın; orada
            // Rusça yok, yalnız o burada yazıldı.
            ["OptionsAndModels"] = D("Opsiyonlar ve Modeller", "Options and Models", "الخيارات والموديلات", "Optionen und Modelle", "Options et modèles", "Опции и модели", "Opciones y modelos", "Opzioni e modelli"),
            // Yüzde işaretinin yeri dile göre değişiyor; bu yüzden şablon.
            ["SaveBadgeTpl"]   = D("%{0} İNDİRİM", "{0}% OFF", "خصم {0}%", "{0}% RABATT", "-{0}%", "СКИДКА {0}%", "{0}% DTO.", "-{0}%"),

            // Frues sepet — ücretsiz kargo ilerlemesi
            ["FreeShipRemaining"] = D("Ücretsiz kargo için {0} daha alışveriş yapın", "Buy {0} more to enjoy FREE shipping", "تسوق بقيمة {0} إضافية للشحن المجاني", "Noch {0} bis zum Gratisversand", "Encore {0} pour la livraison gratuite", "Ещё {0} до бесплатной доставки", "Compra {0} más para envío gratis", "Ancora {0} per la spedizione gratuita"),
            ["FreeShipReached"]   = D("Tebrikler! Kargonuz ücretsiz", "Congratulations! You get FREE shipping", "تهانينا! الشحن مجاني", "Glückwunsch! Versand gratis", "Félicitations ! Livraison offerte", "Поздравляем! Доставка бесплатна", "¡Enhorabuena! Envío gratis", "Complimenti! Spedizione gratuita"),
            ["FreeShipHint"]      = D("{0} üzeri alışverişlerde kargo ücretsiz.", "Free shipping on orders over {0}.", "شحن مجاني للطلبات فوق {0}.", "Gratisversand ab {0}.", "Livraison gratuite dès {0}.", "Бесплатная доставка от {0}.", "Envío gratis en pedidos superiores a {0}.", "Spedizione gratuita sopra {0}."),

            // Frues sıralama
            ["SortLabel"]      = D("Sırala", "Sort", "ترتيب", "Sortieren", "Trier", "Сортировка", "Ordenar", "Ordina"),
            ["SortFeatured"]   = D("Öne Çıkanlar", "Featured", "المميزة", "Empfohlen", "En vedette", "Рекомендуемые", "Destacados", "In evidenza"),
            ["SortPriceAsc"]   = D("Fiyat: Düşük → Yüksek", "Price: Low to High", "السعر: من الأقل للأعلى", "Preis: aufsteigend", "Prix : croissant", "Цена: по возрастанию", "Precio: de menor a mayor", "Prezzo: crescente"),
            ["SortPriceDesc"]  = D("Fiyat: Yüksek → Düşük", "Price: High to Low", "السعر: من الأعلى للأقل", "Preis: absteigend", "Prix : décroissant", "Цена: по убыванию", "Precio: de mayor a menor", "Prezzo: decrescente"),
            ["SortNewest"]     = D("En Yeni", "Newest", "الأحدث", "Neueste", "Plus récent", "Новинки", "Más nuevo", "Più recenti"),

            // Frues boş durumlar
            ["EmptyProductsTitle"] = D("Ürün bulunamadı", "No products found", "لم يتم العثور على منتجات", "Keine Produkte gefunden", "Aucun produit trouvé", "Товары не найдены", "No se encontraron productos", "Nessun prodotto trovato"),
            ["EmptyProductsFiltered"] = D("Seçtiğiniz filtrelere uygun ürün yok. Filtreleri temizleyip yeniden deneyin.", "Nothing matches your filters. Try clearing them.", "لا يوجد ما يطابق عوامل التصفية. جرّب مسحها.", "Nichts passt zu Ihren Filtern. Setzen Sie sie zurück.", "Aucun résultat pour ces filtres. Essayez de les effacer.", "По вашим фильтрам ничего нет. Попробуйте сбросить их.", "Nada coincide con tus filtros. Prueba a borrarlos.", "Nessun risultato per questi filtri. Prova a rimuoverli."),
            ["EmptyProductsPlain"] = D("Bu bölümde henüz ürün yok. Diğer kategorilere göz atabilirsiniz.", "No products here yet. Browse other categories.", "لا توجد منتجات هنا بعد. تصفح فئات أخرى.", "Hier gibt es noch keine Produkte. Sehen Sie andere Kategorien an.", "Pas encore de produits ici. Parcourez d'autres catégories.", "Здесь пока нет товаров. Посмотрите другие категории.", "Aún no hay productos aquí. Explora otras categorías.", "Ancora nessun prodotto qui. Sfoglia altre categorie."),
            ["ClearFilters"] = D("Filtreleri Temizle", "Clear filters", "مسح عوامل التصفية", "Filter zurücksetzen", "Effacer les filtres", "Сбросить фильтры", "Borrar filtros", "Rimuovi filtri"),
            ["BrowseCategories"] = D("Kategorilere Göz At", "Browse categories", "تصفح الفئات", "Kategorien ansehen", "Voir les catégories", "Смотреть категории", "Ver categorías", "Sfoglia categorie"),
            ["EmptyCartTitle"] = D("Sepetiniz boş", "Your cart is empty", "سلتك فارغة", "Ihr Warenkorb ist leer", "Votre panier est vide", "Ваша корзина пуста", "Tu carrito está vacío", "Il tuo carrello è vuoto"),
            ["EmptyCartText"] = D("Beğendiklerinizi sepete ekleyin, burada sizi bekleyecekler.", "Add what you like and it will wait for you here.", "أضف ما يعجبك وسينتظرك هنا.", "Legen Sie hinein, was Ihnen gefällt — es wartet hier auf Sie.", "Ajoutez ce qui vous plaît, tout vous attendra ici.", "Добавьте понравившееся — оно будет ждать здесь.", "Añade lo que te guste y te esperará aquí.", "Aggiungi ciò che ti piace e ti aspetterà qui."),
            ["ContinueShopping"] = D("ALIŞVERİŞE DEVAM ET", "CONTINUE SHOPPING", "متابعة التسوق", "WEITER EINKAUFEN", "CONTINUER LES ACHATS", "ПРОДОЛЖИТЬ ПОКУПКИ", "SEGUIR COMPRANDO", "CONTINUA LO SHOPPING"),

            // Frues features
            ["FeatFreeShip"]      = D("Ücretsiz Kargo", "Free Shipping", "شحن مجاني", "Kostenloser Versand", "Livraison gratuite", "Бесплатная доставка", "Envío gratis", "Spedizione gratuita"),
            ["FeatFreeShipDesc"]  = D("Belirli tutarın üzeri", "Over a certain amount", "للطلبات الكبيرة", "Ab bestimmtem Betrag", "Au-delà d'un certain montant", "Свыше определённой суммы", "Sobre cierto monto", "Sopra un certo importo"),
            ["FeatReturn"]        = D("14 Gün İade", "14-Day Returns", "إرجاع خلال 14 يوم", "14 Tage Rückgabe", "Retours 14 jours", "Возврат 14 дней", "Devolución 14 días", "Reso 14 giorni"),
            ["FeatReturnDesc"]    = D("Koşulsuz iade garantisi", "Unconditional return", "ضمان الإرجاع", "Bedingungslose Rückgabe", "Retour inconditionnel", "Безусловный возврат", "Devolución incondicional", "Reso incondizionato"),
            ["FeatSupport"]       = D("7/24 Destek", "24/7 Support", "دعم 24/7", "24/7 Support", "Support 24/7", "Поддержка 24/7", "Soporte 24/7", "Supporto 24/7"),
            ["FeatSupportDesc"]   = D("İstediğiniz an iletişim", "Reach us anytime", "تواصل في أي وقت", "Jederzeit erreichbar", "Contact 24/7", "Связь в любое время", "Contacto 24/7", "Contatto 24/7"),
            ["FeatSecurePay"]     = D("Güvenli Ödeme", "Secure Payment", "دفع آمن", "Sichere Zahlung", "Paiement sécurisé", "Безопасная оплата", "Pago seguro", "Pagamento sicuro"),
            ["FeatSecurePayDesc"] = D("SSL & 3D Secure", "SSL & 3D Secure", "SSL و 3D Secure", "SSL & 3D Secure", "SSL & 3D Secure", "SSL и 3D Secure", "SSL y 3D Secure", "SSL e 3D Secure"),

            // Common form labels
            ["FldCompanyName"] = D("Şirket Adı", "Company Name", "اسم الشركة", "Firmenname", "Nom de l'entreprise", "Название компании", "Nombre de empresa", "Nome azienda"),
            ["FldPhone"]       = D("Telefon", "Phone", "الهاتف", "Telefon", "Téléphone", "Телефон", "Teléfono", "Telefono"),
            ["FldMobile"]      = D("Mobil (WhatsApp 9 önekiyle)", "Mobile (WhatsApp w/ prefix 9)", "الجوال (واتساب بالبادئة 9)", "Mobil (WhatsApp mit 9-Präfix)", "Mobile (WhatsApp préfixe 9)", "Мобильный (WhatsApp с префиксом 9)", "Móvil (WhatsApp con prefijo 9)", "Cellulare (WhatsApp con prefisso 9)"),
            ["FldWorkHours"]   = D("Çalışma Saatleri", "Working Hours", "ساعات العمل", "Arbeitszeiten", "Heures de travail", "Часы работы", "Horario", "Orari di lavoro"),
            ["FldEmail"]       = D("E-posta", "Email", "البريد الإلكتروني", "E-Mail", "E-mail", "E-mail", "Correo", "Email"),
            ["FldSiteAddress"] = D("Site Adresi", "Site Address", "عنوان الموقع", "Webadresse", "Adresse du site", "Адрес сайта", "Dirección del sitio", "Indirizzo del sito"),
            ["FldAddress"]     = D("Adres", "Address", "العنوان", "Adresse", "Adresse", "Адрес", "Dirección", "Indirizzo"),
        };

        private static Dictionary<string, string> D(string tr, string en, string ar, string de, string fr, string ru, string es, string it)
            => new() { ["tr"] = tr, ["en"] = en, ["ar"] = ar, ["de"] = de, ["fr"] = fr, ["ru"] = ru, ["es"] = es, ["it"] = it };
    }
}
