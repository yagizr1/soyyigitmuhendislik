import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

def wrap_btn(match):
    full_tag = match.group(0)
    icon = match.group(1)
    
    tooltip_text = "Düzenle"
    if "delete" in icon: tooltip_text = "Sil"
    elif "visibility" in icon: tooltip_text = "Görüntüle"
    elif "add" in icon: tooltip_text = "Ekle"
    
    # Use a more compact span for the tooltip to avoid breaking layout
    return f'<span data-tooltip="{tooltip_text}" style="display:inline-block;">{full_tag}</span>'

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()
            
            # Target RadzenButtons that don't have tooltips yet
            # Looking for Icon="edit", Icon="delete", Icon="visibility"
            # We must be VERY careful not to wrap buttons if they are already wrapped
            
            # Simple replacement for common admin buttons
            # 1. Edit Buttons
            content = re.sub(r'(?<!<span data-tooltip="Düzenle" style="display:inline-block;">)(<RadzenButton[^>]+Icon="edit"[^>]+>)', 
                             r'<span data-tooltip="Düzenle" style="display:inline-block;">\1</span>', content)
            
            # 2. Delete Buttons
            content = re.sub(r'(?<!<span data-tooltip="Sil" style="display:inline-block;">)(<RadzenButton[^>]+Icon="delete"[^>]+>)', 
                             r'<span data-tooltip="Sil" style="display:inline-block;">\1</span>', content)
            
            # 3. View/Visibility Buttons
            content = re.sub(r'(?<!<span data-tooltip="Görüntüle" style="display:inline-block;">)(<RadzenButton[^>]+Icon="visibility"[^>]+>)', 
                             r'<span data-tooltip="Görüntüle" style="display:inline-block;">\1</span>', content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("TOOLTIPS APPLIED SUCCESSFULLY.")
