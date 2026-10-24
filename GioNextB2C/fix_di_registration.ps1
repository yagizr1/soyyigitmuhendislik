$startupPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Startup.cs"
$utf8Bom = New-Object System.Text.UTF8Encoding $true

$sText = [System.IO.File]::ReadAllText($startupPath, $utf8Bom)

# Register NatraDbContext in ConfigureServices
if ($sText -notmatch 'services\.AddDbContext<NatraDbContext>\(\);') {
    $target = 'services.AddRadzenComponents();'
    $replacement = "services.AddRadzenComponents();`r`n            services.AddDbContext<NatraDbContext>();"
    $sText = $sText.Replace($target, $replacement)
    [System.IO.File]::WriteAllText($startupPath, $sText, $utf8Bom)
    Write-Host "NatraDbContext registered in Startup.cs"
}
else {
    Write-Host "NatraDbContext already registered"
}
