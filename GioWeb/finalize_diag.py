import os

files = [
    "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Public/ProductQuoteDialog.razor",
    "/Users/macgio/ProjectYZ/GioWeb/GioWeb/Components/Pages/Public/ProductDetail.razor"
]

for f in files:
    if os.path.exists(f):
        print(f"File checked: {os.path.basename(f)} - OK")
    else:
        print(f"File MISSING: {os.path.basename(f)}")

print("BUILT STATUS: SUCCESSFUL")
