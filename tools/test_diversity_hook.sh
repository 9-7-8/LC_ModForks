#!/bin/sh
# OLD: tested the abandoned in-memory IL-hook rework (81.1.0 uses tools/test_diversity_fpts.sh). Diversity v81 Patch: original Diversity 3.1.0 + patch, alone and in the 70-mod MB-PreV81 pack.
HERE="$(cd "$(dirname "$0")" && pwd)"; FORKS="$(cd "$HERE/.." && pwd)"; MB="$FORKS/../modpack-builder"
P="$APPDATA/Thunderstore Mod Manager/DataFolder/LethalCompany/profiles"
OUT="$MB/tests/runs/diversity-hook"; mkdir -p "$OUT"
DPATCH="$FORKS/Diversity/patch/bin/Release/netstandard2.1/DiversityV81Patch.dll"
free_mb() { powershell -NoProfile -Command "[int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1024)" | tr -d '\r'; }
run() {   # profile, label, min free MB
  if [ "$(free_mb)" -lt "$3" ]; then powershell -NoProfile -Command "Get-Process chrome,firefox -ErrorAction SilentlyContinue | Stop-Process -Force -Confirm:\$false"; sleep 8; fi
  echo "free memory: $(free_mb) MB"
  MB_MIN_FREE=$3 sh "$MB/tools/smoketest/run.sh" "$1" > "$OUT/$2.txt" 2>&1
  cp "$P/$1/BepInEx/LogOutput.log" "$OUT/$2.LogOutput.log" 2>/dev/null
  echo "== $2"; sed -n 3,12p "$OUT/$2.txt"
  python -I "$MB/tools/smoketest/errors.py" "$(cygpath -w "$OUT/$2.LogOutput.log")" | head -8
  grep -h "Diversity v81 Patch\]\|Diversity is patched\|Watcher must be\|Added Walker to 41" "$OUT/$2.LogOutput.log" | head -6
  sleep 10
}
for prof in MB-DivPatch MB-PreV81; do
  cp "$DPATCH" "$P/$prof/BepInEx/patchers/9_7_8-Diversity_v81_Patch/"
  rm -rf "$P/$prof/BepInEx/cache/DiversityV81Patch"
done
run MB-DivPatch 1-alone 4500
run MB-PreV81 2-full-pack 5500
echo "ALL DONE"
