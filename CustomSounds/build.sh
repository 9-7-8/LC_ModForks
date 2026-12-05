#!/bin/sh
# Builds the CustomSounds v81 Fork (after the LCSoundTool v81 Fork, which it builds against) and its Thunderstore zip into dist/.
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
EXTRA=""; [ -n "$GameDir" ] && EXTRA="-p:GameDir=$GameDir"
[ -f "$HERE/../LCSoundTool/bin/Release/netstandard2.1/LC_SoundTool.dll" ] || sh "$HERE/../LCSoundTool/build.sh"
dotnet build "$HERE/src/CustomSounds.csproj" -c Release -v q $EXTRA
# the small preloader that keeps an old CustomSounds.dll bundled by another mod from being the one the game uses
dotnet build "$HERE/preloader/CustomSoundsV81Fork.Preloader.csproj" -c Release -v q
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
python -I "$(W "$HERE/../tools/package_fork.py")" "$(W "$HERE")" "$(W "$HERE/src/bin/Release/netstandard2.1/CustomSounds.dll")" CustomSounds_v81_Fork   "BepInEx/patchers/CustomSoundsV81Fork/CustomSoundsV81Fork.Preloader.dll=$(W "$HERE/preloader/bin/Release/netstandard2.1/CustomSoundsV81Fork.Preloader.dll")"
