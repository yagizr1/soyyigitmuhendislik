$catPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\CategoryList.cshtml"
$userPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\Users.cshtml"
$bannerPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Manager\BannerList.cshtml"
$utf8Bom = New-Object System.Text.UTF8Encoding $true

$catContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.CategoryGrid)" render-mode="ServerPrerendered" />
"@

$userContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.UserGrid)" render-mode="ServerPrerendered" />
"@

$bannerContent = @"
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@{
    Layout = "~/Views/_manager.cshtml";
}

<component type="typeof(GioNextB2C.Web.Components.BannerGrid)" render-mode="ServerPrerendered" />
"@

[System.IO.File]::WriteAllText($catPath, $catContent, $utf8Bom)
[System.IO.File]::WriteAllText($userPath, $userContent, $utf8Bom)
[System.IO.File]::WriteAllText($bannerPath, $bannerContent, $utf8Bom)
Write-Host "Category, Users, and Banner views updated"
