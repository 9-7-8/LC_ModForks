# Changelog

## 81.0.0 (2026-12-04, not released yet)
First v81 fork of Mikusch's Skull Enemy 1.2.0, rebuilt from its GPL-3.0 source (commit 766ce17).
- **The Skull can kill again.** 1.2.0 called `PlayerControllerB.KillPlayer(Vector3, bool, CauseOfDeath, int)`, which v81 replaced with a version that has two more optional parameters, so on v81 the Skull threw a MissingMethodException when it reached a player instead of killing them. Rebuilt against v81, the same call gets v81's defaults, which do what the old method did.
- Rebuilt with NetcodePatcher 4.5.0 for v81's Netcode.
- Waits for LethalLib to load first (the original relied on load order).
- **LethalConfig:** every setting in its in-game menu (soft dependency). Same setting names and defaults.
- **Coroner:** a death from the Skull gets its own line on the performance report (soft dependency).
- Same plugin GUID (`SkullEnemy`) with a higher version: if the original is installed too, BepInEx loads this and skips it. A small preloader patcher also keeps FixPluginTypesSerialization from loading the original's DLL, which made the Skull run the original's broken code.
