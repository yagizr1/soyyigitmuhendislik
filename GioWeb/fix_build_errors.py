import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # 1. REMOVE ALL previous mess
            # Remove any span start with data-tooltip
            content = re.sub(r'<span data-tooltip="[^"]+" style="display:inline-block;">', '', content)
            # Remove all spans
            content = re.sub(r'</span>', '', content)
            # Remove all data-tooltips
            content = re.sub(r'\s+data-tooltip="[^"]+"', '', content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("CLEANED all files to fix build errors.")
