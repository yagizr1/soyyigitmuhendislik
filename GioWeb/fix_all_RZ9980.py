import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

# Common patterns that are currently unclosed in the .razor files
# These usually look like: <span style="...">Label: @Variable
# And need a closing </span>
unclosed_patterns = [
    r'(<span style="font-weight:800; color:#94a3b8; font-size:0.8rem;">ID: @[a-z]\.Id)(?!</span>)',
    r'(<span style="font-size:0.75rem; color:#64748b; font-weight:600;">Bitiş: @\(item\.ExpiryDate\?\.ToString\("dd\.MM\.yyyy"\) \?\? "Yok"\))(?!</span>)',
    r'(<span style="font-size:0.8rem; font-weight:600; color:#475569;">Fiyat: @[a-z]\.Price\.ToString\("N2"\))(?!</span>)',
    r'(<span style="font-size:0.8rem; font-weight:600; color:#475569;">Sıra: @[a-z]\.SortOrder)(?!</span>)',
    r'(<span style="font-size:0.8rem; font-weight:600; color:#475569;">Kategori: @[a-z]\.Category\?\.NameTr)(?!</span>)',
    r'(<span style="font-size:0.85rem; font-weight:700; color:#1e293b;">@[a-z]\.Name)(?!</span>)'
]

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()
            
            original_content = content
            for pattern in unclosed_patterns:
                content = re.sub(pattern, r'\1</span>', content)
            
            # Additional cleanup for Switch labels which were often unclosed
            content = re.sub(r'(<RadzenSwitch[^>]+ /> Aktif)(?!\s*</span>)', r'\1</span>', content)

            if content != original_content:
                with open(filepath, "w", encoding="utf-8") as f:
                    f.write(content)
                print(f"Fixed unclosed tags in {filename}")

print("GLOBAL RZ9980 REPAIR COMPLETE.")
