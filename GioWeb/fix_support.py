filepath = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/Support.razor"
with open(filepath, "r", encoding="utf-8") as f:
    lines = f.readlines()

new_lines = []
for line in lines:
    if 'Misafir #@s.SessionId.Substring(0, 4)' in line and '</span>' not in line:
        line = line.replace('Misafir #@s.SessionId.Substring(0, 4)', 'Misafir #@s.SessionId.Substring(0, 4)</span>')
    if '@s.LastMessageTime.ToShortTimeString()' in line and '</span>' not in line:
        line = line.replace('@s.LastMessageTime.ToShortTimeString()', '@s.LastMessageTime.ToShortTimeString()</span>')
    new_lines.append(line)

with open(filepath, "w", encoding="utf-8") as f:
    f.writelines(new_lines)
print("Support.razor fixed.")
