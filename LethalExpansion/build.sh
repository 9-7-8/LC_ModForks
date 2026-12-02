#!/bin/sh
# Builds both v81 fork packages from this one folder, into dist/ and Core/dist/:
#   LethalExpansion_v81_Fork      LethalExpansion.dll + LethalSDK.dll + lethalexpansion.lem
#   LethalExpansionCore_v81_Fork  LethalExpansionCore.dll + LethalSDK.dll + lethalexpansion.lem (Core's own copy)
# Both ship the same LethalSDK.dll (one build, LethalSDK/). Optional: GameDir=<Lethal Company folder>
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
EXTRA=""; [ -n "$GameDir" ] && EXTRA="-p:GameDir=$GameDir"
dotnet build "$HERE/src/LethalExpansion.csproj" -c Release -v q $EXTRA
dotnet build "$HERE/Core/src/LethalExpansionCore.csproj" -c Release -v q $EXTRA
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
SDK="$(W "$HERE/LethalSDK/bin/Release/netstandard2.1/LethalSDK.dll")"
python -I "$(W "$HERE/../tools/package_fork.py")" "$(W "$HERE")" "$(W "$HERE/src/bin/Release/netstandard2.1/LethalExpansion.dll")" \
  LethalExpansion_v81_Fork "$SDK" "$(W "$HERE/lethalexpansion.lem")"
python -I "$(W "$HERE/../tools/package_fork.py")" "$(W "$HERE/Core")" "$(W "$HERE/Core/src/bin/Release/netstandard2.1/LethalExpansionCore.dll")" \
  LethalExpansionCore_v81_Fork "$SDK" "$(W "$HERE/Core/lethalexpansion.lem")"
