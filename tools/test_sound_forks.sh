#!/bin/sh
# Game tests for the LCSoundTool and CustomSounds v81 forks (one player, smoke test: menu, new save, land, die, leave, quit).
#  1 originals only (baseline)   2 originals + forks (forks must win)   3 forks only + sound packs   4 forks alone
# Uses the Modpack Builder smoke test (../modpack-builder/tools/smoketest). Profiles are MB-SoundForks-*.
HERE="$(cd "$(dirname "$0")/.." && pwd)"
RUN="$HERE/../modpack-builder/tools/smoketest/run.sh"
ROOT="$APPDATA/Thunderstore Mod Manager/DataFolder/LethalCompany/profiles"
BASE="$ROOT/MB-SoundForks-Both"
OUTDIR="$HERE/../modpack-builder/tests/runs/sound-forks"; mkdir -p "$OUTDIR"
put_forks() {
  mkdir -p "$1/BepInEx/plugins/9_7_8-LCSoundTool_v81_Fork" "$1/BepInEx/plugins/9_7_8-CustomSounds_v81_Fork"
  cp "$HERE/LCSoundTool/bin/Release/netstandard2.1/LC_SoundTool.dll" "$1/BepInEx/plugins/9_7_8-LCSoundTool_v81_Fork/"
  cp "$HERE/CustomSounds/src/bin/Release/netstandard2.1/CustomSounds.dll" "$1/BepInEx/plugins/9_7_8-CustomSounds_v81_Fork/"
}
report() {
  L="$ROOT/$1/BepInEx/LogOutput.log"
  cp "$L" "$OUTDIR/$2-LogOutput.log"; cp "$ROOT/$1/BepInEx/mb-smoke.txt" "$OUTDIR/$2-mb-smoke.txt" 2>/dev/null
  echo "== $2"
  sed -n '1,2p' "$ROOT/$1/BepInEx/mb-smoke.txt"
  grep -c "OK " "$ROOT/$1/BepInEx/mb-smoke.txt" | sed 's/^/steps OK: /'
  grep -E "Skipping \[|Loading \[(LC Sound|Custom Sounds)" "$L" | cut -c1-160
  printf "clips loaded: "; grep -c "Finished loading AudioClip" "$L"
  printf "errors/exceptions in log: "; grep -c "^\[Error\|^\[Fatal" "$L"
  grep -E "^\[(Error|Fatal)" "$L" | cut -c1-160 | sort | uniq -c | sort -rn | head -6
}
copy() { rm -rf "$ROOT/$2"; cp -r "$ROOT/$1" "$ROOT/$2"; rm -f "$ROOT/$2/BepInEx/LogOutput.log" "$ROOT/$2/BepInEx/mb-smoke.txt"; }

copy MB-SoundForks-Both MB-SoundForks-Orig
MB_MIN_FREE=4500 sh "$RUN" MB-SoundForks-Orig > /dev/null; report MB-SoundForks-Orig 1-originals-only; sleep 10

copy MB-SoundForks-Orig MB-SoundForks-Both2; put_forks "$ROOT/MB-SoundForks-Both2"
MB_MIN_FREE=4500 sh "$RUN" MB-SoundForks-Both2 > /dev/null; report MB-SoundForks-Both2 2-originals-plus-forks; sleep 10

copy MB-SoundForks-Orig MB-SoundForks-ForksOnly; rm -rf "$ROOT/MB-SoundForks-ForksOnly/BepInEx/plugins/no00ob-LCSoundTool" "$ROOT/MB-SoundForks-ForksOnly/BepInEx/plugins/Clementinise-CustomSounds"
put_forks "$ROOT/MB-SoundForks-ForksOnly"
MB_MIN_FREE=4500 sh "$RUN" MB-SoundForks-ForksOnly > /dev/null; report MB-SoundForks-ForksOnly 3-forks-only-with-packs; sleep 10

copy MB-SoundForks-ForksOnly MB-SoundForks-Alone; rm -rf "$ROOT/MB-SoundForks-Alone/BepInEx/plugins/Juustiiin-DIO_Thumper" "$ROOT/MB-SoundForks-Alone/BepInEx/plugins/SkrimpGang-AAAAAGHH" "$ROOT/MB-SoundForks-Alone/BepInEx/plugins/AriDev-JesterFree"
MB_MIN_FREE=4500 sh "$RUN" MB-SoundForks-Alone > /dev/null; report MB-SoundForks-Alone 4-forks-alone
