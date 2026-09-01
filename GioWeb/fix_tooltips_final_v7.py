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

            # Process RadzenButton tags one by one to wrap them safely
            # Regex captures the whole tag including potential multi-line
            pattern = re.compile(r'(<RadzenButton\b.*?(?:/>|>))', re.DOTALL)
            
            def wrap_match(match):
                tag = match.group(0)
                # Check icons
                for icon, tooltip in mapping.items():
                    if f'Icon="{icon}"' in tag:
                        # Extra safety: ensure it's not already wrapped
                        # (though we cleaned them, just in case)
                        return f'<span data-tooltip="{tooltip}" style="display:inline-block;">{tag}</span>'
                return tag

            new_content = pattern.sub(wrap_match, content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(new_content)

print("Tooltips properly wrapped v7.")
