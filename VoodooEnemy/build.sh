#!/bin/sh
# Builds the VoodooEnemy v81 Patch (a BepInEx preloader patcher) and its Thunderstore zip into dist/.
# Optional: Core=<profile>/BepInEx/core. Ships none of VoodooEnemy's files.
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
EXTRA=""; [ -n "$Core" ] && EXTRA="-p:Core=$Core"
dotnet build "$HERE/patch/VoodooEnemyV81Patch.csproj" -c Release -v q $EXTRA
python -I "$(W "$HERE/../tools/package_fork.py")" "$(W "$HERE")" \
  "BepInEx/patchers/VoodooEnemyV81Patch/VoodooEnemyV81Patch.dll=$(W "$HERE/patch/bin/Release/netstandard2.1/VoodooEnemyV81Patch.dll")" VoodooEnemyV81Patch \
  "BepInEx/config/EliteMasterEric-Coroner/Strings_en-us_voodooenemy.xml=$(W "$HERE/coroner/Strings_en-us_voodooenemy.xml")"
