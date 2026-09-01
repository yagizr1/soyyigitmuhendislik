import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # 1. TOTAL RESET: Remove all span wrappers and data-tooltips
            # Match <span> tags that have data-tooltip and also capture the trailing </span>
            # This is tricky if other spans exist, so we use a more surgical approach.
            
            # Remove any span start with data-tooltip
            content = re.sub(r'<span data-tooltip="[^"]+" style="display:inline-block;">', '', content)
            # Remove the specific closing spans we added (this is the risky part but in these files we usually don't have other spans around buttons)
            # A safer way to remove </span> is only IF they followed a RadzenButton.
            content = re.sub(r'(<RadzenButton[^>]+>)\s*</span>', r'\1', content)
            content = re.sub(r'(<RadzenButton[^>]+/>)\s*</span>', r'\1', content)
            
            # Clean any remaining data-tooltip inside buttons
            content = re.sub(r'\s+data-tooltip="[^"]+"', '', content)

            # 2. TARGETS
            mapping = {
                'edit': 'Düzenle',
                'delete': 'Sil',
                'visibility': 'Görüntüle',
                'build': 'Alternatifler'
            }

            # 3. REBUILD WITH MULTILINE SUPPORT
            def wrap_logic(text):
                # Search for all RadzenButton tags
                # This regex captures from <RadzenButton to the first /> or >
                pattern = re.compile(r'<RadzenButton\b.*?(?:/>|>)', re.DOTALL)
                
                def replace_match(match):
                    tag = match.group(0)
                    for icon, tooltip in mapping.items():
                        if f'Icon="{icon}"' in tag:
                            return f'<span data-tooltip="{tooltip}" style="display:inline-block;">{tag}</span>'
                    return tag
                
                return pattern.sub(replace_match, text)

            final_content = wrap_logic(content)
            
            with open(filepath, "w", encoding="utf-8") as f:
                f.write(final_content)

print("Tooltips successfully rebuilt v5.")
