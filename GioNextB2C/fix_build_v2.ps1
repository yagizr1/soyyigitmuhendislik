$dialogPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Components\ProductEditDialog.razor"
$startupPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Startup.cs"
$utf8Bom = New-Object System.Text.UTF8Encoding $true

# 1. Update ProductEditDialog.razor (Remove Model field)
$dText = [System.IO.File]::ReadAllText($dialogPath, $utf8Bom)
$dTarget = @"
            <div class="col-md-6">
                <RadzenText TextStyle="TextStyle.Subtitle2" TagName="TagName.H3" Text="Model" />
                <RadzenTextBox Name="Model" @bind-Value="@Product.model" Style="width: 100%" />
            </div>
"@
$dText = $dText.Replace($dTarget, "")
[System.IO.File]::WriteAllText($dialogPath, $dText, $utf8Bom)

# 2. Update Startup.cs (Fix IsDevelopment ambiguity)
$sText = [System.IO.File]::ReadAllText($startupPath, $utf8Bom)
$sText = $sText.Replace('if (env.IsDevelopment())', 'if (env.EnvironmentName == "Development")')
[System.IO.File]::WriteAllText($startupPath, $sText, $utf8Bom)

Write-Host "ProductEditDialog.razor and Startup.cs fixed"
