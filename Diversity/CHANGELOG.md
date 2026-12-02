# Changelog

## 81.0.1
- README now links to the original mod at the very top. No code changes.

## 81.0.0
- First release: Diversity 3.1.0 by IntegrityChaos, fixed for Lethal Company v81.
- `DiversityDungeonGen.dll` ships next to the main DLL, where the mod loads it from (3.1.0 stopped setting up without it).
- v81 game changes: `SpawnableEnemyWithRarity` constructor, `KillPlayer` and `HasLineOfSightToPosition` parameters, `DropAllHeldItemsServerRpc` replaced by `DropAllHeldItemsAndSyncNonexact`.
- Same plugin ID as the original with a higher version, so the original is skipped if both are installed.
