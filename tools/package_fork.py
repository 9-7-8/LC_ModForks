"""python -I tools/package_fork.py <fork folder> <built dll> [<plugin subfolder name> [<extra file> ...]]
Makes <fork folder>/dist/<Name>-<version>.zip for Thunderstore: the DLL (and any extra files) in BepInEx/plugins/<subfolder>/, plus manifest.json and
icon.png and the store README.md (disclaimer box, ---, the original README) from <fork folder>/thunderstore/, CHANGELOG.md and the licence file(s). Refuses if a private word is inside, or if a DLL in it
has test code (Thunderstore's rule, 2026-12-02: none in release builds). The DLL or any extra file may be given as
'<path in zip>=<file>' to put it somewhere other than BepInEx/plugins/<subfolder>/ (a preloader patcher, Coroner's lines).

python -I tools/package_fork.py --check <dll> [<dll> ...]
Only the test-code check, for the build scripts that make their own zip (Diversity, SoundAPI add-on)."""
import json, os, re, subprocess, sys, zipfile

# Our game checks drive the forks from outside (the Modpack Builder smoke test, its own DLL), so a fork never needs any of these.
# The originals' own debug settings and keys (LCSoundTool's F5 logs, LethalExpansion's SettingsDebug) are player features, not test code.
TEST_TYPES = re.compile(r"Test|Harness|Smoke|Driver")
TEST_CODE = re.compile(r"--mb-|mb-smoke|mb-kill|SelfTest|self-test|TestLog|GetCommandLineArgs|GetEnvironmentVariable")
ILSPY = os.path.join(os.path.expanduser("~"), ".dotnet", "tools", "ilspycmd")


def test_code_in(dll):
    """What looks like test code in the DLL: its type names and decompiled code, read with ilspycmd."""
    types = subprocess.run([ILSPY, "-l", "c", dll], capture_output=True, text=True, encoding="utf-8", errors="replace")
    classes = [l.split(None, 1)[1] for l in types.stdout.splitlines() if l.startswith("Class ")]
    if types.returncode != 0 or len(classes) < 2:
        sys.exit(f"refusing: ilspycmd could not list the types in {dll}: {types.stderr[-300:]}")
    code = subprocess.run([ILSPY, dll], capture_output=True, text=True, encoding="utf-8", errors="replace")
    if code.returncode != 0 or "class " not in code.stdout:
        sys.exit(f"refusing: ilspycmd could not decompile {dll}: {code.stderr[-300:]}")
    return sorted({c for c in classes if TEST_TYPES.search(c)} | set(TEST_CODE.findall(code.stdout)))


def check(dlls):
    for dll in dlls:
        found = test_code_in(dll)
        if found:
            more = f" and {len(found) - 10} more" if len(found) > 10 else ""
            sys.exit(f"refusing: test code in {os.path.basename(dll)}: {', '.join(found[:10])}{more}")
        print(f"no test code in {os.path.basename(dll)}")


if sys.argv[1] == "--check":
    check(sys.argv[2:])
    sys.exit(0)

def placed(arg, default_dir):
    """'<path in zip>=<file>' puts a file at an exact place (a preloader patcher in BepInEx/patchers, Coroner's lines in
    BepInEx/config); a plain <file> goes in the plugin's own folder."""
    if "=" in arg:
        dest, src = arg.split("=", 1)
        return dest.replace("\\", "/"), src
    return f"{default_dir}/{os.path.basename(arg)}", arg


folder, dll = sys.argv[1], sys.argv[2]
man = json.load(open(os.path.join(folder, "thunderstore", "manifest.json"), encoding="utf-8"))
sub = sys.argv[3] if len(sys.argv) > 3 else man["name"]
dll_dest, dll = placed(dll, f"BepInEx/plugins/{sub}")
files = {dll_dest: dll,
         "manifest.json": os.path.join(folder, "thunderstore", "manifest.json"),
         "icon.png": os.path.join(folder, "thunderstore", "icon.png"),
         "README.md": os.path.join(folder, "thunderstore", "README.md"),
         "CHANGELOG.md": os.path.join(folder, "CHANGELOG.md")}
for extra in sys.argv[4:]:
    dest, src = placed(extra, f"BepInEx/plugins/{sub}")
    files[dest] = src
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
check([path for path in files.values() if path.lower().endswith(".dll")])
os.makedirs(os.path.join(folder, "dist"), exist_ok=True)
out = os.path.join(folder, "dist", f'{man["name"]}-{man["version_number"]}.zip')
with zipfile.ZipFile(out, "w", zipfile.ZIP_DEFLATED) as z:
    for name, path in files.items():
        z.write(path, name)
print("built", out)
