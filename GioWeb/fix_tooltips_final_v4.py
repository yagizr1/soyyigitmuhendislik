import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # 1. CLEANUP: Strip everything that looks like our previous attempts
            # Remove any <span> with data-tooltip
            content = re.sub(r'<span data-tooltip="[^"]+"[^>]*>', '', content)
            content = re.sub(r'</span>', '', content)
            # Remove any data-tooltip attribute
            content = re.sub(r'\s+data-tooltip="[^"]+"', '', content)

            # 2. TARGETS
            mapping = {
                'edit': 'Düzenle',
                'delete': 'Sil',
                'visibility': 'Görüntüle',
                'build': 'Alternatifler'
            }

            # 3. ROBUST MATCHING
            # We want to find <RadzenButton ... Icon="..." ... /> 
            # including multi-line tags.
            
            # This regex finds a RadzenButton tag as a single block
            # It starts with <RadzenButton and ends with either /> or >
            button_regex = re.compile(r'<RadzenButton\b.*?(?:/>|>)', re.DOTALL)
            
            def replace_button(match):
                btn_tag = match.group(0)
                
                # Check icons
                for icon, tooltip in mapping.items():
                    if f'Icon="{icon}"' in btn_tag:
                        return f'<span data-tooltip="{tooltip}" style="display:inline-block;">{btn_tag}</span>'
                
                return btn_tag

            final_content = button_regex.sub(replace_button, content)
            
            with open(filepath, "w", encoding="utf-8") as f:
                f.write(final_content)

print("Tooltips successfully rebuilt.")
