$path = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Startup.cs"
$enc = [System.Text.Encoding]::GetEncoding(1254)
$utf8Bom = New-Object System.Text.UTF8Encoding $true

$text = [System.IO.File]::ReadAllText($path, $enc)
$target = "Microsoft.AspNetCore.Hosting.IHostingEnvironment"
$replacement = "Microsoft.AspNetCore.Hosting.IWebHostEnvironment"

if ($text.Contains($target)) {
    $text = $text.Replace($target, $replacement)
    [System.IO.File]::WriteAllText($path, $text, $utf8Bom)
    Write-Host "Startup.cs updated successfully"
}
else {
    Write-Host "Target string not found in Startup.cs"
}
