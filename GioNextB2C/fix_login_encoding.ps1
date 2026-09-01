# Fix AdminLogin.cshtml - rewrite with proper Turkish characters
$path = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\Account\AdminLogin.cshtml"
$enc = [System.Text.Encoding]::GetEncoding(1254)
$text = [System.IO.File]::ReadAllText($path, $enc)

# Fix corrupted Turkish characters
$text = $text.Replace([char]0xFFFD + "ifre Giriniz", "Sifre Giriniz")
$text = $text.Replace([char]0xFFFD + "ifremi Unuttum", "Sifremi Unuttum")

# Better approach: just replace the known broken strings with correct ones
# Read as bytes and fix
$bytes = [System.IO.File]::ReadAllBytes($path)
$text = [System.Text.Encoding]::GetEncoding(1254).GetString($bytes)

# The issue is that the file was saved with mixed encoding
# Let's write it fresh with proper Turkish
$text = $text -replace 'Giri.{1,2} yap', 'Giris yap'
$text = $text -replace 'Giri.{1,2} Yap', 'Giris Yap'

Write-Host "Attempting character fix..."

# Write as UTF-8 with BOM so .NET 8 Razor reads it correctly
$utf8Bom = New-Object System.Text.UTF8Encoding $true
[System.IO.File]::WriteAllText($path, $text, $utf8Bom)
Write-Host "Step 1 done - converted to UTF-8 BOM"
