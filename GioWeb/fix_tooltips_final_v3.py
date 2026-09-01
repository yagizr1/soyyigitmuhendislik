import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # 1. CLEANUP EVERYTHING
            # Remove any span that has data-tooltip
            content = re.sub(r'<span data-tooltip="[^"]+"[^>]*>', '', content)
            content = re.sub(r'</span>', '', content)
            # Remove any data-tooltip attribute
            content = re.sub(r'\s+data-tooltip="[^"]+"', '', content)

            # 2. TARGET MAPPING
            mapping = {
                'edit': 'Düzenle',
                'delete': 'Sil',
                'visibility': 'Görüntüle',
                'build': 'Alternatifler'
            }

            # 3. REPLACEMENT
            # Find RadzenButton tags. They usually look like:
            # <RadzenButton Icon="..." ... /> OR <RadzenButton ...>...</RadzenButton>
            
            final_content = content
            
            for icon_key, tooltip_text in mapping.items():
                icon_pattern = f'Icon="{icon_key}"'
                
                # We need to find the START of the RadzenButton this icon belongs to
                pos = 0
                while True:
                    match_icon = final_content.find(icon_pattern, pos)
                    if match_icon == -1:
                        break
                    
                    # Look back for the nearest <RadzenButton
                    btn_start = final_content.rfind('<RadzenButton', 0, match_icon)
                    if btn_start == -1:
                        pos = match_icon + len(icon_pattern)
                        continue
                    
                    # Look forward for the end of the opening tag >
                    btn_open_end = final_content.find('>', match_icon)
                    if btn_open_end == -1:
                         pos = match_icon + len(icon_pattern)
                         continue
                         
                    tag_full = final_content[btn_start:btn_open_end+1]
                    
                    # Double check it's the correct tag
                    if icon_pattern in tag_full:
                        wrapped = f'<span data-tooltip="{tooltip_text}" style="display:inline-block;">{tag_full}</span>'
                        final_content = final_content[:btn_start] + wrapped + final_content[btn_open_end+1:]
                        pos = btn_start + len(wrapped)
                    else:
                        pos = match_icon + len(icon_pattern)
            
            with open(filepath, "w", encoding="utf-8") as f:
                f.write(final_content)

print("Tooltips cleaned and properly wrapped.")
