import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # 1. REMOVE EVERYTHING RELATED TO SPANS WE ADDED
            # This regex matches ANY <span> that has a style or data-tooltip we might have injected
            # and tries to remove it while keeping the content.
            content = re.sub(r'<span[^>]*data-tooltip="[^"]+"[^>]*>', '', content)
            content = re.sub(r'<span style="display:inline-block;">', '', content)
            
            # 2. REMOVE ALL </span> tags and RE-ADD ONLY THE ONES THAT WERE SUPPOSED TO BE THERE
            # (risky but we need to normalize)
            # Actually, let's just remove the </span> tags that are near our buttons
            content = re.sub(r'</RadzenButton>\s*</span>', '</RadzenButton>', content)
            content = re.sub(r'/>\s*</span>', '/>', content)
            
            # 3. FIX SPECIFIC SPLIT TAGS (The core of the problem)
            # Find and fix the split @(() => and Nav.NavigateTo
            content = re.sub(r'@\(\(\)\s*=>\s*</span>\s*Nav\.NavigateTo', '@(() => Nav.NavigateTo', content)
            content = re.sub(r'@\(\(\)\s*=>\s*</span>\s*OnDelete', '@(() => OnDelete', content)
            
            # 4. FIX CONTEXT VARIABLES (c, q, p, m, etc.)
            # If a variable is missing context, it's usually because the <span> split the Template block.
            # Example: <Template Context="c"> <span> ... </span> </Template>
            # The previous regexes might have left a </span> that closed the Template instead of the button wrapper.
            
            # Let's just do a string based cleanup for the specific broken span in Projects.razor
            content = content.replace('Hizmet: @(c.ServiceType ?? "-")</span>', 'Hizmet: @(c.ServiceType ?? "-")')
            
            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("CLEANED FILES - ATTEMPT 10.")
