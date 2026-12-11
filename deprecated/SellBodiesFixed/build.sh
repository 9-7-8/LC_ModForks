#!/bin/sh
# Builds the Sell Bodies v81 Fork and its zip into dist/.
# Optional: GameDir=<Lethal Company folder>, Profile=<mod-manager profile with LethalLib, InputUtils and LethalConfig>.
# Needs python with UnityPy 1.25, Pillow and etcpak (pip install UnityPy) for the bundle.
# The asset bundle isn't kept in this repo: the build takes the original 1.14.1 package from Thunderstore once into
# original/ (gitignored), checks its SHA-256, and writes the lighter copy (tools/slim_bundle.py) into bin/.
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
EXTRA=""; [ -n "$GameDir" ] && EXTRA="$EXTRA -p:GameDir=$GameDir"; [ -n "$Profile" ] && EXTRA="$EXTRA -p:Profile=$Profile"
ORIG="$HERE/original/BepInEx/plugins/SellBodies/sellbodies"
if [ ! -f "$ORIG" ]; then
  mkdir -p "$HERE/original"
  curl -sL -o "$HERE/original/original.zip" https://thunderstore.io/package/download/Entity378/SellBodiesFixed/1.14.1/
  python -c "import sys,zipfile; zipfile.ZipFile(sys.argv[1]).extractall(sys.argv[2])" "$(W "$HERE/original/original.zip")" "$(W "$HERE/original")"
  rm -f "$HERE/original/original.zip"
fi
python -c "import hashlib,sys; h=hashlib.sha256(open(sys.argv[1],'rb').read()).hexdigest(); sys.exit(0 if h==sys.argv[2] else 'unexpected asset bundle: '+h)" "$(W "$ORIG")" 2dda325e47f52a50234a5db9cfe7ec64fda48378df32007c8f870219c0ac89f8
mkdir -p "$HERE/bin/bundle"
BUNDLE="$HERE/bin/bundle/sellbodies"
python -I "$(W "$HERE/tools/slim_bundle.py")" "$(W "$ORIG")" "$(W "$BUNDLE")"
python -I "$(W "$HERE/tools/verify_bundle.py")" "$(W "$ORIG")" "$(W "$BUNDLE")"
dotnet build "$HERE/SellBodies.csproj" -c Release -v q $EXTRA
python -I "$(W "$HERE/../../tools/package_fork.py")" "$(W "$HERE")" "$(W "$HERE/bin/Release/netstandard2.1/SellBodies.dll")" SellBodies "$(W "$BUNDLE")"
