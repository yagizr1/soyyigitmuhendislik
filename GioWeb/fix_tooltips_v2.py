import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # First, undo the mess from the previous regex
            # Find patterns like <span data-tooltip="Düzenle"><RadzenButton Icon="edit"  Size="ButtonSize.Small" Click="@(() =></span> Nav.NavigateTo($"/admin/products/edit/{p.Id}"))"
            # And restore the data-tooltip inside RadzenButton temporarily
            content = re.sub(r'<span data-tooltip="([^"]+)">(<RadzenButton [^>]+)</span>', r'\2 data-tooltip="\1"', content)

            # Re-read files to ensure clean state if possible or just use string manipulation
            # Pattern: <RadzenButton Icon="edit" data-tooltip="Düzenle" ... />
            # Better pattern matching the whole RadzenButton tag correctly
            
            # This regex looks for <RadzenButton ... data-tooltip="..." ... /> including multiline
            tag_pattern = re.compile(r'(<RadzenButton\b[^>]*data-tooltip="([^"]+)"[^>]*>)', re.DOTALL)
            
            def wrap_tag(match):
                full_tag = match.group(1)
                tooltip_text = match.group(2)
                # Remove ONLY the data-tooltip attribute from the RadzenButton
                cleaned_tag = re.sub(r'\s*data-tooltip="[^"]+"', '', full_tag)
                return f'<span data-tooltip="{tooltip_text}" style="display:inline-block;">{cleaned_tag}</span>'

            new_content = tag_pattern.sub(wrap_tag, content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(new_content)
print("Correctly wrapped tooltips in spans with inline-block.")
