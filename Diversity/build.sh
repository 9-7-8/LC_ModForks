#!/bin/sh
# Builds the Diversity v81 Patch and its Thunderstore zip into dist/. Optional: Core=<profile>/BepInEx/core
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
EXTRA=""; [ -n "$Core" ] && EXTRA="-p:Core=$Core"
dotnet build "$HERE/patch/DiversityV81Patch.csproj" -c Release -v q $EXTRA
OUT="$HERE/dist/pkg"; rm -rf "$HERE/dist"; mkdir -p "$OUT/BepInEx/patchers/DiversityV81Patch"
cp "$HERE/patch/bin/Release/netstandard2.1/DiversityV81Patch.dll" "$OUT/BepInEx/patchers/DiversityV81Patch/"
cp "$HERE/thunderstore/manifest.json" "$HERE/thunderstore/icon.png" "$HERE/thunderstore/README.md" "$HERE/CHANGELOG.md" "$OUT/"
cp "$HERE/../LICENSE" "$OUT/LICENSE"
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
python -I "$(W "$HERE/../tools/package_fork.py")" --check "$(W "$HERE/patch/bin/Release/netstandard2.1/DiversityV81Patch.dll")"   # no test code in a release
VER=$(python -c "import json,sys;print(json.load(open(sys.argv[1]))['version_number'])" "$(W "$HERE/thunderstore/manifest.json")")
python -c "
import os, sys, zipfile
src, dst = sys.argv[1], sys.argv[2]
with zipfile.ZipFile(dst, 'w', zipfile.ZIP_DEFLATED) as z:
    for r, _, fs in os.walk(src):
        for f in fs:
            p = os.path.join(r, f); z.write(p, os.path.relpath(p, src))
" "$(W "$OUT")" "$(W "$HERE/dist")/Diversity_v81_Patch-$VER.zip"
echo "Built dist/Diversity_v81_Patch-$VER.zip"
