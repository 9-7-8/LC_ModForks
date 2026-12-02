#!/bin/sh
# Builds the LCSoundTool v81 Fork and its Thunderstore zip into dist/. Optional: GameDir=<Lethal Company folder>
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
EXTRA=""; [ -n "$GameDir" ] && EXTRA="-p:GameDir=$GameDir"
dotnet build "$HERE/LCSoundToolMod.csproj" -c Release -v q $EXTRA
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
python -I "$(W "$HERE/../tools/package_fork.py")" "$(W "$HERE")" "$(W "$HERE/bin/Release/netstandard2.1/LC_SoundTool.dll")" LCSoundTool_v81_Fork
