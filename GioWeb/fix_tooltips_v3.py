import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"
for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # Fix the broken <span> placement from my previous bad regex
            # Find: <span data-tooltip="...">RadzenButton ... </span>
            # This is hard to fix by regex because it's split.
            # Best way: strip all <span> with data-tooltip, then redo properly.
            
            # Remove the broken span start tags and end tags
            content = re.sub(r'<span data-tooltip="[^"]+">', '', content)
            content = re.sub(r'</span>', '', content)

            # Ensure we haven't lost data-tooltip inside buttons (some might be there, some not)
            # Redo the data-tooltip mapping for common icons if missing
            if 'Icon="edit"' in content and 'data-tooltip' not in content:
                content = content.replace('Icon="edit"', 'Icon="edit" data-tooltip="Düzenle"')
            if 'Icon="delete"' in content and 'data-tooltip' not in content:
                content = content.replace('Icon="delete"', 'Icon="delete" data-tooltip="Sil"')

            # Now, correctly find RadzenButton tags and wrap them.
            # We look for the entire <RadzenButton ... /> or <RadzenButton ...>...</RadzenButton>
            
            # Simple approach: find everything starting with <RadzenButton and ending with /> or </RadzenButton>
            # But let's focus on the data-tooltip one specifically.
            
            final_content = content
            idx = 0
            while True:
                match = re.search(r'<RadzenButton\b', final_content[idx:])
                if not match:
                    break
                
                start_pos = idx + match.start()
                # Find the end of this tag
                # Account for self-closing or paired tags
                end_of_opening_tag = final_content.find('>', start_pos)
                if end_of_opening_tag == -1:
                    idx = start_pos + 1
                    continue
                
                tag_content = final_content[start_pos:end_of_opening_tag+1]
                
                # Check if it has data-tooltip
                tooltip_match = re.search(r'data-tooltip="([^"]+)"', tag_content)
                if tooltip_match:
                    tooltip_text = tooltip_match.group(1)
                    # Remove it from the tag
                    clean_tag = tag_content.replace(tooltip_match.group(0), '')
                    
                    # Wrap it
                    wrapped = f'<span data-tooltip="{tooltip_text}" style="display:inline-block;">{clean_tag}</span>'
                    final_content = final_content[:start_pos] + wrapped + final_content[end_of_opening_tag+1:]
                    idx = start_pos + len(wrapped)
                else:
                    idx = end_of_opening_tag + 1
            
            with open(filepath, "w", encoding="utf-8") as f:
                f.write(final_content)

print("Safely fixed and wrapped tooltips.")
