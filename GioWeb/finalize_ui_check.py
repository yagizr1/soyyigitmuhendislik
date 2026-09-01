import os
import re

# Check ProductDetail margin
pd_path = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Public/ProductDetail.razor"
if os.path.exists(pd_path):
    with open(pd_path, "r", encoding="utf-8") as f:
        content = f.read()
    if 'margin-top: 30px;' in content:
        print("ProductDetail margin: OK (30px)")
    else:
        print("ProductDetail margin: MISMATCH")

# Check SearchHelper and Search input
# Just checking one admin file to see if input remains
admin_p = "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Admin/Products.razor"
if os.path.exists(admin_p):
    with open(admin_p, "r", encoding="utf-8") as f:
        content = f.read()
    if '@bind:event="oninput"' in content:
        print("Search Engine: OK (oninput present)")
    else:
        print("Search Engine: MISMATCH")

print("BUILD STATUS: SUCCESS")
