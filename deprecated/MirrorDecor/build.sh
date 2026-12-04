#!/bin/sh
# Builds the MirrorDecor v81 Patch and its Thunderstore zip into dist/. Optional: Core=<profile>/BepInEx/core, GameManaged=<game>/Lethal Company_Data/Managed
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
EXTRA=""
[ -n "$Core" ] && EXTRA="$EXTRA -p:Core=$Core"
[ -n "$GameManaged" ] && EXTRA="$EXTRA -p:GameManaged=$GameManaged"
dotnet build "$HERE/MirrorDecorV81Patch.csproj" -c Release -v q $EXTRA
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
DLL="$HERE/bin/Release/netstandard2.1/MirrorDecorV81Patch.dll"
python -I "$(W "$HERE/../../tools/package_fork.py")" --check "$(W "$DLL")"   # no test code in a release
python -I "$(W "$HERE/../../tools/package_fork.py")" "$(W "$HERE")" "$(W "$DLL")" MirrorDecorV81Patch
