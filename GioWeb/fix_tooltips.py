import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # Find RadzenButtons with tooltip and wrap them
            # Example: <RadzenButton Icon="edit" data-tooltip="Düzenle" ... />
            # To: <span data-tooltip="Düzenle"><RadzenButton Icon="edit" ... /></span>
            
            pattern = r'(<RadzenButton [^>]*data-tooltip="([^"]+)"[^>]*>)'
            
            def replace_func(match):
                full_tag = match.group(1)
                tooltip_val = match.group(2)
                # Remove data-tooltip from the button tag to clean up
                clean_tag = full_tag.replace(f'data-tooltip="{tooltip_val}"', '').strip()
                # Ensure it still matches a valid tag end
                if not clean_tag.endswith("/>") and not clean_tag.endswith(">"):
                    clean_tag += " />"
                return f'<span data-tooltip="{tooltip_val}">{clean_tag}</span>'

            new_content = re.sub(pattern, replace_func, content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(new_content)
print("Wrapped tooltips in spans.")
