$dialogPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Components\ProductEditDialog.razor"
$startupPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Startup.cs"
$enc = [System.Text.Encoding]::GetEncoding(1254)
$utf8Bom = New-Object System.Text.UTF8Encoding $true

# 1. Update ProductEditDialog.razor
$dText = [System.IO.File]::ReadAllText($dialogPath, [System.Text.Encoding]::UTF8) # Dialog was created as UTF8
$dText = $dText.Replace('Name="ProductName" @bind-Value="@Product.ProductName"', 'Name="ProductName" @bind-Value="@Product.StokAciklamaB2C"')
$dText = $dText.Replace('Name="Price" @bind-Value="@Product.Price"', 'Name="Price" @bind-Value="@Product.B2Csatisfiyati"')
$dText = $dText.Replace('Name="Stok" @bind-Value="@Product.Stok"', 'Name="Stok" @bind-Value="@Product.StokBakiye"')
[System.IO.File]::WriteAllText($dialogPath, $dText, $utf8Bom)

# 2. Update Startup.cs
$sText = [System.IO.File]::ReadAllText($startupPath, $enc)
if ($sText -notmatch 'using Microsoft.Extensions.Hosting;') {
    $sText = $sText.Insert(0, "using Microsoft.Extensions.Hosting;`r`n")
    [System.IO.File]::WriteAllText($startupPath, $sText, $utf8Bom)
}

Write-Host "ProductEditDialog and Startup.cs updated"
