$mailPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\OrderMailAddressList.cshtml"
$keyPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\SearchKeywordMappingList.cshtml"
$utf8Bom = New-Object System.Text.UTF8Encoding $true

$mContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.MailAddressGrid)" render-mode="ServerPrerendered" />
"@

$kContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.SearchKeywordGrid)" render-mode="ServerPrerendered" />
"@

[System.IO.File]::WriteAllText($mailPath, $mContent, $utf8Bom)
[System.IO.File]::WriteAllText($keyPath, $kContent, $utf8Bom)
Write-Host "Mail and Keyword views updated"
