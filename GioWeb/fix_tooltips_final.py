import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # 1. Strip ALL tooltips and broken spans to start from zero
            # Remove any <span> that contains data-tooltip
            content = re.sub(r'<span data-tooltip="[^"]+"[^>]*>', '', content)
            content = re.sub(r'</span>', '', content)
            
            # Remove data-tooltip from RadzenButtons to have a clean slate
            content = re.sub(r'\s+data-tooltip="[^"]+"', '', content)

            # 2. Re-apply tooltips based on Icon names
            # Map of Icon -> Tooltip text
            mapping = {
                'Icon="edit"': 'Düzenle',
                'Icon="delete"': 'Sil',
                'Icon="visibility"': 'Görüntüle',
                'Icon="build"': 'Alternatifler'
            }

            for icon, tooltip in mapping.items():
                # Find the RadzenButton tag and wrap it
                # Logic: Find <RadzenButton ... icon ... />
                # We use a non-greedy catch until />
                
                # Update Icon string to include the tooltip temporarily
                content = content.replace(icon, f'{icon} data-tooltip="{tooltip}"')

            # 3. Now wrap the tags that have the data-tooltip
            final_content = content
            
            # This regex captures the whole RadzenButton tag correctly
            # It matches <RadzenButton ... data-tooltip="..." ... />
            button_pattern = re.compile(r'(<RadzenButton\b[^>]*data-tooltip="([^"]+)"[^>]*>)', re.DOTALL)
            
            def wrap_match(match):
                full_tag = match.group(1)
                tooltip_text = match.group(2)
                # Remove data-tooltip from inside the tag
                cleaned_tag = re.sub(r'\s*data-tooltip="[^"]+"', '', full_tag)
                return f'<span data-tooltip="{tooltip_text}" style="display:inline-block;">{cleaned_tag}</span>'

            final_content = button_pattern.sub(wrap_match, final_content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(final_content)

print("Final Tooltip Fix Applied.")
