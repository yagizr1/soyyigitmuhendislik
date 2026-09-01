import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # The RZ9980 error means we have an opening <span> without a closing </span>
            # Our previous cleanup script might have missed some or removed too many </span>
            
            # Start fresh: Remove EVERY <span> tag that contains 'data-tooltip' AND any </span> that might be our leftovers
            
            # 1. Remove Any span with data-tooltip
            content = re.sub(r'<span data-tooltip="[^"]+" style="display:inline-block;">', '', content)
            content = re.sub(r'<span data-tooltip="[^"]+">', '', content)
            
            # 2. This is the tricky part: we need to remove closing </span> only if it's a leftover.
            # In most of these admin files, <span> is rarely used except for what I added.
            # But let's be careful.
            
            # Count opening and closing spans
            opens = content.count("<span")
            closes = content.count("</span>")
            
            if opens != closes:
                # If there are more closes than opens, it's likely leftovers
                if closes > opens:
                    # Try to find </span> after RadzenButton and remove them
                    content = re.sub(r'(<RadzenButton[^>]+>)\s*</span>', r'\1', content)
                    content = re.sub(r'(<RadzenButton[^>]+/>)\s*</span>', r'\1', content)
                
                # If there are still more opens than closes, it's the RZ9980 error
                # Let's search for the line with <span> and see if it looks like our tooltip span
                # (handled by the sub above already, but let's do a catch-all for any span with display:inline-block)
                content = re.sub(r'<span style="display:inline-block;">', '', content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("DEEP CLEAN of span tags completed.")
