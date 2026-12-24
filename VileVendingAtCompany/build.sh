#!/bin/sh
# Builds Vile Vending At The Company and its Thunderstore zip into dist/.
# Optional: GameDir=<Lethal Company folder>, Profile=<mod-manager profile with BepInEx core>.
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
# GameDir and Profile, if set, reach MSBuild as environment properties (paths with spaces are fine)
dotnet build "$HERE/VileVendingAtCompany.csproj" -c Release -v q
python -I "$(W "$HERE/../tools/package_fork.py")" "$(W "$HERE")" "$(W "$HERE/bin/Release/netstandard2.1/VileVendingAtCompany.dll")" VileVendingAtCompany
