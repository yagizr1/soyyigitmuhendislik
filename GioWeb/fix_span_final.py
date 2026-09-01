import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

for root, dirs, files in os.walk(dir_path):
    for filename in files:
        if filename.endswith(".razor"):
            filepath = os.path.join(root, filename)
            with open(filepath, "r", encoding="utf-8") as f:
                content = f.read()

            # The issue is like: <span style="...">Label: @Variable
            # Missing </span>.
            # We want to find these and close them.
            
            # Pattern: <span style="[^"]+">[^<]+@[^<]+ 
            # This is hard. Let's just fix the specific ones I know:
            content = content.replace('Hizmet: @(c.ServiceType ?? "-")', 'Hizmet: @(c.ServiceType ?? "-")</span>')
            content = content.replace('Müşteri: @(c.ClientName ?? "-")', 'Müşteri: @(c.ClientName ?? "-")</span>')
            content = content.replace('Tür: @q.RequestType', 'Tür: @q.RequestType</span>')
            content = content.replace('İsim: @m.Name', 'İsim: @m.Name</span>')
            content = content.replace('E-posta: @m.Email', 'E-posta: @m.Email</span>')
            content = content.replace('Şehir: @r.City', 'Şehir: @r.City</span>')
            content = content.replace('Sektör: @r.Sector', 'Sektör: @r.Sector</span>')
            content = content.replace('Altbaşlık: @s.SubtitleTr', 'Altbaşlık: @s.SubtitleTr</span>')
            
            # Catch any other <span style="font-size:0.8rem; font-weight:600; color:#475569;">
            # that is NOT closed in the same line/block.
            # But let's just use regex for common patterns found in viewed files
            content = re.sub(r'(<span style="font-size:0.8rem; font-weight:600; color:#475569;">[^<]+@[^<]+)(?!</span>)', r'\1</span>', content)

            with open(filepath, "w", encoding="utf-8") as f:
                f.write(content)

print("FINALLY fixed unclosed spans.")
