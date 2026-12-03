#!/bin/sh
# Builds the v81 fork and its Thunderstore zip into dist/. Optional: ModsDir=<profile>/BepInEx/plugins (see README).
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
EXTRA=""; [ -n "$ModsDir" ] && EXTRA="-p:ModsDir=$ModsDir"
dotnet build "$HERE/loaforcsSoundAPI.LethalCompany/loaforcsSoundAPI.LethalCompany.csproj" -c Release -v q $EXTRA
OUT="$HERE/dist/pkg"; rm -rf "$HERE/dist"; mkdir -p "$OUT/BepInEx/plugins/loaforcsSoundAPI_LethalCompany_v81_Fork"
cp "$HERE/loaforcsSoundAPI.LethalCompany/bin/Release/netstandard2.1/me.loaforc.soundapi.lethalcompany.dll" "$OUT/BepInEx/plugins/loaforcsSoundAPI_LethalCompany_v81_Fork/"
cp "$HERE/thunderstore/manifest.json" "$HERE/thunderstore/icon.png" "$HERE/thunderstore/README.md" "$HERE/CHANGELOG.md" "$HERE/LICENSE" "$OUT/"
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
python -I "$(W "$HERE/../tools/package_fork.py")" --check "$(W "$HERE/loaforcsSoundAPI.LethalCompany/bin/Release/netstandard2.1/me.loaforc.soundapi.lethalcompany.dll")"   # no test code in a release
VER=$(python -c "import json,sys;print(json.load(open(sys.argv[1]))['version_number'])" "$(W "$HERE/thunderstore/manifest.json")")
python -c "
import os, sys, zipfile
src, dst = sys.argv[1], sys.argv[2]
with zipfile.ZipFile(dst, 'w', zipfile.ZIP_DEFLATED) as z:
    for r, _, fs in os.walk(src):
        for f in fs:
            p = os.path.join(r, f); z.write(p, os.path.relpath(p, src))
" "$(W "$OUT")" "$(W "$HERE/dist")/loaforcsSoundAPI_LethalCompany_v81_Fork-$VER.zip"
echo "Built dist/loaforcsSoundAPI_LethalCompany_v81_Fork-$VER.zip"
