# Changelog

## 81.0.0 (Diversity v81 Patch)
- First release. A preloader patch on top of the original Diversity 3.1.0, replacing our earlier full re-upload (Diversity_v81_Fork, rejected by Thunderstore).
- Points Diversity at its `DiversityDungeonGen.dll`, so its setup no longer stops on its first line.
- v81 game changes, fixed in a cached copy of Diversity's DLL as it loads: `SpawnableEnemyWithRarity` constructor, `KillPlayer` and `HasLineOfSightToPosition` parameters, `DropAllHeldItemsServerRpc` replaced by `DropAllHeldItemsAndSyncNonexact`.
