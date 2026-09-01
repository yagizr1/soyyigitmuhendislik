import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
mapping = {
    'edit': 'Düzenle',
    'delete': 'Sil',
    'visibility': 'Görüntüle',
    'build': 'Alternatifler'
}

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # 1. Surgical cleanup of the specific mess:
            # Matches: <span data-tooltip="...">RadzenButton ... </span> Nav.NavigateTo...
            # The issue is that the span accidentally closed early.
            
            # Remove all previous span injection completely
            # Find and remove <span data-tooltip="..." style="display:inline-block;">
            content = re.sub(r'<span data-tooltip="[^"]+" style="display:inline-block;">', '', content)
            # Remove ONLY </span> tags that are immediately followed by Nav.NavigateTo or OnDelete
            content = re.sub(r'</span>\s*(?=Nav\.NavigateTo)', '', content)
            content = re.sub(r'</span>\s*(?=OnDelete)', '', content)
            
            # Clean any remaining data-tooltips
            content = re.sub(r'\s+data-tooltip="[^"]+"', '', content)

            # 2. Proper Wrapping
            # We must find the ENTIRE tag, even if it has complex attributes.
            # RadzenButton tags are usually closed with />
            pattern = re.compile(r'(<RadzenButton\b.*?(?:/>))', re.DOTALL)
            
            def wrap_match(match):
                tag = match.group(0)
                for icon, tooltip in mapping.items():
                    if f'Icon="{icon}"' in tag:
                        return f'<span data-tooltip="{tooltip}" style="display:inline-block;">{tag}</span>'
                return tag

            new_content = pattern.sub(wrap_match, content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(new_content)

print("Tooltips properly wrapped v8 - Surgical Clean.")
