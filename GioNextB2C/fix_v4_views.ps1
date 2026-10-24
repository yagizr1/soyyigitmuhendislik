$bankPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\Bank.cshtml"
$shipPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\Shipment.cshtml"
$pagePath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\PageList.cshtml"
$utf8Bom = New-Object System.Text.UTF8Encoding $true

$bContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.BankGrid)" render-mode="ServerPrerendered" />
"@

$sContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.ShipmentGrid)" render-mode="ServerPrerendered" />
"@

$pContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.PageGrid)" render-mode="ServerPrerendered" />
"@

[System.IO.File]::WriteAllText($bankPath, $bContent, $utf8Bom)
[System.IO.File]::WriteAllText($shipPath, $sContent, $utf8Bom)
[System.IO.File]::WriteAllText($pagePath, $pContent, $utf8Bom)
Write-Host "Bank, Shipment, and Page views updated"
