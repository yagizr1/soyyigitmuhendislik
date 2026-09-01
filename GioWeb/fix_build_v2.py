import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # Clean up the specific concatenation error: @(() =>Nav.
            # Convert to: @(() => Nav.
            # And also () =>OnDelete -> () => OnDelete
            content = content.replace("@(() =>Nav.NavigateTo", "@(() => Nav.NavigateTo")
            content = content.replace("() =>Nav.NavigateTo", "() => Nav.NavigateTo")
            content = content.replace("@(() =>OnDelete", "@(() => OnDelete")
            content = content.replace("() =>OnDelete", "() => OnDelete")

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("FIXED code concatenation errors.")
