$modelPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\ModelList.cshtml"
$orderPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\OrderList.cshtml"
$utf8Bom = New-Object System.Text.UTF8Encoding $true

$mContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.ModelGrid)" render-mode="ServerPrerendered" />
"@

$oContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.OrderGrid)" render-mode="ServerPrerendered" />
"@

[System.IO.File]::WriteAllText($modelPath, $mContent, $utf8Bom)
[System.IO.File]::WriteAllText($orderPath, $oContent, $utf8Bom)
Write-Host "ModelList.cshtml and OrderList.cshtml updated"
