#!/bin/sh
# Builds the MemeSoundboard v81 Patch and its Thunderstore zip into dist/.
# Optional: GameDir=<Lethal Company folder>, Profile=<mod-manager profile with BepInEx, LethalLib, LethalConfig and MemeSoundboard 1.1.2>
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
EXTRA=""
[ -n "$GameDir" ] && EXTRA="$EXTRA -p:GameDir=$GameDir"
[ -n "$Profile" ] && EXTRA="$EXTRA -p:Profile=$Profile"
dotnet build "$HERE/src/MemeSoundboardV81Patch.csproj" -c Release -v q $EXTRA
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
rm -rf "$HERE/dist"
# package_fork.py also runs the test-code check (--check) on the DLL and refuses private words
python -I "$(W "$HERE/../../tools/package_fork.py")" "$(W "$HERE")" "$(W "$HERE/src/bin/Release/netstandard2.1/MemeSoundboardV81Patch.dll")" MemeSoundboardV81Patch
