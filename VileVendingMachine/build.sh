#!/bin/sh
# Builds the Vile Vending Machine v81 Fork and its Thunderstore zip into dist/.
# Optional: GameDir=<Lethal Company folder>, Profile=<mod-manager profile with LethalLib, LethalConfig and Coroner>.
# The asset bundle (MeatBallDemon's models, sounds and animations) isn't kept in this repo: the build takes it from the
# original 1.1.2 package, downloaded once from Thunderstore into original/ (gitignored).
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
EXTRA=""; [ -n "$GameDir" ] && EXTRA="$EXTRA -p:GameDir=$GameDir"; [ -n "$Profile" ] && EXTRA="$EXTRA -p:Profile=$Profile"
BUNDLE="$HERE/original/Vending Machine/vilevendingmachinebundle"
if [ ! -f "$BUNDLE" ]; then
  mkdir -p "$HERE/original"
  curl -sL -o "$HERE/original/original.zip" https://thunderstore.io/package/download/MeatBallDemon/VileVendingMachine/1.1.2/
  python -c "import sys,zipfile; zipfile.ZipFile(sys.argv[1]).extractall(sys.argv[2])" "$(W "$HERE/original/original.zip")" "$(W "$HERE/original")"
  rm -f "$HERE/original/original.zip"
fi
# the bundle the build ships must be the 1.1.2 one
python -c "import hashlib,sys; h=hashlib.sha256(open(sys.argv[1],'rb').read()).hexdigest(); sys.exit(0 if h==sys.argv[2] else 'unexpected asset bundle: '+h)" "$(W "$BUNDLE")" e52447d1a069b503f97ce5419a81e42a3c0e03655b6298a8f32f9571d3193dcd
dotnet build "$HERE/LethalCompanyVileVendingMachine.csproj" -c Release -v q $EXTRA
python -I "$(W "$HERE/../tools/package_fork.py")" "$(W "$HERE")" "$(W "$HERE/bin/Release/netstandard2.1/LethalCompanyVileVendingMachine.dll")" VileVendingMachine \
  "$(W "$BUNDLE")" \
  "BepInEx/config/EliteMasterEric-Coroner/Strings_en-us_vilevendingmachine.xml=$(W "$HERE/coroner/Strings_en-us_vilevendingmachine.xml")"
