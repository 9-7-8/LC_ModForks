"""python -I tools/package_fork.py <fork folder> <built dll> [<plugin subfolder name> [<extra file> ...]]
Makes <fork folder>/dist/<Name>-<version>.zip for Thunderstore: the DLL (and any extra files) in BepInEx/plugins/<subfolder>/, plus manifest.json and
icon.png from <fork folder>/thunderstore/, README.md, CHANGELOG.md and the licence file(s). Refuses if a private word is inside."""
import json, os, re, sys, zipfile
folder, dll = sys.argv[1], sys.argv[2]
man = json.load(open(os.path.join(folder, "thunderstore", "manifest.json"), encoding="utf-8"))
sub = sys.argv[3] if len(sys.argv) > 3 else man["name"]
files = {f"BepInEx/plugins/{sub}/{os.path.basename(dll)}": dll,
         "manifest.json": os.path.join(folder, "thunderstore", "manifest.json"),
         "icon.png": os.path.join(folder, "thunderstore", "icon.png"),
         "README.md": os.path.join(folder, "README.md"),
         "CHANGELOG.md": os.path.join(folder, "CHANGELOG.md")}
for extra in sys.argv[4:]:
    files[f"BepInEx/plugins/{sub}/{os.path.basename(extra)}"] = extra
for lic in os.listdir(folder):
    if lic.upper().startswith("LICENSE"): files[lic] = os.path.join(folder, lic)
# private words to keep out of packages: the same list the pre-push hook uses (kept outside every repo)
words_file = os.path.join(os.path.expanduser("~"), ".git-name-check", "names.txt")
WORDS = [w.strip().lower().encode() for w in open(words_file, encoding="utf-8") if w.strip()] if os.path.exists(words_file) else []
for name, path in files.items():
    data = open(path, "rb").read().lower()
    for bad in WORDS:
        if bad in data or bad.decode().encode("utf-16le") in data:
            sys.exit(f"refusing: a private word was found in {name}")
os.makedirs(os.path.join(folder, "dist"), exist_ok=True)
out = os.path.join(folder, "dist", f'{man["name"]}-{man["version_number"]}.zip')
with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED) as z:
    for name, path in files.items():
        z.write(path, name)
print("built", out)
