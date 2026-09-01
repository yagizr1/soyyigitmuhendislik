import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

# Map of filenames to their typical context variable names
file_context_map = {
    "Products.razor": "p",
    "Projects.razor": "p",
    "Blog.razor": "b",
    "Quotes.razor": "q",
    "Messages.razor": "m",
    "Announcements.razor": "item",
    "Sliders.razor": "s",
    "References.razor": "r",
    "Categories.razor": "c",
    "Collections.razor": "c",
    "PageList.razor": "p"
}

for filename, ctx in file_context_map.items():
    filepath = os.path.join(dir_path, filename)
    if os.path.exists(filepath):
        with open(filepath, "r", encoding="utf-8") as f:
            content = f.read()

        # Fix specific missing span close tags that were causing issues in the middle of lambda/Razor blocks
        # We need to find everywhere where we might have left a broken tag.
        # Let's just do a clean pass again for this file specifically.
        
        # 1. Clean all data-tooltip spans and attributes again (Full Reset)
        content = re.sub(r'<span data-tooltip="[^"]+" style="display:inline-block;">', '', content)
        content = re.sub(r'</span>', '', content)
        content = re.sub(r'\s+data-tooltip="[^"]+"', '', content)

        # 2. Fix variable concatenation if any
        targets = ["Nav.NavigateTo", "OnDelete", "Edit", "OnEdit", "OnView", "_selected", "OnAdd", "EditAnnouncement"]
        for t in targets:
            content = content.replace(f"=> {t}", f"=> {t}")
            content = content.replace(f"=>{t}", f"=> {t}")

        # 3. Add tooltips properly but safely.
        # Instead of wrapping the tag, let's just use the TITLE attribute for now to see if it works, 
        # OR wrap it very carefully only in Templates.
        
        mapping = {
            'edit': 'Düzenle',
            'delete': 'Sil',
            'visibility': 'Görüntüle',
            'build': 'Alternatifler'
        }

        def wrap_safely(match):
            tag = match.group(0)
            for icon, tooltip in mapping.items():
                if f'Icon="{icon}"' in tag:
                    # Only wrap if it's a complete RadzenButton tag correctly ended
                    return f'<span data-tooltip="{tooltip}" style="display:inline-block;">{tag}</span>'
            return tag

        # This regex ensures we match a whole RadzenButton tag that is not split into logic
        pattern = re.compile(r'<RadzenButton\b[^>]*/>', re.DOTALL)
        content = pattern.sub(wrap_safely, content)

        with open(filepath, "w", encoding="utf-8") as f:
            f.write(content)

print("CLEANED AND RE-WRAPPED SAFELY.")
