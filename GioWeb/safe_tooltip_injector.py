import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

def safe_wrap(match):
    full_tag = match.group(0)
    icon_match = re.search(r'Icon="([^"]+)"', full_tag)
    if not icon_match: return full_tag
    
    icon = icon_match.group(1)
    tooltip = "Düzenle" if icon == "edit" else ("Sil" if icon == "delete" else "Görüntüle")
    
    # Check if already wrapped - VERY STRICT check
    # We wrap the whole RadzenButton tag, keeping it intact.
    return f'<span data-tooltip="{tooltip}" style="display:inline-block;">{full_tag}</span>'

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename in ["Products.razor", "Categories.razor", "Projects.razor", "Quotes.razor", "Messages.razor", "Blog.razor", "Sliders.razor", "References.razor", "Announcements.razor"]:
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()
            
            # Use negative lookbehind to avoid double wrapping
            # We target RadzenButton tags that have Icon="edit", Icon="delete" or Icon="visibility"
            content = re.sub(r'(?<!inline-block;">)(<RadzenButton[^>]+Icon="(edit|delete|visibility)"[^>]*>)', safe_wrap, content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("SAFE TOOLTIP INJECTION COMPLETED.")
