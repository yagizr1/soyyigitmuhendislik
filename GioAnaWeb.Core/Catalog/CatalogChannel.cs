namespace GioAnaWeb.Core.Catalog;

/// <summary>
/// GioWeb (kurumsal site) ile GioNextB2C (mağaza) aynı veritabanını, aynı
/// <c>products</c> ve <c>categories</c> tablolarını paylaşır. MySQL sunucusunda
/// <c>lower_case_table_names=1</c> olduğu için B2C'nin <c>Products</c> tablosu ile
/// GioWeb'in <c>products</c> tablosu fiziksel olarak AYNI tablodur.
///
/// Hangi kaydın hangi sitede görüneceğini kanal bayrakları belirler. Bu sınıf o
/// bayrakların tek tanım yeridir — iki uygulama da buradan okur, böylece bir taraf
/// kolon adını değiştirdiğinde diğeri sessizce ayrışmaz.
/// </summary>
public static class CatalogChannel
{
    /// <summary>
    /// Ürünün mağazada görünüp görünmeyeceği. <b>Yeni bir kolon değildir</b> — B2C'de
    /// bu bayrak baştan beri vardı ve 32 sorguda filtre olarak kullanılıyor; ERP
    /// senkronu da bunu yazar. İkinci bir "ShowOnB2C" eklemek iki bayrağın zamanla
    /// ayrışması demek olurdu, o yüzden mevcut kolon kanal bayrağı olarak benimsendi.
    /// </summary>
    public const string ProductOnB2C = "B2C";

    /// <summary>Ürünün kurumsal sitede görünüp görünmeyeceği.</summary>
    public const string ProductOnWeb = "ShowOnWeb";

    /// <summary>
    /// Kategorinin mağazada görünüp görünmeyeceği. Ürünlerin aksine kategorilerde
    /// yerleşik bir bayrak yoktu — B2C tüm kategorileri filtresiz çekiyordu.
    /// </summary>
    public const string CategoryOnB2C = "ShowOnB2C";

    /// <summary>Kategorinin kurumsal sitede görünüp görünmeyeceği.</summary>
    public const string CategoryOnWeb = "ShowOnWeb";
}

/// <summary>
/// Kanal bayrağı taşıyan varlıklar. Dört entity uygular:
/// B2C <c>Products</c> / <c>Category</c>, GioWeb <c>Product</c> / <c>Category</c>.
/// Böylece dört sınıfın bayrak üzerinde anlaştığı derleme anında garanti edilir —
/// biri kolonu yeniden adlandırırsa derleme kırılır, sessizce ayrışmaz.
/// </summary>
/// <remarks>
/// <para><b>Neden entity'lerin tamamı birleştirilmedi:</b></para>
/// <para>
/// B2C <c>Products</c> (78 özellik) ile GioWeb <c>Product</c> (44 özellik) aynı
/// fiziksel tabloya yazıyor ama <b>119 özellikten yalnızca 3'ünü paylaşıyorlar</b>:
/// <c>Slug</c>, <c>IsFeatured</c>, <c>ShowOnWeb</c>. 75 özellik yalnızca B2C'de,
/// 41 özellik yalnızca GioWeb'de.
/// </para>
/// <para>
/// Yani bu ikisi aynı iş nesnesi değil: B2C'ninki NatraERP'den senkronlanan
/// satılabilir stok (<c>stokKodu</c>, <c>StokBakiye</c>, <c>B2Ceklendi</c>),
/// GioWeb'inki elle kürasyonlu vitrin içeriği (<c>NameTr</c>, <c>MetaTitle</c>,
/// galeri, proje referansı). Aynı tabloyu paylaşmalarının sebebi tasarım değil,
/// sunucudaki <c>lower_case_table_names=1</c> ayarı yüzünden oluşan isim çakışması.
/// </para>
/// <para>
/// Tek sınıfta birleştirmek ~119 özellikli, her uygulamanın üçte ikisini yok saydığı
/// bir sınıf üretirdi — bugünkü durumdan daha kötü. Bu yüzden paylaşılan yalnızca
/// gerçekten ortak olan şey: kanal sözleşmesi. Tabloları ileride ayırmaya karar
/// verilirse (GioWeb'inki <c>web_products</c> olur) bu arayüz yine geçerli kalır.
/// </para>
/// </remarks>
public interface IChannelVisible
{
    /// <summary>Kurumsal sitede görünür mü.</summary>
    bool ShowOnWeb { get; set; }
}
