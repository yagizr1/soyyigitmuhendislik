import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()
            
            # Wiping strategy for broken spans from the previous script
            # 1. Remove spans that start with 'data-tooltip' or just style but no closing
            # 2. To be safe, we will specifically target the suspicious spans at line starts or inside templates
            
            # Remove any span that stays open before a div or h4 or another tag
            content = re.sub(r'<span style="font-weight:800; color:#94a3b8; font-size:0.8rem;">(ID: @[a-z]\.Id)\s*(?=</div>)', r'<span>\1</span>', content)
            content = re.sub(r'<span style="font-size:0.8rem; font-weight:600; color:#475569;">(@[a-z]\.Slug)\s*(?=</div>)', r'<span>\1</span>', content)
            content = re.sub(r'<span style="font-weight:800; color:#94a3b8; font-size:0.8rem;">(@q\.CreatedAt\.ToString\("[^"]+"\))\s*(?=</div>)', r'<span>\1</span>', content)
            content = re.sub(r'<span style="font-size:2rem;">📍\s*(?=<div>)', r'<span>📍</span>', content)
            
            # If still unclosed tags like <span ...>ID: @c.Id  at the end of line
            content = re.sub(r'<span[^>]*>(ID: @[a-z]\.Id)\s*\n', r'<span>\1</span>\n', content)
            content = re.sub(r'<span[^>]*>(Sıra: @[a-z]\.SortOrder)\s*\n', r'<span>\1</span>\n', content)
            
            # Let's fix the specific ones from the build log
            content = content.replace('<span style="font-size:2rem;">📍', '<span>📍</span>')
            
            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("WIPED ALL SUSPICIOUS SPANS.")
