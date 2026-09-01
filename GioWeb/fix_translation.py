import os
import re

directory = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
files = ["AboutEdit.razor", "BlogEdit.razor", "PageEdit.razor", "ProductEdit.razor", "ProjectEdit.razor", "Sliders.razor"]

for fname in files:
    path = os.path.join(directory, fname)
    if not os.path.exists(path): continue
    
    with open(path, "r", encoding="utf-8") as f:
        content = f.read()
    
    # Remove GetJsonVal
    content = re.sub(r'private string GetJsonVal[^\}]+} catch { return ""; }\s*}\s*', '', content, flags=re.MULTILINE|re.DOTALL)
    
    if fname == "ProductEdit.razor":
        new_on_translate = """private async Task OnTranslate(string targetLanguage)
    {
        if (string.IsNullOrWhiteSpace(_edit.NameTr)) return;
        _aiLoading = true; StateHasChanged();
        try
        {
            var trName = await AI.TranslateAsync(_edit.NameTr, targetLanguage);
            var trDesc = string.IsNullOrWhiteSpace(_edit.DescTr) ? "" : await AI.TranslateAsync(_edit.DescTr, targetLanguage);

            if (targetLanguage == "English") { _edit.NameEn = trName; _edit.DescEn = trDesc; }
            else if (targetLanguage == "German") { _edit.NameDe = trName; _edit.DescDe = trDesc; }
            else if (targetLanguage == "French") { _edit.NameFr = trName; _edit.DescFr = trDesc; }
            else if (targetLanguage == "Spanish") { _edit.NameEs = trName; _edit.DescEs = trDesc; }
            else if (targetLanguage == "Italian") { _edit.NameIt = trName; _edit.DescIt = trDesc; }
            else if (targetLanguage == "Portuguese") { _edit.NamePt = trName; _edit.DescPt = trDesc; }
            else if (targetLanguage == "Arabic") { _edit.NameAr = trName; _edit.DescAr = trDesc; }
        }
        catch { }
        _aiLoading = false; StateHasChanged();
    }"""
        content = re.sub(r'private async Task OnTranslate\(string targetLanguage\).*?catch { }[\s\n_a-zA-Z\(\);]*?}', new_on_translate, content, flags=re.MULTILINE|re.DOTALL)
        
    elif fname == "Sliders.razor":
        new_on_translate = """private async Task OnTranslate(Slider slide, string targetLanguage)
    {
        if (string.IsNullOrWhiteSpace(slide.TitleTr)) return;
        _aiLoading = true; StateHasChanged();
        try
        {
            var trTitle = await AI.TranslateAsync(slide.TitleTr, targetLanguage);
            var trDesc = string.IsNullOrWhiteSpace(slide.DescriptionTr) ? "" : await AI.TranslateAsync(slide.DescriptionTr, targetLanguage);
            var trBtn = string.IsNullOrWhiteSpace(slide.ButtonTextTr) ? "" : await AI.TranslateAsync(slide.ButtonTextTr, targetLanguage);

            if (targetLanguage == "English") { slide.TitleEn = trTitle; slide.DescriptionEn = trDesc; slide.ButtonTextEn = trBtn; }
            else if (targetLanguage == "German") { slide.TitleDe = trTitle; slide.DescriptionDe = trDesc; slide.ButtonTextDe = trBtn; }
            else if (targetLanguage == "French") { slide.TitleFr = trTitle; slide.DescriptionFr = trDesc; slide.ButtonTextFr = trBtn; }
            else if (targetLanguage == "Spanish") { slide.TitleEs = trTitle; slide.DescriptionEs = trDesc; slide.ButtonTextEs = trBtn; }
            else if (targetLanguage == "Italian") { slide.TitleIt = trTitle; slide.DescriptionIt = trDesc; slide.ButtonTextIt = trBtn; }
            else if (targetLanguage == "Portuguese") { slide.TitlePt = trTitle; slide.DescriptionPt = trDesc; slide.ButtonTextPt = trBtn; }
            else if (targetLanguage == "Arabic") { slide.TitleAr = trTitle; slide.DescriptionAr = trDesc; slide.ButtonTextAr = trBtn; }
        }
        catch { }
        _aiLoading = false; StateHasChanged();
    }"""
        # Note: Sliders.razor might have varying parameters for OnTranslate. I need to be careful. Let's look at Sliders.razor carefully.
        
