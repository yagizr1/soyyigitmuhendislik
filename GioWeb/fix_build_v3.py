import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # Fix all suspected concatenation errors
            # Look for common lambda patterns incorrectly merged
            # Patterns: =>Nav, =>OnDelete, =>Edit, =>OnEdit, =>OnView, =>_selected
            targets = ["Nav.NavigateTo", "OnDelete", "Edit", "OnEdit", "OnView", "_selected", "OnAdd"]
            for t in targets:
                content = content.replace(f"=> {t}", f"=> {t}") # Safe guard
                content = content.replace(f"=>{t}", f"=> {t}")
                content = content.replace(f"=>({t}", f"=> ({t}")

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("FIXED potential Lambda/Method concatenation across all admin files.")
