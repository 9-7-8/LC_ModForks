# Changelog

## 81.0.0 (2026-12-04, GitHub pre-release)
First v81 patch for VoodooEnemy 2.1.0 (needs the original installed; ships none of its files).
- **The ghost works on v81 again.** VoodooEnemy called four game methods that changed in v81 (`EnemyAI.TargetClosestPlayer`, `PlayerControllerB.HasLineOfSightToPosition` and `RoundManager.PlayRandomClip` gained optional parameters; `PlayerControllerB.DropAllHeldItemsAndSync()` became `DropAllHeldItemsAndSyncNonexact()`). On v81 its AI threw a MissingMethodException every frame and the ghost never moved or chased anyone. A preloader patcher now fixes those calls in a cached copy of VoodooEnemy's DLL, with the same defaults the old game used.
- **Coroner:** a death from the ghost's teleport (it deals 20 damage) gets its own line on the performance report (soft dependency).
- Works with FixPluginTypesSerialization (only the fixed copy loads).
