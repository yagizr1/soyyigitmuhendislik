import re
import os

files_to_fix = [
    "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/Products.razor",
    "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/References.razor",
    "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/Sliders.razor",
    "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/Support.razor"
]

for filepath in files_to_fix:
    if os.path.exists(filepath):
        with open(filepath, "r", encoding="utf-8") as f:
            content = f.read()
        
        # 1. Close unclosed spans like <span ...>@item.Property
        # We look for spans that contain @ variable but no closing span
        # This is tricky with regex, so we'll do common patterns
        
        # Fix ID: @c.Id pattern
        content = re.sub(r'(<span[^>]*>ID:\s*@[a-z]\.Id)', r'\1</span>', content)
        
        # Fix SortOrder pattern
        content = re.sub(r'(<span[^>]*>Sıra:\s*@[a-z]\.SortOrder)', r'\1</span>', content)
        
        # Fix Switch + Aktif pattern
        content = re.sub(r'(<span[^>]*><RadzenSwitch[^>]+/>\s*Aktif)', r'\1</span>', content)
        
        # Fix Price pattern in Products
        content = re.sub(r'(<span[^>]*>@p\.Price\.ToString\("C2"\))', r'\1</span>', content)

        # Remove double closing spans if we created any
        content = content.replace("</span></span>", "</span>")
        
        with open(filepath, "w", encoding="utf-8") as f:
            f.write(content)

print("FINAL BUILD FIXES APPLIED.")
