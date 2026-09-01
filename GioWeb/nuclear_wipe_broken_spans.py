import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                lines = f.readlines()
            
            new_lines = []
            for line in lines:
                # If a line has <span and no </span>, and it's not a multiline span (rare in these files)
                # target specifically the ones we injected
                if '<span' in line and '</span>' not in line:
                    # Remove the unclosed span start tag
                    line = re.sub(r'<span[^>]*>', '', line)
                new_lines.append(line)
            
            with open(filepath, "w", encoding="utf-8") as f:
                f.writelines(new_lines)

print("NUCLEAR WIPE COMPLETED.")
