# Changelog

## 81.1.0
Polish pass on the patch itself (Diversity behaves exactly as before):
- **Safer cache:** the cached copy is keyed on Diversity's DLL, this patch's version and the game's code, so an update to any of them builds a fresh copy instead of reusing a stale one. A copy only counts once it's fully written (a crash mid-write rebuilds it), and copies for older versions are cleaned up.
- **Nothing to fix, nothing changed:** if a future Diversity no longer needs these fixes (for example an official v81 update), the original loads untouched.
- **DiversityDungeonGen.dll:** also found when Diversity asks for it before its own DLL has been seen, and a clear error if it's missing from the package.
- Clearer log lines (Diversity's version, cache use, where files were found). 0 compiler and analyzer warnings.

## 81.0.1
- Icon: Diversity's own icon with a "v81 PATCH" band, like our other single-mod fixes. No code changes.

## 81.0.0 (Diversity v81 Patch)
- First release. A preloader patch on top of the original Diversity 3.1.0, replacing our earlier full re-upload (Diversity_v81_Fork, rejected by Thunderstore).
- Points Diversity at its `DiversityDungeonGen.dll`, so its setup no longer stops on its first line.
- v81 game changes, fixed in a cached copy of Diversity's DLL as it loads: `SpawnableEnemyWithRarity` constructor, `KillPlayer` and `HasLineOfSightToPosition` parameters, `DropAllHeldItemsServerRpc` replaced by `DropAllHeldItemsAndSyncNonexact`.
