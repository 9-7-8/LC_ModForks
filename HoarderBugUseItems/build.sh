#!/bin/sh
# Builds the HoarderBugUseItems v81 Patch (a BepInEx preloader patcher) and its Thunderstore zip into dist/.
# Optional: Core=<profile>/BepInEx/core. Ships none of HoarderBugUseItems' files.
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
EXTRA=""; [ -n "$Core" ] && EXTRA="-p:Core=$Core"
dotnet build "$HERE/patch/HoarderBugUseItemsV81Patch.csproj" -c Release -v q $EXTRA
python -I "$(W "$HERE/../tools/package_fork.py")" "$(W "$HERE")" \
  "BepInEx/patchers/HoarderBugUseItemsV81Patch/HoarderBugUseItemsV81Patch.dll=$(W "$HERE/patch/bin/Release/netstandard2.1/HoarderBugUseItemsV81Patch.dll")" HoarderBugUseItemsV81Patch \
  "BepInEx/config/EliteMasterEric-Coroner/Strings_en-us_hoarderbuguseitems.xml=$(W "$HERE/coroner/Strings_en-us_hoarderbuguseitems.xml")"
