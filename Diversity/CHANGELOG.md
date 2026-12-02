# Changelog

## 81.1.0 (NOT YET TESTED IN GAME; don't release before it is)
Rework plus polish (Diversity itself behaves exactly as before):
- **No copy of Diversity any more.** 81.0.x loaded a fixed copy from BepInEx/cache. In a pack with FixPluginTypesSerialization, Unity also loaded the original by its path, so two copies of Diversity ran side by side ("Watcher must be a DiversityAI!", 15,000+ errors from its HUD, the ship couldn't land). The fixes are now made in memory to the one loaded copy, with MonoMod IL hooks on just the methods that need them. Nothing is written to disk.
- **The game's save on quit works again with Diversity.** Diversity's save hook threw when the game quit (the network manager is already gone by then), which skipped the game's own save on quit; that case is now skipped.
- `DiversityDungeonGen.dll` is loaded from wherever the package put it, before the fixes are built (Diversity's code needs its types), with a clear error if it's missing.
- If a future Diversity needs none of these fixes, it's left as it is. Each fixed method is handled separately, so one failure can't stop the rest. Clearer log lines. 0 compiler and analyzer warnings.

## 81.0.1
- Icon: Diversity's own icon with a "v81 PATCH" band, like our other single-mod fixes. No code changes.

## 81.0.0 (Diversity v81 Patch)
- First release. A preloader patch on top of the original Diversity 3.1.0, replacing our earlier full re-upload (Diversity_v81_Fork, rejected by Thunderstore).
- Points Diversity at its `DiversityDungeonGen.dll`, so its setup no longer stops on its first line.
- v81 game changes, fixed in a cached copy of Diversity's DLL as it loads: `SpawnableEnemyWithRarity` constructor, `KillPlayer` and `HasLineOfSightToPosition` parameters, `DropAllHeldItemsServerRpc` replaced by `DropAllHeldItemsAndSyncNonexact`.
