import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # 1. CLEANUP: Remove ANY existing problematic tooltip spans or data attributes
            # Regex for any <span> with data-tooltip, handling potential split tags
            content = re.sub(r'<span data-tooltip="[^"]+"[^>]*>', '', content)
            content = re.sub(r'</span>', '', content)
            # Remove data-tooltip from within any tag
            content = re.sub(r'\s+data-tooltip="[^"]+"', '', content)

            # 2. DEFINITIONS: Identify targets
            mapping = {
                'edit': 'Düzenle',
                'delete': 'Sil',
                'visibility': 'Görüntüle',
                'build': 'Alternatifler'
            }

            # 3. TRANSFORMATION:
            # We want to find <RadzenButton ... Icon="[icon]" ... /> 
            # and wrap the whole thing.
            
            # Using a very safe approach with find/replace for known patterns 
            # while keeping the rest of the attributes intact.
            
            for icon_key, tooltip_text in mapping.items():
                icon_attr = f'Icon="{icon_key}"'
                
                # We search for RadzenButton tags that contain this icon
                search_idx = 0
                while True:
                    tag_start = content.find('<RadzenButton', search_idx)
                    if tag_start == -1:
                        break
                    
                    tag_end = content.find('>', tag_start)
                    if tag_end == -1:
                        search_idx = tag_start + 1
                        continue
                        
                    tag_full = content[tag_start:tag_end+1]
                    
                    # Check if this specific RadzenButton has our target icon
                    if icon_attr in tag_full:
                        wrapped = f'<span data-tooltip="{tooltip_text}" style="display:inline-block;">{tag_full}</span>'
                        content = content[:tag_start] + wrapped + content[tag_end+1:]
                        search_idx = tag_start + len(wrapped)
                    else:
                        search_idx = tag_end + 1

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print(f"Final logic applied to {dir_path}")
