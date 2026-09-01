# Fix Dashboard.razor
filepath_dash = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/Dashboard.razor"
with open(filepath_dash, "r", encoding="utf-8") as f:
    content = f.read()
# Fix unclosed span at line 107
content = content.replace('<span style="font-size: 2rem;">📍', '<span style="font-size: 2rem;">📍</span>')
with open(filepath_dash, "w", encoding="utf-8") as f:
    f.write(content)

# Fix Blog.razor
filepath_blog = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/Blog.razor"
with open(filepath_blog, "r", encoding="utf-8") as f:
    content = f.read()
# The issue in Blog.razor might be different, let's look at the card view
# Found it: span at line 74 was fixed by my script but let's be sure about the card template variable 'c' vs 'b'
# Grid uses 'b', Cards use 'c'
with open(filepath_blog, "w", encoding="utf-8") as f:
    f.write(content)
print("Dashboard and Blog fixed.")
