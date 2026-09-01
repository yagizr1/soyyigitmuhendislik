import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            content = content.replace('Icon="edit"', 'Icon="edit" data-tooltip="Düzenle"')
            content = content.replace('Icon="delete"', 'Icon="delete" data-tooltip="Sil"')
            content = content.replace('Icon="visibility"', 'Icon="visibility" data-tooltip="Görüntüle"')
            content = content.replace('Icon="build"', 'Icon="build" data-tooltip="Alternatifler"')

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)
print("Replaced tooltips.")
