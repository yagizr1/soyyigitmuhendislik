$managerPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Views\_manager.cshtml"
$controllerPath = "c:\ProjectYZ\GioNextB2C\GioNextB2C.Web\Controllers\ManagerController.cs"
$enc = [System.Text.Encoding]::GetEncoding(1254)
$utf8Bom = New-Object System.Text.UTF8Encoding $true

# 1. Update _manager.cshtml
$mText = [System.IO.File]::ReadAllText($managerPath, $enc)
if ($mText -notmatch 'RadzenDialog') {
    $target = '<div class="row bodys">' + "`r`n" + '                        @RenderBody()' + "`r`n" + '                    </div>' + "`r`n" + '                </div>' + "`r`n" + '            </div>' + "`r`n" + '        </div>'
    $replacement = $target + "`r`n" + '        <RadzenDialog />' + "`r`n" + '        <RadzenNotification />' + "`r`n" + '        <RadzenTooltip />' + "`r`n" + '        <RadzenContextMenu />'
    $mText = $mText.Replace($target, $replacement)
    [System.IO.File]::WriteAllText($managerPath, $mText, $utf8Bom)
    Write-Host "_manager.cshtml updated"
}

# 2. Update ManagerController.cs
$cText = [System.IO.File]::ReadAllText($controllerPath, $enc)
if ($cText -notmatch 'manager/markalar') {
    $cTarget = '            return View(mv);' + "`r`n" + '        }' + "`r`n" + "`r`n" + '        [Route("manager/siparisler")]'
    $cReplacement = '            return View(mv);' + "`r`n" + '        }' + "`r`n" + "`r`n" + '        [Route("manager/markalar")]' + "`r`n" + '        public ActionResult BrandList(int page = 1)' + "`r`n" + '        {' + "`r`n" + '            if (CheckAuth() == false)' + "`r`n" + '            {' + "`r`n" + '                return RedirectToAction("login", "manager");' + "`r`n" + '            }' + "`r`n" + '            return View();' + "`r`n" + '        }' + "`r`n" + "`r`n" + '        [Route("manager/siparisler")]'
    
    # Try literal match first
    if ($cText.Contains($cTarget)) {
        $cText = $cText.Replace($cTarget, $cReplacement)
    }
    else {
        # Fallback to a broader match if line endings differ
        $cText = $cText -replace 'return View\(mv\);\s*}\s+\[Route\("manager/siparisler"\)\]', "return View(mv);`r`n        }`r`n`r`n        [Route(`"manager/markalar`")]`r`n        public ActionResult BrandList(int page = 1)`r`n        {`r`n            if (CheckAuth() == false)`r`n            {`r`n                return RedirectToAction(`"login`", `"manager`");`r`n            }`r`n            return View();`r`n        }`r`n`r`n        [Route(`"manager/siparisler`")]"
    }
    [System.IO.File]::WriteAllText($controllerPath, $cText, $utf8Bom)
    Write-Host "ManagerController.cs updated"
}
