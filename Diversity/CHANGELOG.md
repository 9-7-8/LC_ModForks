# Changelog

## 81.1.1 (GitHub pre-release only)
- **Players can join a host that has Diversity.** Diversity's four ship posters carry a network object that is never spawned. On v81, when a player joins, the game also sends the unspawned objects below spawned ones, and these threw "Nullable object must have a value". The host then refused the player every time. Those objects are no longer sent; the posters are unchanged. Found by an automated two-client LAN check on 2026-12-02.
- Still open (from Diversity itself, seen in the same check): the joining player saw 5 Floppy Disks on the moon against the host's 4, and logged a few Floppy Reader errors (FloppyReader.Update) while joining.

## 81.1.0
- **Works in packs with FixPluginTypesSerialization.** 81.0.x loaded a fixed copy of Diversity from BepInEx/cache, but FixPluginTypesSerialization (a common library) also gave Unity the original's path, so two copies of Diversity ran side by side ("Watcher must be a DiversityAI!", 15,000+ errors from its HUD, the ship couldn't land). The fixed copy is now made before anything loads, and FixPluginTypesSerialization's list of plugin files is pointed at it too, so only one copy ever loads.
- **The game's save on quit works again with Diversity.** Diversity's save hook threw when the game quit (the network manager is already gone by then), which skipped the game's own save on quit; that case is now skipped.
- Polish: the cache is versioned (Diversity's DLL, this patch and the game's code) and crash-safe (a copy only counts once it's complete); old copies are cleaned up; if a future Diversity needs none of the fixes it loads untouched; `DiversityDungeonGen.dll` is found wherever the package put it, with a clear error if it's missing; clearer log lines; 0 compiler and analyzer warnings.

## 81.0.1
- Icon: Diversity's own icon with a "v81 PATCH" band, like our other single-mod fixes. No code changes.

## 81.0.0 (Diversity v81 Patch)
- First release. A preloader patch on top of the original Diversity 3.1.0, replacing our earlier full re-upload (Diversity_v81_Fork, rejected by Thunderstore).
- Points Diversity at its `DiversityDungeonGen.dll`, so its setup no longer stops on its first line.
- v81 game changes, fixed in a cached copy of Diversity's DLL as it loads: `SpawnableEnemyWithRarity` constructor, `KillPlayer` and `HasLineOfSightToPosition` parameters, `DropAllHeldItemsServerRpc` replaced by `DropAllHeldItemsAndSyncNonexact`.
