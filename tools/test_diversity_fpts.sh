#!/bin/sh
# Diversity v81 Patch 81.1.0 (cached fixed copy + FixPluginTypesSerialization pointed at it). Three runs:
#  1 original Diversity 3.1.0 + patch alone (MB-DivPatch)
#  2 the same + FixPluginTypesSerialization only (MB-DivPatch-FPTS)
#  3 the 70-mod MB-PreV81 pack (has FPTS)
# Each needs all 6 smoke steps, "Diversity is patched!", the Walker added, and no HUDManagerRevamp / "Watcher must be" errors.
HERE="$(cd "$(dirname "$0")" && pwd)"; FORKS="$(cd "$HERE/.." && pwd)"; MB="$FORKS/../modpack-builder"
P="$APPDATA/Thunderstore Mod Manager/DataFolder/LethalCompany/profiles"
OUT="$MB/tests/runs/diversity-fpts"; mkdir -p "$OUT"
DPATCH="$FORKS/Diversity/patch/bin/Release/netstandard2.1/DiversityV81Patch.dll"
free_mb() { powershell -NoProfile -Command "[int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1024)" | tr -d '\r'; }
run() {   # profile, label, min free MB
  if [ "$(free_mb)" -lt "$3" ]; then powershell -NoProfile -Command "Get-Process chrome,firefox -ErrorAction SilentlyContinue | Stop-Process -Force -Confirm:\$false"; sleep 8; fi
  echo "free memory: $(free_mb) MB"
  MB_MIN_FREE=$3 sh "$MB/tools/smoketest/run.sh" "$1" > "$OUT/$2.txt" 2>&1
  cp "$P/$1/BepInEx/LogOutput.log" "$OUT/$2.LogOutput.log" 2>/dev/null
  echo "== $2"; sed -n 3,12p "$OUT/$2.txt"
  python -I "$MB/tools/smoketest/errors.py" "$(cygpath -w "$OUT/$2.LogOutput.log")" | head -8
  echo "HUDManagerRevamp errors: $(grep -c HUDManagerRevamp "$OUT/$2.LogOutput.log")   Watcher-must-be: $(grep -c 'Watcher must be' "$OUT/$2.LogOutput.log")"
  grep -h "Diversity v81 Patch\]\|Diversity is patched\|Added Walker to 41" "$OUT/$2.LogOutput.log" | head -6
  sleep 10
}
# profile 2 = profile 1 + FPTS (patcher and plugin folders) from the full pack
rm -rf "$P/MB-DivPatch-FPTS"; cp -r "$P/MB-DivPatch" "$P/MB-DivPatch-FPTS"
cp -r "$P/MB-PreV81/BepInEx/patchers/Evaisa-FixPluginTypesSerialization" "$P/MB-DivPatch-FPTS/BepInEx/patchers/"
cp -r "$P/MB-PreV81/BepInEx/plugins/Evaisa-FixPluginTypesSerialization" "$P/MB-DivPatch-FPTS/BepInEx/plugins/"
for prof in MB-DivPatch MB-DivPatch-FPTS MB-PreV81; do
  mkdir -p "$P/$prof/BepInEx/patchers/9_7_8-Diversity_v81_Patch"
  cp "$DPATCH" "$P/$prof/BepInEx/patchers/9_7_8-Diversity_v81_Patch/"
  rm -rf "$P/$prof/BepInEx/cache/DiversityV81Patch"
done
run MB-DivPatch 1-alone 4500
run MB-DivPatch-FPTS 2-with-fpts 4500
run MB-PreV81 3-full-pack 5500
echo "ALL DONE"
