namespace GioWeb.Models;

// Header düzeni — PublicLayout.razor switch'i bu enum'a göre componenti seçer.
public enum LayoutVariant
{
    Default = 0,
    Frues1 = 1,  // logo sol + nav center + sağ ikon stack (klasik shop header)
    Frues2 = 2,  // nav sol + logo center + sağ lang/currency/ikon
    Frues3 = 3,  // logo sol + nav center + ikonlar (gevşek aralık)
    Frues4 = 4,  // sol hamburger + logo center + sağ ikon
    Frues5 = 5,  // logo sol + nav center (Frues1 benzeri)
}

// Ana sayfa hero kompozisyonu — Index.razor switch'i bu enum'a göre componenti seçer.
public enum HeroVariant
{
    Default = 0,
    Frues1Classic = 1,    // sol metin + sağ büyük görsel, prev/next ok
    Frues2Discount = 2,   // sol "DISCOUNT %X" üst etiket + büyük başlık
    Frues3DualCard = 3,   // 2 yan yana kart grid
    Frues4FullBleed = 4,  // full-bleed dark görsel + center overlay
    Frues5Grid = 5,       // 6'lık asymmetric kategori grid
}

// /urunler katalog sayfası varyantı.
public enum ProductsVariant
{
    Default = 0,
    FruesSageCircles = 1,  // sage hero + circular kategori ikonu band
}

// Footer varyantı.
public enum FooterVariant
{
    Default = 0,
    FruesClean4Col = 1,  // 4 kolon + newsletter + payment icons
}
