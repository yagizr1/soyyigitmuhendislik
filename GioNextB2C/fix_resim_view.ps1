$resimPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\ResimDosyasiOlmayanUrunler.cshtml"
$utf8Bom = New-Object System.Text.UTF8Encoding $true

$content = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.ProductGrid)" render-mode="ServerPrerendered" param-OnlyMissingImages="true" />
"@

[System.IO.File]::WriteAllText($resimPath, $content, $utf8Bom)
Write-Host "ResimDosyasiOlmayanUrunler.cshtml updated"
