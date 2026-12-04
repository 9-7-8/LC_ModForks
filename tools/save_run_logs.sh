#!/bin/sh
# sh tools/save_run_logs.sh <profile> <dest folder>
# Copies one smoke-test run's results (mb-smoke.txt, LogOutput.log, the Blame Finder report) from a test profile into
# <dest folder>, trims repeated log entries and scrubs private details, so they can go on GitHub.
set -e
P="$APPDATA/Thunderstore Mod Manager/DataFolder/LethalCompany/profiles/$1/BepInEx"; D="$2"
ST="$(cd "$(dirname "$0")/../../modpack-builder/tools/smoketest" && pwd)"
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
mkdir -p "$D"
for f in mb-smoke.txt LogOutput.log BlameFinder-report.txt; do [ -f "$P/$f" ] && cp "$P/$f" "$D/"; done
python -I "$(W "$ST/trim_log.py")" "$(W "$D/LogOutput.log")" 5 >/dev/null
for f in "$D"/*; do python -I "$(W "$ST/scrub.py")" "$(W "$f")" >/dev/null; done
ls "$D"
