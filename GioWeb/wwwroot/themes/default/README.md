# Default Tema Snapshot

Bu klasör, GioWeb'in **14 Haziran 2026** tarihindeki çalışan görsel temasının dondurulmuş kopyasını içerir. Yeni tema/layout varyantları denenirken regresyon olursa buradan geri yüklenir.

## Klasör İçeriği

| Dosya | Karşılığı | Açıklama |
|-------|-----------|----------|
| `snapshot-app.css` | `wwwroot/css/app.css` | Global CSS + mobil responsive catch-all |
| `snapshot-site.js` | `wwwroot/js/site.js` | Cropper + image editor + PNG fix |
| `snapshot-PublicLayout.razor.txt` | `Components/Layout/PublicLayout.razor` | Header + mega menü + mobil drawer + footer |
| `snapshot-Index.razor.txt` | `Components/Pages/Index.razor` | Ana sayfa hero + kategori grid + CTA |
| `snapshot-ProductList.razor.txt` | `Components/Pages/Public/ProductList.razor` | Ürün katalog + filter sidebar |

`.razor.txt` uzantısı bilerek — Blazor compiler bu klasörü tarayıp `@page` çakışması üretmesin diye.

## Git Tag — Tek Komutluk Geri Yükleme

Commit zamanında `theme/default-v1` tag'i atıldı. Geri yüklemek için:

```bash
cd /Users/macgio/ProjectYZ/GioWeb/GioWeb
git checkout theme/default-v1 -- \
  wwwroot/css/app.css \
  wwwroot/js/site.js \
  Components/Layout/PublicLayout.razor \
  Components/Pages/Index.razor \
  Components/Pages/Public/ProductList.razor
git add -A && git commit -m "Restore default theme v1"
dotnet build && dotnet run --urls "http://localhost:5243"
```

Veya bu klasördeki snapshot dosyalarından elle kopyala:
```bash
cp wwwroot/themes/default/snapshot-app.css                wwwroot/css/app.css
cp wwwroot/themes/default/snapshot-site.js                wwwroot/js/site.js
cp wwwroot/themes/default/snapshot-PublicLayout.razor.txt Components/Layout/PublicLayout.razor
cp wwwroot/themes/default/snapshot-Index.razor.txt        Components/Pages/Index.razor
cp wwwroot/themes/default/snapshot-ProductList.razor.txt  Components/Pages/Public/ProductList.razor
```

## Runtime Tema Switch (SiteSettings)

Snapshot dosya bazlı yedek; **runtime tema seçimi** ise SiteSettings tablosundan yönetilir. Default'a dönmek için admin panelinden:

- `site_layout_variant` → `default`
- `site_hero_variant` → `default`
- `site_products_variant` → `default`
- `site_footer_variant` → `default`

Bunlar default değerken bu klasördeki snapshot ile aynı görüntü çıkar.

## Yeni Snapshot Eklemek

İlerde başka bir noktayı dondurmak için: bu klasörü kopyalayıp `wwwroot/themes/default-v2/` gibi sürümle, yeni tag `theme/default-v2` at, README'ye not düş.
