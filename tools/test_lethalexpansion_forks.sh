#!/bin/sh
# Game tests for the LethalExpansion and LethalExpansionCore v81 forks (one player, Modpack Builder smoke test:
# menu, new save, land, die, ship leaves, orbit). Profiles are MB-LE-*; nothing touches a real pack.
# Usage: sh tools/test_lethalexpansion_forks.sh <test> [<test> ...]
#   le-orig      original LethalExpansion alone (baseline: broken)
#   le-both      original LethalExpansion + the LE fork (BepInEx must skip the original)
#   le-alone     LE fork alone
#   core-both    original LethalExpansionCore + the Core fork
#   core-alone   Core fork alone
#   le-mods      LE fork (+ original, as Thunderstore installs it) + Springfield, AllTheScrap, Druggie, Trophy; lands on Springfield
#   core-mods    Core fork (+ original) + PlushiesPlus, AlltheScrapsMod, MikuScrap
#   mixed        both forks (+ both originals) + Springfield + PlushiesPlus (Core takes over, as the originals do)
# Needs the original packages and the listed mods unzipped in $LE_DL/<Namespace-Name>/ (see the README's test notes).
HERE="$(cd "$(dirname "$0")/.." && pwd)"
RUN="$HERE/../modpack-builder/tools/smoketest/run.sh"
ROOT="$APPDATA/Thunderstore Mod Manager/DataFolder/LethalCompany/profiles"
BASE="$ROOT/MB-Solo-LethalExpansionCore"          # an empty BepInExPack profile + its BepInEx.cfg
DL="${LE_DL:?set LE_DL to the folder with the unzipped packages}"
OUTDIR="$HERE/../modpack-builder/tests/runs/lethalexpansion-forks"; mkdir -p "$OUTDIR"

fresh() {   # fresh <profile>: BepInExPack only
  rm -rf "$ROOT/$1" || { echo "profile $1 is in use: skipped"; return 1; }
  mkdir -p "$ROOT/$1/BepInEx/plugins" "$ROOT/$1/BepInEx/config"
  cp -r "$BASE/BepInEx/core" "$BASE/BepInEx/patchers" "$ROOT/$1/BepInEx/" 2>/dev/null
  cp "$BASE/BepInEx/config/BepInEx.cfg" "$ROOT/$1/BepInEx/config/"
  cp "$BASE/doorstop_config.ini" "$BASE/winhttp.dll" "$ROOT/$1/"
  [ -f "$BASE/.doorstop_version" ] && cp "$BASE/.doorstop_version" "$ROOT/$1/"
}
add_pkg() { # add_pkg <profile> <Namespace-Name>: as the mod manager installs it (BepInEx/plugins/X/... -> plugins/<Ns-Name>/X/...)
  D="$ROOT/$1/BepInEx/plugins/$2"; mkdir -p "$D"; S="$DL/$2"
  if [ -d "$S/BepInEx/plugins" ]; then cp -r "$S/BepInEx/plugins/." "$D/"; else cp -r "$S/." "$D/"; fi
  rm -rf "$D/BepInEx"
}
add_fork() { # add_fork <profile> <zip>
  N="9_7_8-$(basename "$2" | sed 's/-81\..*//')"; D="$ROOT/$1/BepInEx/plugins/$N"; mkdir -p "$D"
  X="$(mktemp -d)"; unzip -q -o "$2" -d "$X"; cp -r "$X/BepInEx/plugins/." "$D/"; cp "$X"/*.json "$X"/*.md "$X"/*.png "$D/"; rm -rf "$X"
}
report() {  # report <profile> <name>
  L="$ROOT/$1/BepInEx/LogOutput.log"; S="$ROOT/$1/BepInEx/mb-smoke.txt"
  cp "$L" "$OUTDIR/$2-LogOutput.log"; cp "$S" "$OUTDIR/$2-mb-smoke.txt" 2>/dev/null
  echo "== $2 ($(date +%Y-%m-%d))"
  sed -n '1,2p' "$S" 2>/dev/null
  printf "steps OK: "; grep -c " OK " "$S" 2>/dev/null
  grep -E "Skipping \[|Loading \[LethalExpansion|Plugin: LethalExpansion\(core\)|Prevented LethalExpansion" "$L" | cut -c1-160
  printf "errors/exceptions in log: "; grep -c "^\[Error\|^\[Fatal" "$L"
  grep -E "^\[(Error|Fatal|Warning)" "$L" | cut -c1-170 | sort | uniq -c | sort -rn | head -12
}
LE="$HERE/LethalExpansion/dist/LethalExpansion_v81_Fork-81.0.0.zip"
CORE="$HERE/LethalExpansion/Core/dist/LethalExpansionCore_v81_Fork-81.0.0.zip"
running() { tasklist //FI "IMAGENAME eq Lethal Company.exe" //NH | grep -qi "lethal company"; }
run() {     # another session may be running its own game tests: wait for the game to close, retry if it wins the race
  for attempt in $(seq 1 40); do
    for i in $(seq 1 360); do running || break; sleep 5; done
    OUT="$(MB_MIN_FREE=4500 sh "$RUN" "$@" 2>&1)"
    if echo "$OUT" | grep -q "already running\|Not enough memory"; then echo "  (waiting: $(echo "$OUT" | grep -m1 "already running\|Not enough memory"))" >&2; sleep 20; continue; fi
    # run.sh gives up if the game takes over 3 minutes to start; it may still start later: let it finish
    for i in $(seq 1 120); do running || break; sleep 5; done
    return
  done
}

for T in "$@"; do
  P="MB-LE-$T"; fresh "$P" || continue; EXTRA=""
  case "$T" in
    le-orig)    add_pkg "$P" HolographicWings-LethalExpansion ;;
    le-both)    add_pkg "$P" HolographicWings-LethalExpansion; add_fork "$P" "$LE" ;;
    le-alone)   add_fork "$P" "$LE" ;;
    core-both)  add_pkg "$P" jockie-LethalExpansionCore; add_fork "$P" "$CORE" ;;
    core-alone) add_fork "$P" "$CORE" ;;
    le-mods)    add_pkg "$P" HolographicWings-LethalExpansion; add_fork "$P" "$LE"
                for M in MoonriseProject-Springfield ViViKo-AllTheScrap goblinfiend-Druggie goblinfiend-Trophy; do add_pkg "$P" $M; done
                EXTRA="${LE_MOON:+--mb-moon=$LE_MOON}" ;;
    core-mods)  add_pkg "$P" jockie-LethalExpansionCore; add_fork "$P" "$CORE"
                for M in goblinfiend-PlushiesPlus czech_lethal-AlltheScrapsMod rainbow137-MikuScrap; do add_pkg "$P" $M; done ;;
    mixed)      add_pkg "$P" HolographicWings-LethalExpansion; add_fork "$P" "$LE"; add_pkg "$P" jockie-LethalExpansionCore; add_fork "$P" "$CORE"
                add_pkg "$P" MoonriseProject-Springfield; add_pkg "$P" goblinfiend-PlushiesPlus
                EXTRA="${LE_MOON:+--mb-moon=$LE_MOON}" ;;
    *) echo "unknown test $T"; continue ;;
  esac
  run "$P" $EXTRA; report "$P" "$T"; sleep 10
done
