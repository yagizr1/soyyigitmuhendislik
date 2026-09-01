import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()
            
            # The issue: <span ...>Click="@(() => </span> OnEdit(c))"
            # We need to move the <span> outside the RadzenButton or move the closing span out of the attribute
            
            # Search for cases where </span> is inside a Click attribute
            content = re.sub(r'Click="@\(\(\) => </span>', r'</span>Click="@(() =>', content)
            
            # More generally: if </span> or <span ...> is inside ANY attribute
            content = re.sub(r'Click="@\(\(\) =>\s*</span>\s*', 'Click="@(() => ', content)
            
            # Let's just CLEAN UP ALL SPANS again and do it MANUALLY and SAFELY
            content = re.sub(r'<span data-tooltip="[^"]+" style="display:inline-block;">', '', content)
            content = re.sub(r'</span>(<RadzenButton)', r'\1', content)
            content = re.sub(r'(</RadzenButton>|/>)</span>', r'\1', content)
            
            # Specifically fix the split lambda if any remains
            content = content.replace('Click="@(() => </span>', 'Click="@(() => ')

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("CLEANED LAMBDA SPANS.")
