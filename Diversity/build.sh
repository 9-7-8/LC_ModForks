#!/bin/sh
# Builds the Thunderstore package: sh build.sh <path to IntegrityChaos-Diversity-3.1.0.zip> [game dir]
# Unpacks the original, patches its DLL (patcher/), puts DiversityDungeonGen.dll where the mod looks for it,
# and zips everything with this fork's manifest, README, CHANGELOG, LICENSE and icon into dist/.
set -e
ZIP="$1"; GAME="${2:-C:/Program Files (x86)/Steam/steamapps/common/Lethal Company}"
[ -f "$ZIP" ] || { echo "Usage: sh build.sh <IntegrityChaos-Diversity-3.1.0.zip> [game dir]"; exit 2; }
HERE="$(cd "$(dirname "$0")" && pwd)"
WORK="$HERE/dist/work"; OUT="$HERE/dist/pkg"
rm -rf "$HERE/dist"; mkdir -p "$WORK" "$OUT/Diversity"
unzip -q "$ZIP" -d "$WORK"
[ -f "$WORK/Diversity/Diversity Remastered.dll" ] || { echo "That zip doesn't look like Diversity 3.1.0"; exit 2; }
# the patcher needs the game's DLLs and Diversity's own dependencies to resolve references
DEPS="${DIVERSITY_DEPS:-$APPDATA/Thunderstore Mod Manager/DataFolder/LethalCompany/profiles/MB-Solo-Diversity/BepInEx}"
dotnet run --project "$HERE/patcher" -c Release -- patch "$WORK/Diversity/Diversity Remastered.dll" "$OUT/Diversity/Diversity Remastered.dll" \
  "$GAME/Lethal Company_Data/Managed" "$DEPS/core" "$WORK" "$DEPS/plugins/IntegrityChaos-GraphicsAPI/GraphicsAPI" "$DEPS/plugins/IntegrityChaos-LCCutscene/LCCutscene"
# fix 1: the mod loads these from its own folder
cp "$WORK/DiversityDungeonGen.dll" "$WORK/DiversityLib.dll" "$OUT/Diversity/"
cp "$HERE/thunderstore/manifest.json" "$HERE/thunderstore/icon.png" "$HERE/README.md" "$HERE/CHANGELOG.md" "$HERE/LICENSE-Diversity-CC-BY-NC-SA-4.0.txt" "$OUT/"
VER=$(python -c "import json,sys;print(json.load(open(sys.argv[1]))['version_number'])" "$(cygpath -w "$HERE/thunderstore/manifest.json" 2>/dev/null || echo "$HERE/thunderstore/manifest.json")")
(cd "$OUT" && python -c "
import os, zipfile
with zipfile.ZipFile('../Diversity_v81_Fork-$VER.zip', 'w', zipfile.ZIP_DEFLATED) as z:
    for r, _, fs in os.walk('.'):
        for f in fs:
            p = os.path.join(r, f); z.write(p, os.path.relpath(p, '.'))
")
echo "Built dist/Diversity_v81_Fork-$VER.zip"
