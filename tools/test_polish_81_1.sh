#!/bin/sh
# Game tests for the 81.1.0 polish of the SoundAPI add-on fork and the Diversity v81 Patch.
# Waits until ../.soundpolish-tests-done exists and no game is running, then:
#  1 MB-Fork-SoundAPI   fork 81.1.0 + original 1.0.2, no LethalLevelLoader
#  2 MB-DivPatch        original Diversity 3.1.0 + patch 81.1.0 (fresh cache)
#  3 MB-DivPatch again  (cached copy)
#  4 MB-PreV81          70-mod pack: LethalLevelLoader, LETHALRESONANCE (961 sounds), original Diversity + patch, SoundAPI fork
HERE="$(cd "$(dirname "$0")" && pwd)"; FORKS="$(cd "$HERE/.." && pwd)"; MB="$FORKS/../modpack-builder"
P="$APPDATA/Thunderstore Mod Manager/DataFolder/LethalCompany/profiles"
OUT="$MB/tests/runs/polish-81.1.0"; mkdir -p "$OUT"
running() { tasklist //FI "IMAGENAME eq Lethal Company.exe" //NH | grep -qi "lethal company"; }
until [ -f "$FORKS/../.soundpolish-tests-done" ] && ! running; do sleep 20; done
echo "game free: $(date)"
free_mb() { powershell -NoProfile -Command "[int]((Get-CimInstance Win32_OperatingSystem).FreePhysicalMemory/1024)" | tr -d '\r'; }
make_room() {   # closing Chrome or Firefox to free memory was allowed for these runs; never Steam
  if [ "$(free_mb)" -lt "$1" ]; then
    powershell -NoProfile -Command "Get-Process chrome,firefox -ErrorAction SilentlyContinue | Stop-Process -Force -Confirm:\$false"; sleep 8
  fi
  echo "free memory: $(free_mb) MB"
}
SAPI="$FORKS/loaforcsSoundAPI_LethalCompany/loaforcsSoundAPI.LethalCompany/bin/Release/netstandard2.1/me.loaforc.soundapi.lethalcompany.dll"
DPATCH="$FORKS/Diversity/patch/bin/Release/netstandard2.1/DiversityV81Patch.dll"
run() {   # profile, label, min free MB
  make_room "$3"
  MB_MIN_FREE=$3 sh "$MB/tools/smoketest/run.sh" "$1" > "$OUT/$2.txt" 2>&1
  cp "$P/$1/BepInEx/LogOutput.log" "$OUT/$2.LogOutput.log" 2>/dev/null
  echo "== $2"; sed -n 3,12p "$OUT/$2.txt"
  python -I "$MB/tools/smoketest/errors.py" "$(cygpath -w "$OUT/$2.LogOutput.log")" | head -8
  sleep 10
}
# 1 SoundAPI fork alone (with the original present, no LLL)
cp "$SAPI" "$P/MB-Fork-SoundAPI/BepInEx/plugins/SoundAPI_LC_v81_Fork/"
run MB-Fork-SoundAPI 1-soundapi-alone 4500
grep -h "Skipping \[loaforcs\|Loading \[loaforcsSoundAPI\|soundapi.lethalcompany\]" "$OUT/1-soundapi-alone.LogOutput.log" | head -5
# 2-3 Diversity: original + patch, fresh cache then cached
cp "$DPATCH" "$P/MB-DivPatch/BepInEx/patchers/9_7_8-Diversity_v81_Patch/"
rm -rf "$P/MB-DivPatch/BepInEx/cache/DiversityV81Patch"
run MB-DivPatch 2-diversity-fresh 4500
grep -h "Diversity v81 Patch\]\|Diversity is patched\|Added Walker to 41" "$OUT/2-diversity-fresh.LogOutput.log" | head -6
run MB-DivPatch 3-diversity-cached 4500
grep -h "Diversity v81 Patch\]" "$OUT/3-diversity-cached.LogOutput.log" | head -4
ls "$P/MB-DivPatch/BepInEx/cache/DiversityV81Patch"
# 4 full pack: swap the old (rejected) Diversity fork package for the patch, update the SoundAPI fork
rm -rf "$P/MB-PreV81/BepInEx/plugins/9_7_8-Diversity_v81_Fork"
mkdir -p "$P/MB-PreV81/BepInEx/patchers/9_7_8-Diversity_v81_Patch"
cp "$DPATCH" "$P/MB-PreV81/BepInEx/patchers/9_7_8-Diversity_v81_Patch/"
cp "$SAPI" "$P/MB-PreV81/BepInEx/plugins/9_7_8-loaforcsSoundAPI_LethalCompany_v81_Fork/loaforcsSoundAPI_LethalCompany_v81_Fork/" 2>/dev/null || \
  find "$P/MB-PreV81/BepInEx/plugins/9_7_8-loaforcsSoundAPI_LethalCompany_v81_Fork" -name "me.loaforc.soundapi.lethalcompany.dll" -exec cp "$SAPI" {} \;
rm -rf "$P/MB-PreV81/BepInEx/cache/DiversityV81Patch"
run MB-PreV81 4-full-pack 5500
grep -h "Skipping \[\|Diversity v81 Patch\]\|Diversity is patched\|LethalLevelLoader found\|(Step 4) Started loading" "$OUT/4-full-pack.LogOutput.log" | head -10
echo "ALL DONE $(date)"
