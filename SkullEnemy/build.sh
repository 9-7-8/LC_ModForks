#!/bin/sh
# Builds the SkullEnemy v81 Fork and its Thunderstore zip into dist/.
# Optional: GameDir=<Lethal Company folder>, Profile=<mod-manager profile with LethalLib, LethalConfig and Coroner>.
# The asset bundle (the Skull's model, sounds and terminal entry) isn't kept in this repo: the build takes it from the
# original 1.2.0 package, downloaded once from Thunderstore into original/ (gitignored).
set -e
HERE="$(cd "$(dirname "$0")" && pwd)"
W() { cygpath -w "$1" 2>/dev/null || echo "$1"; }
EXTRA=""; [ -n "$GameDir" ] && EXTRA="$EXTRA -p:GameDir=$GameDir"; [ -n "$Profile" ] && EXTRA="$EXTRA -p:Profile=$Profile"
BUNDLE="$HERE/original/skullassets"
if [ ! -f "$BUNDLE" ]; then
  mkdir -p "$HERE/original"
  curl -sL -o "$HERE/original/original.zip" https://thunderstore.io/package/download/Mikusch/SkullEnemy/1.2.0/
  python -c "import sys,zipfile; zipfile.ZipFile(sys.argv[1]).extractall(sys.argv[2])" "$(W "$HERE/original/original.zip")" "$(W "$HERE/original")"
  rm -f "$HERE/original/original.zip"
fi
# the bundle the build ships must be the 1.2.0 one (the same file is in the source repo's UnityProject/AssetBundles)
python -c "import hashlib,sys; h=hashlib.sha256(open(sys.argv[1],'rb').read()).hexdigest(); sys.exit(0 if h==sys.argv[2] else 'unexpected asset bundle: '+h)" "$(W "$BUNDLE")" c5cb5fbd7221b3b3e857322d890527844a5c30a5bf241b41a9d10da0d372d816
dotnet build "$HERE/SkullEnemy.csproj" -c Release -v q $EXTRA
# the small preloader that keeps FixPluginTypesSerialization from also loading the original SkullEnemy.dll
dotnet build "$HERE/preloader/SkullEnemyV81Fork.Preloader.csproj" -c Release -v q
python -I "$(W "$HERE/../tools/package_fork.py")" "$(W "$HERE")" "$(W "$HERE/bin/Release/netstandard2.1/SkullEnemy.dll")" SkullEnemy \
  "$(W "$BUNDLE")" \
  "BepInEx/patchers/SkullEnemyV81Fork/SkullEnemyV81Fork.Preloader.dll=$(W "$HERE/preloader/bin/Release/netstandard2.1/SkullEnemyV81Fork.Preloader.dll")" \
  "BepInEx/config/EliteMasterEric-Coroner/Strings_en-us_skullenemy.xml=$(W "$HERE/coroner/Strings_en-us_skullenemy.xml")"
