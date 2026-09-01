import os
import re

dir_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/"

files_to_fix = [
    ("Messages.razor", [
        (r'<span style="font-weight:800; color:#94a3b8; font-size:0.8rem;">@c.CreatedAt.ToString\("dd.MMM HH:mm"\)', 
         r'<span style="font-weight:800; color:#94a3b8; font-size:0.8rem;">@c.CreatedAt.ToString("dd.MMM HH:mm")</span>'),
        (r'<span style="font-size:0.85rem; color:#475569; font-weight:600;"><RadzenIcon Icon="email" Style="font-size:16px;vertical-align:text-bottom;"/> @c.Email',
         r'<span style="font-size:0.85rem; color:#475569; font-weight:600;"><RadzenIcon Icon="email" Style="font-size:16px;vertical-align:text-bottom;"/> @c.Email</span>'),
        (r'<span style="font-size:0.85rem; color:#475569; font-weight:600;"><RadzenIcon Icon="phone" Style="font-size:16px;vertical-align:text-bottom;"/> @c.Phone',
         r'<span style="font-size:0.85rem; color:#475569; font-weight:600;"><RadzenIcon Icon="phone" Style="font-size:16px;vertical-align:text-bottom;"/> @c.Phone</span>')
    ]),
    ("Products.razor", [
        (r'<span style="font-weight:800; color:#94a3b8; font-size:0.8rem;">ID: @p.Id',
         r'<span style="font-weight:800; color:#94a3b8; font-size:0.8rem;">ID: @p.Id</span>'),
        (r'<span style="font-size:0.8rem; font-weight:600; color:#475569;">Fiyat: @p.Price.ToString\("N2"\)',
         r'<span style="font-size:0.8rem; font-weight:600; color:#475569;">Fiyat: @p.Price.ToString("N2")</span>'),
        (r'<span style="display:flex; align-items:center; gap:5px; font-size:0.8rem; color:#475569; font-weight:700;">\s*<RadzenSwitch Value="@p.IsActive" Disabled="true" Style="transform:scale\(0.8\);" /> Aktif',
         r'<span style="display:flex; align-items:center; gap:5px; font-size:0.8rem; color:#475569; font-weight:700;"><RadzenSwitch Value="@p.IsActive" Disabled="true" Style="transform:scale(0.8);" /> Aktif</span>')
    ]),
    ("PageList.razor", [
        (r'<span style="font-weight:800; color:#94a3b8; font-size:0.8rem;">ID: @p.Id',
         r'<span style="font-weight:800; color:#94a3b8; font-size:0.8rem;">ID: @p.Id</span>'),
        (r'<span style="display:flex; align-items:center; gap:5px; font-size:0.8rem; color:#475569; font-weight:700;">\s*<RadzenSwitch Value="@p.IsActive" Disabled="true" Style="transform:scale\(0.8\);" /> Aktif',
         r'<span style="display:flex; align-items:center; gap:5px; font-size:0.8rem; color:#475569; font-weight:700;"><RadzenSwitch Value="@p.IsActive" Disabled="true" Style="transform:scale(0.8);" /> Aktif</span>')
    ]),
    ("Dashboard.razor", [
         (r'<span style="font-size:0.85rem; font-weight:700; color:#1e293b;">@m.Name\s*<span style="font-size:0.75rem; color:#64748b; font-weight:600;">\s*@m.CreatedAt.ToString\("HH:mm"\)',
          r'<span style="font-size:0.85rem; font-weight:700; color:#1e293b;">@m.Name</span><span style="font-size:0.75rem; color:#64748b; font-weight:600;">@m.CreatedAt.ToString("HH:mm")</span>')
    ])
]

for filename, repairs in files_to_fix:
    filepath = os.path.join(dir_path, filename)
    if os.path.exists(filepath):
        with open(filepath, "r", encoding="utf-8") as f:
            content = f.read()
        
        for pattern, replacement in repairs:
            content = re.sub(pattern, replacement, content)
            
        with open(filepath, "w", encoding="utf-8") as f:
            f.write(content)

print("ADMIN ERROR REPAIR COMPLETE.")
